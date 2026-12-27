using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace FreshQuests.Sleep
{
    /// <summary>The right-click option on the researcher. RimWorld finds this class by itself.</summary>
    public class FloatMenuOptionProvider_Sleep : FloatMenuOptionProvider
    {
        protected override bool Drafted => true;

        protected override bool Undrafted => true;

        protected override bool Multiselect => false;

        protected override FloatMenuOption GetSingleOptionFor(Pawn clickedPawn, FloatMenuContext context)
        {
            Pawn colonist = context.FirstSelectedPawn;
            if (colonist == clickedPawn || QuestPart_Sleep.For(clickedPawn) is not { } part)
            {
                return null;
            }
            string label = "FQ_SleepTalk".Translate(clickedPawn.Named("PAWN"));
            if (!clickedPawn.Awake())
            {
                return new FloatMenuOption(label + ": " + "FQ_SleepAsleep".Translate(clickedPawn.Named("PAWN")), null);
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
                return new FloatMenuOption(label + ": " + "FQ_SleepCannotTalk".Translate(colonist.Named("PAWN")), null);
            }
            var option = new FloatMenuOption(label, () =>
            {
                Job job = JobMaker.MakeJob(FreshQuestsDefOf.FQ_SleepTalk, clickedPawn);
                job.playerForced = true;
                colonist.jobs.TryTakeOrderedJob(job, JobTag.Misc);
            }, MenuOptionPriority.InitiateSocial, null, clickedPawn);
            return FloatMenuUtility.DecoratePrioritizedTask(option, colonist, clickedPawn);
        }
    }

    /// <summary>Walks to the researcher, and asks whether to go on with the study.</summary>
    public class JobDriver_TalkToResearcher : JobDriver
    {
        private Pawn Researcher => (Pawn)TargetThingA;

        public override bool TryMakePreToilReservations(bool errorOnFailed) => pawn.Reserve(Researcher, job, 1, -1, null, errorOnFailed);

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => QuestPart_Sleep.For(Researcher) is not { CanTalkNow: true });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil talk = ToilMaker.MakeToil("TalkToResearcher");
            talk.initAction = () => Open(QuestPart_Sleep.For(Researcher));
            yield return talk;
        }

        /// <summary>Opens the window, which pauses RimWorld.</summary>
        private static void Open(QuestPart_Sleep part)
        {
            NamedArgument researcher = part.researcher.Named("PAWN");
            var node = new DiaNode(part.AskText + "\n\n" + "FQ_SleepAskTerms".Translate(researcher) + "\n\n" + part.ProgressText);
            node.options.Add(new DiaOption("FQ_SleepCarryOn".Translate()) { resolveTree = true });
            var goodbye = new DiaNode(part.GoodbyeText);
            goodbye.options.Add(new DiaOption("Close".Translate()) { resolveTree = true });
            node.options.Add(new DiaOption("FQ_SleepEndNow".Translate()) { action = part.EndEarly, link = goodbye });
            Find.WindowStack.Add(new Dialog_NodeTree(node, title: "FQ_SleepTitle".Translate()));
        }
    }
}
