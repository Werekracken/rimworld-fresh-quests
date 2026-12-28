using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FreshQuests
{
    /// <summary>
    /// Keeps this mod's quests apart from each other, and from other quests, and leaves out the ones that the player has
    /// turned off. None can start once the game is ready for the mod to be removed. Each quest asks before it starts. If
    /// one from the random pool can't, the game picks another quest instead.
    /// </summary>
    public static class QuestSpacing
    {
        /// <summary>Only set when testing, so that debug actions work at any time.</summary>
        private const string IgnoreVar = "ignoreSpacing";

        /// <summary>For quests in RimWorld's random pool.</summary>
        public static bool CanStartFromPool(QuestScriptDef quest, Slate slate) => !ModRemoval.IsPrepared && (slate.Get(IgnoreVar, false) || CanStart(quest, fromPool: true));

        /// <summary>For quests that something else starts, such as a caravan arriving.</summary>
        public static bool CanStartOutsidePool(QuestScriptDef quest) => !ModRemoval.IsPrepared && CanStart(quest, fromPool: false);

        /// <summary>For testing: settings for a quest that can start at any time, even if it's turned off.</summary>
        public static Slate SlateForTesting()
        {
            var slate = new Slate();
            slate.Set(IgnoreVar, true);
            return slate;
        }

        private static bool CanStart(QuestScriptDef quest, bool fromPool) => FreshQuestsMod.Settings.IsOn(quest) && HasRoom(fromPool);

        private static bool HasRoom(bool fromPool)
        {
            ModContentPack mod = FreshQuestsDefOf.FQ_Gambler.modContentPack;
            var quests = Find.QuestManager.QuestsListForReading
                .Where(q => !q.hidden && !q.hiddenInUI && q.appearanceTick >= 0)
                .Select(q => new SpacingRules.Past(
                    q.root?.modContentPack == mod,
                    q.appearanceTick,
                    !q.Historical ? null : q.cleanupTick >= 0 ? q.cleanupTick : q.appearanceTick));
            return SpacingRules.HasRoom(quests, Find.TickManager.TicksGame, fromPool);
        }
    }
}
