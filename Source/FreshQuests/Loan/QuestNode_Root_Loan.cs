using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FreshQuests.Loan
{
    /// <summary>Builds the loan quest: who's asking, and what will happen after the loan is made.</summary>
    public class QuestNode_Root_Loan : QuestNode
    {
        /// <summary>Only set when testing: which complication the loan gets.</summary>
        public const string ComplicationVar = "loanComplication";

        /// <summary>Only set when testing: whether a claim on the case is honest.</summary>
        public const string ClaimVar = "loanClaim";

        protected override bool TestRunInt(Slate slate)
        {
            return !QuestPart_Loan.Ongoing().Any() && QuestSpacing.CanStartFromPool(FreshQuestsDefOf.FQ_Loan, slate) && SuitableMaps().Any();
        }

        /// <summary>The colonies with silver to lend, someone to ask for it, and a way in.</summary>
        private static IEnumerable<Map> SuitableMaps()
        {
            return Find.Maps.Where(map => map.IsPlayerHome && !map.Tile.LayerDef.isSpace
                && ColonySilver.CountOn(map) >= LoanRules.MinSilver
                && VisitingFactions.For(map).Any()
                && RCellFinder.TryFindRandomPawnEntryCell(out _, map, CellFinder.EdgeRoadChance_Friendly));
        }

        protected override void RunInt()
        {
            Quest quest = QuestGen.quest;
            Slate slate = QuestGen.slate;
            Map map = SuitableMaps().RandomElement();
            Faction faction = VisitingFactions.For(map).RandomElement();
            Pawn borrower = quest.GeneratePawn(faction.def.basicMemberKind ?? faction.RandomPawnKind(), faction, mustBeCapableOfViolence: false, ensureNonNumericName: true, forceGenerateNewPawn: true);

            LoanVentureDef venture = StoryHistory.Pick<LoanVentureDef>(faction);
            StoryHistory.Add(venture);

            slate.Set("map", map);
            slate.Set("faction", faction);
            slate.Set("borrower", borrower);
            slate.Set("dailyRate", LoanRules.DailyRate.ToStringPercent());
            slate.Set("purpose", venture.purpose);

            quest.AddPart(new QuestPart_Loan
            {
                inSignalEnable = slate.Get<string>("inSignal"),
                mapParent = map.Parent,
                borrower = borrower,
                venture = venture,
                complication = slate.TryGet(ComplicationVar, out LoanRules.Complication chosen) ? chosen : Enum.GetValues<LoanRules.Complication>().RandomElement(),
                claim = slate.TryGet(ClaimVar, out LoanRules.Claim claim) ? claim : LoanRules.ClaimFor(Rand.Value),
                termRoll = Rand.Value,
                eventRoll = Rand.Value,
                offerRoll = Rand.Value,
                rescueRoll = Rand.Value,
                rideRolls = LoanRules.RideRisks.Select(_ => Rand.Value).ToList(),
                rideTermRolls = LoanRules.RideRisks.Select(_ => Rand.Value).ToList(),
            });
        }
    }
}
