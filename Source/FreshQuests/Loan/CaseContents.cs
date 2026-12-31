using System;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Loan
{
    /// <summary>What's inside a case, and the mark on the outside. It's all decided when the loan is made.</summary>
    public class CaseContents : IExposable
    {
        private static readonly string[] Marks =
        {
            "FQ_LoanMarkDent", "FQ_LoanMarkBird", "FQ_LoanMarkBurn", "FQ_LoanMarkName", "FQ_LoanMarkCloth", "FQ_LoanMarkNotches",
        };

        private ThingDef def;
        private int count;
        private int mark;

        /// <summary>The mark that a lying claimant describes instead.</summary>
        private int wrongMark;

        public string Mark => Marks[mark].Translate();

        public string WrongMark => Marks[wrongMark].Translate();

        /// <summary>What someone sees when they open it.</summary>
        public string Description => (IsJunk ? "FQ_LoanInsideJunk" : "FQ_LoanInsideValuables").Translate();

        private static ThingDef[] Junk => new[] { ThingDefOf.Cloth, ThingDefOf.WoodLog, ThingDefOf.BlocksGranite };

        /// <summary>Cases from before version 1.3.0 could also hold a little silver, which wasn't worth much either.</summary>
        private bool IsJunk => def == ThingDefOf.Silver || Junk.Contains(def);

        /// <param name="lent">What the case is security for.</param>
        /// <param name="techLevel">How advanced the borrower's faction is, so the goods suit it.</param>
        /// <param name="stolen">Whether it belongs to the claimant.</param>
        public static CaseContents Make(int lent, TechLevel techLevel, bool stolen)
        {
            LoanRules.Contents kind = LoanRules.ContentsFor(stolen, Rand.Value);
            ThingDef def = kind switch
            {
                LoanRules.Contents.Valuables when techLevel < TechLevel.Industrial => Rand.Element(ThingDefOf.Gold, ThingDefOf.Jade),
                LoanRules.Contents.Valuables => Rand.Element(ThingDefOf.Gold, ThingDefOf.Jade, ThingDefOf.Plasteel, ThingDefOf.MedicineIndustrial, ThingDefOf.ComponentIndustrial),
                _ => Junk.RandomElement(),
            };
            int count = Math.Max(1, (int)(LoanRules.CaseValue(lent, kind, Rand.Value) / def.BaseMarketValue));
            int mark = Rand.Range(0, Marks.Length);
            return new CaseContents
            {
                def = def,
                // A case full of wood only has room for so much of it.
                count = kind == LoanRules.Contents.Junk ? Math.Min(count, def.stackLimit) : count,
                mark = mark,
                wrongMark = (mark + Rand.Range(1, Marks.Length)) % Marks.Length,
            };
        }

        public void Drop(IntVec3 position, Map map) => Goods.Place(def, count, position, map);

        public void ExposeData()
        {
            Scribe_Defs.Look(ref def, "def");
            Scribe_Values.Look(ref count, "count");
            Scribe_Values.Look(ref mark, "mark");
            Scribe_Values.Look(ref wrongMark, "wrongMark");
        }
    }
}
