using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace FreshQuests.Sculpture
{
    /// <summary>The right-click option on the visitor. RimWorld finds this class by itself.</summary>
    public class FloatMenuOptionProvider_Sculpture : FloatMenuOptionProvider
    {
        protected override bool Drafted => true;

        protected override bool Undrafted => true;

        protected override bool Multiselect => false;

        protected override FloatMenuOption GetSingleOptionFor(Pawn clickedPawn, FloatMenuContext context)
        {
            Pawn colonist = context.FirstSelectedPawn;
            if (colonist == clickedPawn || QuestPart_Sculpture.For(clickedPawn) is not { } part)
            {
                return null;
            }
            string label = "FQ_SculptureTalk".Translate(clickedPawn.Named("PAWN"));
            if (!clickedPawn.Awake())
            {
                return new FloatMenuOption(label + ": " + "FQ_SculptureAsleep".Translate(clickedPawn.Named("PAWN")), null);
            }
            if (!part.CanTalkNow)
            {
                return null;
            }
            if (!colonist.CanReach(clickedPawn, PathEndMode.Touch, Danger.Deadly))
            {
                return new FloatMenuOption(label + ": " + "NoPath".Translate().CapitalizeFirst(), null);
            }
            if (!colonist.health.capacities.CapableOf(PawnCapacityDefOf.Talking))
            {
                return new FloatMenuOption(label + ": " + "FQ_SculptureCannotTalk".Translate(colonist.Named("PAWN")), null);
            }
            var option = new FloatMenuOption(label, () =>
            {
                Job job = JobMaker.MakeJob(FreshQuestsDefOf.FQ_SculptureTalk, clickedPawn);
                job.playerForced = true;
                colonist.jobs.TryTakeOrderedJob(job, JobTag.Misc);
            }, MenuOptionPriority.InitiateSocial, null, clickedPawn);
            return FloatMenuUtility.DecoratePrioritizedTask(option, colonist, clickedPawn);
        }
    }

    /// <summary>Walks to the visitor, and shows them the sculptures.</summary>
    public class JobDriver_TalkToVisitor : JobDriver
    {
        private Pawn Visitor => (Pawn)TargetThingA;

        public override bool TryMakePreToilReservations(bool errorOnFailed) => pawn.Reserve(Visitor, job, 1, -1, null, errorOnFailed);

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => QuestPart_Sculpture.For(Visitor) is not { CanTalkNow: true });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil talk = ToilMaker.MakeToil("TalkToVisitor");
            talk.initAction = () => Unveiling.Open(QuestPart_Sculpture.For(Visitor), pawn);
            yield return talk;
        }
    }
}
