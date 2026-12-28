using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FreshQuests
{
    /// <summary>Which quests the player has turned off, in every game. <see cref="QuestSpacing"/> checks it.</summary>
    public class FreshQuestsSettings : ModSettings
    {
        /// <summary>The names of the quests that are off, not the ones that are on, so that new quests start on.</summary>
        private HashSet<string> off = new();

        public bool IsOn(QuestScriptDef quest) => !off.Contains(quest.defName);

        public void Set(QuestScriptDef quest, bool on)
        {
            if (on)
            {
                off.Remove(quest.defName);
            }
            else
            {
                off.Add(quest.defName);
            }
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref off, "off", LookMode.Value);
            off ??= new HashSet<string>();
        }
    }
}
