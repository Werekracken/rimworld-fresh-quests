using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace FreshQuests.Loan
{
    /// <summary>The right-click option on whoever has come about a loan. RimWorld finds this class by itself.</summary>
    public class FloatMenuOptionProvider_Loan : FloatMenuOptionProvider
    {
        protected override bool Drafted => true;

        protected override bool Undrafted => true;

        protected override bool Multiselect => false;

        protected override FloatMenuOption GetSingleOptionFor(Pawn clickedPawn, FloatMenuContext context)
        {
            if (QuestPart_Loan.For(clickedPawn) is not { } part)
            {
                return null;
            }
            Pawn colonist = context.FirstSelectedPawn;
            string label = "FQ_LoanTalk".Translate(clickedPawn.Named("PAWN"));
            if (!clickedPawn.Awake())
            {
                return new FloatMenuOption(label + ": " + "FQ_LoanAsleep".Translate(clickedPawn.Named("PAWN")), null);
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
                return new FloatMenuOption(label + ": " + "FQ_LoanCannotTalk".Translate(colonist.Named("PAWN")), null);
            }
            var option = new FloatMenuOption(label, () =>
            {
                Job job = JobMaker.MakeJob(FreshQuestsDefOf.FQ_LoanTalk, clickedPawn);
                job.playerForced = true;
                colonist.jobs.TryTakeOrderedJob(job, JobTag.Misc);
            }, MenuOptionPriority.InitiateSocial, null, clickedPawn);
            return FloatMenuUtility.DecoratePrioritizedTask(option, colonist, clickedPawn);
        }
    }

    /// <summary>Walks to the visitor, and starts the conversation.</summary>
    public class JobDriver_TalkAboutLoan : JobDriver
    {
        private Pawn Visitor => (Pawn)TargetThingA;

        public override bool TryMakePreToilReservations(bool errorOnFailed) => pawn.Reserve(Visitor, job, 1, -1, null, errorOnFailed);

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => QuestPart_Loan.For(Visitor) is not { CanTalkNow: true });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil talk = ToilMaker.MakeToil("TalkAboutLoan");
            talk.initAction = () => LoanTalk.Open(QuestPart_Loan.For(Visitor), pawn);
            yield return talk;
        }
    }
}
