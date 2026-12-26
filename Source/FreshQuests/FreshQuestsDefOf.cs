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

        static FreshQuestsDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FreshQuestsDefOf));
        }
    }
}
