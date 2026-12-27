using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace FreshQuests.Loan
{
    /// <summary>
    /// One side of a fight between two groups. They walk to the place outside the colony where traders would wait, start
    /// fighting when they notice the other side, and leave when it's beaten. The game adds running away by itself.
    /// </summary>
    public class LordJob_Feud : LordJob
    {
        private const int NoticeInterval = 30;
        private const int CheckInterval = 250;

        /// <summary>How close the other side has to be to be noticed, if nothing is in the way.</summary>
        private const float NoticeDistance = 25f;

        /// <summary>They give up looking or fighting after this long, the same as the game's friendly raids.</summary>
        private const int LongestStay = 25000;

        private Faction rival;
        private IntVec3 meetingSpot;

        public LordJob_Feud()
        {
        }

        public LordJob_Feud(Faction rival, IntVec3 meetingSpot)
        {
            this.rival = rival;
            this.meetingSpot = meetingSpot;
        }

        public override StateGraph CreateGraph()
        {
            var graph = new StateGraph();
            var travel = new LordToil_Travel(meetingSpot);
            var wait = new LordToil_DefendPoint(meetingSpot);
            var fight = new LordToil_HuntEnemies(meetingSpot);
            var leave = new LordToil_ExitMap(LocomotionUrgency.Jog, canDig: true, interruptCurrentJob: true);
            graph.StartingToil = travel;
            graph.AddToil(wait);
            graph.AddToil(fight);
            graph.AddToil(leave);

            var done = new Transition(travel, leave);
            done.AddSources(wait, fight);
            done.AddTrigger(new Trigger_TickCondition(() => !IsAnyRivalStanding, CheckInterval));
            done.AddTrigger(new Trigger_PawnExperiencingDangerousTemperatures());
            graph.AddTransition(done);

            var giveUp = new Transition(travel, leave);
            giveUp.AddSources(wait, fight);
            giveUp.AddTrigger(new Trigger_TicksPassed(LongestStay));
            graph.AddTransition(giveUp);

            var notice = new Transition(travel, fight);
            notice.AddSource(wait);
            notice.AddTrigger(new Trigger_TickCondition(CanSeeRival, NoticeInterval));
            notice.AddTrigger(new Trigger_PawnHarmed());
            notice.AddPostAction(new TransitionAction_EndAllJobs());
            graph.AddTransition(notice);

            var arrive = new Transition(travel, wait);
            arrive.AddTrigger(new Trigger_Memo("TravelArrived"));
            graph.AddTransition(arrive);
            return graph;
        }

        private bool IsAnyRivalStanding => rival != null && Map.mapPawns.SpawnedPawnsInFaction(rival).Any(IsStanding);

        private static bool IsStanding(Pawn pawn) => !pawn.Downed && pawn.GetLord()?.LordJob is LordJob_Feud;

        private bool CanSeeRival()
        {
            return rival != null && Map.mapPawns.SpawnedPawnsInFaction(rival).Any(r => IsStanding(r)
                && lord.ownedPawns.Any(p => p.Position.InHorDistOf(r.Position, NoticeDistance) && GenSight.LineOfSight(p.Position, r.Position, Map)));
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref rival, "rival");
            Scribe_Values.Look(ref meetingSpot, "meetingSpot");
        }
    }
}
