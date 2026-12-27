using RimWorld;
using Verse;

namespace FreshQuests
{
    /// <summary>The mod's own defs. RimWorld fills these in by name.</summary>
    [DefOf]
    public static class FreshQuestsDefOf
    {
        public static QuestScriptDef FQ_Gambler;
        public static JobDef FQ_GamblerTalk;

        public static QuestScriptDef FQ_Bust;
        public static JobDef FQ_BustTalk;
        public static JobDef FQ_BustStudy;
        public static InteractionDef FQ_BustStudied;
        public static ThingDef FQ_BustSculpture;
        public static RecipeDef FQ_BustSculpt;
        public static RulePackDef FQ_BustArt;

        public static QuestScriptDef FQ_Loan;
        public static JobDef FQ_LoanTalk;
        public static ThingDef FQ_LoanCase;

        static FreshQuestsDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FreshQuestsDefOf));
        }
    }
}
