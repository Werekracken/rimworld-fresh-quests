using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using RimWorld.QuestGen;
using Verse;
using Claim = FreshQuests.Loan.LoanRules.Claim;
using Complication = FreshQuests.Loan.LoanRules.Complication;

namespace FreshQuests.Loan
{
    /// <summary>Development mode tools for testing the loan. Players don't see these, so they aren't translated.</summary>
    public static class LoanDebugActions
    {
        private const string Category = "Fresh Quests";

        [DebugAction(Category, "loan: offer without a complication", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void OfferPlain() => Offer(Complication.None);

        [DebugAction(Category, "loan: offer with let it ride", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void OfferRide() => Offer(Complication.LetItRide);

        [DebugAction(Category, "loan: offer with the buyer", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void OfferBuyer() => Offer(Complication.Buyer);

        [DebugAction(Category, "loan: offer with an honest claimant", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void OfferHonest() => Offer(Complication.Claimant, Claim.Honest);

        [DebugAction(Category, "loan: offer with a lying claimant", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void OfferLiar() => Offer(Complication.Claimant, Rand.Bool ? Claim.WrongMark : Claim.Vague);

        [DebugAction(Category, "loan: offer with the second loan", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void OfferSecond() => Offer(Complication.SecondLoan);

        [DebugAction(Category, "loan: fail now", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void FailNow() => Waiting().ForEach(p => p.FailNow());

        [DebugAction(Category, "loan: change the venture...", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ChangeVenture()
        {
            var loans = QuestPart_Loan.Ongoing().ToList();
            if (loans.Count == 0)
            {
                Reject("There's no loan now.");
                return;
            }
            Find.WindowStack.Add(new Dialog_DebugOptionListLister(DefDatabase<LoanVentureDef>.AllDefs
                .Select(v => new DebugMenuOption(v.label, DebugMenuOptionMode.Action, () => loans.ForEach(p => p.ChangeVenture(v))))));
        }

        [DebugAction(Category, "loan: skip to the next step", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void SkipToNext() => Skip(toEnd: false);

        [DebugAction(Category, "loan: skip to the end", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void SkipToEnd() => Skip(toEnd: true);

        private static void Skip(bool toEnd) => Waiting().ForEach(p => p.SkipAhead(toEnd));

        private static List<QuestPart_Loan> Waiting()
        {
            var waiting = QuestPart_Loan.Ongoing().Where(p => p.CurrentVisit == QuestPart_Loan.Visit.None).ToList();
            if (waiting.Count == 0)
            {
                Reject("There's no loan waiting for a visit now.");
            }
            return waiting;
        }

        private static void Offer(Complication complication, Claim claim = Claim.Honest)
        {
            Slate slate = QuestSpacing.SlateForTesting();
            slate.Set(QuestNode_Root_Loan.ComplicationVar, complication);
            slate.Set(QuestNode_Root_Loan.ClaimVar, claim);
            if (!FreshQuestsDefOf.FQ_Loan.CanRun(slate, Find.CurrentMap))
            {
                Reject($"Nobody can ask for a loan now. It needs {LoanRules.MinSilver} silver in storage, a faction that isn't hostile, a way onto the map, and no other loan.");
                return;
            }
            QuestUtility.GenerateQuestAndMakeAvailable(FreshQuestsDefOf.FQ_Loan, slate);
        }

        private static void Reject(string text) => Messages.Message(text, MessageTypeDefOf.RejectInput, historical: false);
    }
}
