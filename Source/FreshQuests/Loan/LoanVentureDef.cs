using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Loan
{
    /// <summary>
    /// What a borrower wants the silver for, and how that turns out. It only changes the story, never the odds or the
    /// amounts. Each text is a part of a longer one in the language files.
    /// </summary>
    public class LoanVentureDef : Def
    {
        /// <summary>Only factions this advanced come up with it, so that it suits a medieval world too.</summary>
        public TechLevel minTechLevel = TechLevel.Undefined;

        /// <summary>For the quest's description, after "has come to ask for a loan to".</summary>
        [MustTranslate]
        public string purpose;

        /// <summary>What the borrower says about it when asking for the loan.</summary>
        [MustTranslate]
        public string pitch;

        /// <summary>Why the borrower needs a second loan.</summary>
        [MustTranslate]
        public string trouble;

        /// <summary>What to call the two groups who fight over the case, if it can end in a feud. {0} is a last name.</summary>
        [MustTranslate]
        public string rivals;

        /// <summary>The first return, and then the one after each time the player lets it ride.</summary>
        public List<Stage> stages = new();

        /// <summary>What the buyer says about it. Neither remark should hint at how the loan will turn out.</summary>
        [MustTranslate]
        public string buyerRemark;

        /// <summary>What the claimant says about it. It's the same whether or not they're lying.</summary>
        [MustTranslate]
        public string claimantRemark;

        /// <summary>A note left with valuables, which says why they weren't spent on the venture.</summary>
        [MustTranslate]
        public string note;

        /// <summary>What's in a case that was only made to feel full.</summary>
        [MustTranslate]
        public string filler;

        /// <summary>Something that only matters to the borrower, and that the venture doesn't need.</summary>
        [MustTranslate]
        public string keepsake;

        public class Stage
        {
            /// <summary>How it went, if the borrower comes back.</summary>
            [MustTranslate]
            public string returned;

            /// <summary>What went wrong, if the borrower doesn't.</summary>
            [MustTranslate]
            public string lost;

            /// <summary>Why the borrower wants to let it ride. The last stage doesn't have one.</summary>
            [MustTranslate]
            public string ride;

            /// <summary>What happens after the borrower pays. Only a raid makes sense here.</summary>
            public LoanRules.Aftermath afterRepaid;

            /// <summary>What happens if the borrower fails. The player is warned about it first.</summary>
            public LoanRules.Aftermath afterLost;
        }

        /// <summary>Picks one that suits the faction, and that the player has seen the least.</summary>
        public static LoanVentureDef PickFor(Faction faction)
        {
            LoanHistory history = Current.Game.GetComponent<LoanHistory>();
            return DefDatabase<LoanVentureDef>.AllDefs
                .Where(v => v.minTechLevel <= (faction?.def.techLevel ?? TechLevel.Undefined))
                .GroupBy(v => history.TimesSeen(v))
                .MinBy(g => g.Key)
                .RandomElement();
        }

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (string error in base.ConfigErrors())
            {
                yield return error;
            }
            if (stages.Count != LoanRules.RideRisks.Length + 1)
            {
                yield return $"needs {LoanRules.RideRisks.Length + 1} stages, but has {stages.Count}";
            }
            if (rivals.NullOrEmpty() && stages.Any(s => s.afterLost == LoanRules.Aftermath.Feud))
            {
                yield return "can end in a feud, but has no name for the rivals";
            }
            if (stages.Any(s => s.afterRepaid == LoanRules.Aftermath.Feud))
            {
                yield return "has a feud after the loan is repaid, but that would take the case, which the borrower has back";
            }
        }
    }
}
