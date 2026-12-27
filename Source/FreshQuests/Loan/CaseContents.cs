using System;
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

        public LoanVentureDef venture;

        /// <summary>If it belongs to the claimant, so there's no note from the borrower inside.</summary>
        private bool stolen;

        private LoanRules.Contents kind;
        private ThingDef def;
        private int count;
        private int mark;

        /// <summary>The mark that a lying claimant describes instead.</summary>
        private int wrongMark;

        public string Mark => Marks[mark].Translate();

        public string WrongMark => Marks[wrongMark].Translate();

        /// <summary>What someone sees when they open it.</summary>
        public string Description
        {
            get
            {
                string goods = GenLabel.ThingLabel(def, null, count);
                return kind switch
                {
                    LoanRules.Contents.Valuables when stolen => "FQ_LoanInsideValuables".Translate(goods),
                    LoanRules.Contents.Valuables => "FQ_LoanInsideValuables".Translate(goods) + " " + "FQ_LoanInsideNote".Translate(venture.note),
                    LoanRules.Contents.Junk => "FQ_LoanInsideJunk".Translate(venture.filler, goods),
                    _ => "FQ_LoanInsideKeepsake".Translate(venture.keepsake, goods),
                };
            }
        }

        /// <param name="lent">What the case is security for.</param>
        /// <param name="venture">Decides everything but the goods.</param>
        /// <param name="techLevel">How advanced the borrower's faction is, so the goods suit it.</param>
        /// <param name="stolen">Whether it belongs to the claimant.</param>
        public static CaseContents Make(int lent, LoanVentureDef venture, TechLevel techLevel, bool stolen)
        {
            LoanRules.Contents kind = LoanRules.ContentsFor(stolen, Rand.Value);
            ThingDef def = kind switch
            {
                LoanRules.Contents.Valuables when techLevel < TechLevel.Industrial => Rand.Element(ThingDefOf.Gold, ThingDefOf.Jade),
                LoanRules.Contents.Valuables => Rand.Element(ThingDefOf.Gold, ThingDefOf.Jade, ThingDefOf.Plasteel, ThingDefOf.MedicineIndustrial, ThingDefOf.ComponentIndustrial),
                LoanRules.Contents.Junk => Rand.Element(ThingDefOf.Cloth, ThingDefOf.WoodLog, ThingDefOf.BlocksGranite),
                _ => ThingDefOf.Silver,
            };
            int count = Math.Max(1, (int)(LoanRules.CaseValue(lent, kind, Rand.Value) / def.BaseMarketValue));
            int mark = Rand.Range(0, Marks.Length);
            return new CaseContents
            {
                venture = venture,
                stolen = stolen,
                kind = kind,
                def = def,
                // A case full of wood only has room for so much of it.
                count = kind == LoanRules.Contents.Junk ? Math.Min(count, def.stackLimit) : count,
                mark = mark,
                wrongMark = (mark + Rand.Range(1, Marks.Length)) % Marks.Length,
            };
        }

        public void Drop(IntVec3 position, Map map) => ColonySilver.Place(def, count, position, map);

        public void ExposeData()
        {
            Scribe_Defs.Look(ref venture, "venture");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                // It could be from another mod that has been removed.
                venture ??= DefDatabase<LoanVentureDef>.GetRandom();
            }
            Scribe_Values.Look(ref stolen, "stolen");
            Scribe_Values.Look(ref kind, "kind");
            Scribe_Defs.Look(ref def, "def");
            Scribe_Values.Look(ref count, "count");
            Scribe_Values.Look(ref mark, "mark");
            Scribe_Values.Look(ref wrongMark, "wrongMark");
        }
    }
}
