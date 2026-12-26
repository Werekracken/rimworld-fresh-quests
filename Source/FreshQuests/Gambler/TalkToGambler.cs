using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace FreshQuests.Gambler
{
    /// <summary>The right-click option on a gambler. RimWorld finds this class by itself.</summary>
    public class FloatMenuOptionProvider_Gambler : FloatMenuOptionProvider
    {
        protected override bool Drafted => true;

        protected override bool Undrafted => true;

        protected override bool Multiselect => false;

        protected override FloatMenuOption GetSingleOptionFor(Pawn clickedPawn, FloatMenuContext context)
        {
            if (QuestPart_Gambler.For(clickedPawn) is not { CanPlayNow: true })
            {
                return null;
            }
            Pawn colonist = context.FirstSelectedPawn;
            string label = "FQ_GamblerTalk".Translate(clickedPawn.Named("PAWN"));
            if (!colonist.CanReach(clickedPawn, PathEndMode.Touch, Danger.Deadly))
            {
                return new FloatMenuOption(label + ": " + "NoPath".Translate().CapitalizeFirst(), null);
            }
            if (!colonist.health.capacities.CapableOf(PawnCapacityDefOf.Talking))
            {
                return new FloatMenuOption(label + ": " + "FQ_GamblerCannotTalk".Translate(colonist.Named("PAWN")), null);
            }
            var option = new FloatMenuOption(label, () =>
            {
                Job job = JobMaker.MakeJob(FreshQuestsDefOf.FQ_GamblerTalk, clickedPawn);
                job.playerForced = true;
                colonist.jobs.TryTakeOrderedJob(job, JobTag.Misc);
            }, MenuOptionPriority.InitiateSocial, null, clickedPawn);
            return FloatMenuUtility.DecoratePrioritizedTask(option, colonist, clickedPawn);
        }
    }

    /// <summary>Walks to the gambler, and starts the bet.</summary>
    public class JobDriver_TalkToGambler : JobDriver
    {
        private Pawn Gambler => (Pawn)TargetThingA;

        public override bool TryMakePreToilReservations(bool errorOnFailed) => pawn.Reserve(Gambler, job, 1, -1, null, errorOnFailed);

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => QuestPart_Gambler.For(Gambler) is not { CanPlayNow: true });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil talk = ToilMaker.MakeToil("TalkToGambler");
            talk.initAction = () => GamblerTable.Open(QuestPart_Gambler.For(Gambler), pawn);
            yield return talk;
        }
    }
}
