using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace FreshQuests.Sculpture
{
    /// <summary>Has artists seek out the visitor now and then, one at a time, as part of their art work.</summary>
    public class WorkGiver_SculptureStudy : WorkGiver_Scanner
    {
        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn) => VisitorsOn(pawn.Map);

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return t is Pawn visitor && visitor != pawn
                && QuestPart_Sculpture.For(visitor) is { CanTalkNow: true } part
                && (forced || (part.ReadyToStudy(pawn) && !IsBeingStudied(visitor)))
                && pawn.CanReach(visitor, PathEndMode.Touch, pawn.NormalMaxDanger())
                    ? JobMaker.MakeJob(FreshQuestsDefOf.FQ_SculptureStudy, visitor)
                    : null;
        }

        /// <summary>Whether an artist is already with them, or on the way.</summary>
        private static bool IsBeingStudied(Pawn visitor) => visitor.Map.mapPawns.FreeColonistsSpawned.Any(p => p.CurJobDef == FreshQuestsDefOf.FQ_SculptureStudy && p.CurJob.targetA.Thing == visitor);

        private static IEnumerable<Pawn> VisitorsOn(Map map) => QuestPart_Sculpture.Ongoing().Select(p => p.visitor).Where(v => v is { Spawned: true } && v.Map == map);
    }

    /// <summary>
    /// One question about the visitor's life, and a good look at them. Only one, because the visitor doesn't stop
    /// what they're doing, so staying for more would mean following them around.
    /// </summary>
    public class JobDriver_StudyVisitor : JobDriver
    {
        private const int LookTicks = 180;

        private Pawn Visitor => (Pawn)TargetThingA;

        /// <summary>Nothing to reserve, so that an artist is never in the way of handing over a sculpture.</summary>
        public override bool TryMakePreToilReservations(bool errorOnFailed) => true;

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => QuestPart_Sculpture.For(Visitor) is not { CanTalkNow: true });
            yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
            yield return Toils_Interpersonal.WaitToBeAbleToInteract(pawn);
            // The visitor may have walked on during the wait.
            yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
            yield return Toils_General.Do(() => QuestPart_Sculpture.For(Visitor)?.Notify_Studied(pawn));
            yield return Toils_Interpersonal.Interact(TargetIndex.A, FreshQuestsDefOf.FQ_SculptureStudied);
            Toil look = Toils_General.Wait(LookTicks, TargetIndex.A);
            look.socialMode = RandomSocialMode.Off;
            yield return look;
        }
    }
}
