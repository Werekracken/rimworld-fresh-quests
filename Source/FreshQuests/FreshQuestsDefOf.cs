using RimWorld;
using Verse;

namespace FreshQuests
{
    /// <summary>The mod's own defs, and any of the game's that its own lists leave out. RimWorld fills these in by name.</summary>
    [DefOf]
    public static class FreshQuestsDefOf
    {
        public static QuestScriptDef FQ_Gambler;
        public static JobDef FQ_GamblerTalk;

        public static QuestScriptDef FQ_Sculpture;
        public static JobDef FQ_SculptureTalk;
        public static JobDef FQ_SculptureStudy;
        public static InteractionDef FQ_SculptureStudied;
        public static ThingDef FQ_SculptureItem;
        public static RecipeDef FQ_SculptureMake;
        public static RulePackDef FQ_SculptureArt;
        public static WorkTypeDef Art;

        public static QuestScriptDef FQ_Loan;
        public static JobDef FQ_LoanTalk;
        public static ThingDef FQ_LoanCase;

        public static QuestScriptDef FQ_Sleep;
        public static JobDef FQ_SleepTalk;
        public static JobDef FQ_SleepWatch;
        public static RulePackDef FQ_SleepDreams;

        static FreshQuestsDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FreshQuestsDefOf));
        }
    }
}
