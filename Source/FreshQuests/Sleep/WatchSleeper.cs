using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace FreshQuests.Sleep
{
    /// <summary>
    /// Has the researcher study sleeping colonists, one at a time, when they have nothing better to do. Once they've
    /// studied everyone, they go on watching.
    /// </summary>
    public class JobGiver_WatchSleeper : ThinkNode_JobGiver
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            // Every idle person asks, and very few of them are guests.
            if (!pawn.IsQuestLodger() || QuestPart_Sleep.For(pawn) is not { } part)
            {
                return null;
            }
            var sleepers = QuestPart_Sleep.SubjectsOn(pawn.Map)
                .Where(p => QuestPart_Sleep.IsAsleep(p) && !p.Position.IsForbidden(pawn) && pawn.CanReach(p, PathEndMode.Touch, Danger.Some))
                .ToList();
            return sleepers.Where(p => !part.WasStudied(p)).TryRandomElement(out Pawn sleeper) || sleepers.TryRandomElement(out sleeper)
                ? WatchJob(pawn, sleeper)
                : null;
        }

        private static Job WatchJob(Pawn pawn, Pawn sleeper)
        {
            Job job = JobMaker.MakeJob(FreshQuestsDefOf.FQ_SleepWatch, sleeper);
            if (SpotBeside(pawn, sleeper) is { IsValid: true } spot)
            {
                job.targetB = spot;
            }
            return job;
        }

        /// <summary>
        /// The free floor next to the bed that's closest to the sleeper. Otherwise, the shortest way to the far side of
        /// a double bed is to stand on it.
        /// </summary>
        private static IntVec3 SpotBeside(Pawn pawn, Pawn sleeper)
        {
            if (sleeper.CurrentBed() is not { } bed)
            {
                return IntVec3.Invalid;
            }
            // Beds and most furniture don't count as standable.
            return GenAdj.CellsAdjacent8Way(bed)
                .Where(c => c.InBounds(pawn.Map) && c.Standable(pawn.Map) && c.GetRoom(pawn.Map) == bed.GetRoom() && !c.IsForbidden(pawn))
                .OrderBy(c => c.DistanceToSquared(sleeper.Position)).ThenBy(c => c.DistanceToSquared(pawn.Position))
                .FirstOrFallback(c => pawn.CanReach(c, PathEndMode.OnCell, Danger.Some), IntVec3.Invalid);
        }
    }

    /// <summary>Stands by someone's bed for an hour. It doesn't count if they wake up first.</summary>
    public class JobDriver_WatchSleeper : JobDriver
    {
        private const int WatchTicks = GenDate.TicksPerHour;

        private Pawn Sleeper => (Pawn)TargetThingA;

        /// <summary>Nothing to reserve, so that the researcher is never in anyone's way.</summary>
        public override bool TryMakePreToilReservations(bool errorOnFailed) => true;

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => !QuestPart_Sleep.IsAsleep(Sleeper));
            // There might not be any free floor by the bed.
            yield return job.targetB.IsValid ? Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell) : Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil watch = Toils_General.Wait(WatchTicks, TargetIndex.A);
            watch.socialMode = RandomSocialMode.Off;
            yield return watch;
            yield return Toils_General.Do(() => QuestPart_Sleep.For(pawn)?.Notify_Studied(Sleeper));
        }
    }
}
