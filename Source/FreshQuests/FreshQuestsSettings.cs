using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace FreshQuests
{
    /// <summary>
    /// Which quests the player has turned off, and how likely the rest are, in every game. <see cref="QuestSpacing"/> and
    /// <see cref="QuestBalance"/> check it.
    /// </summary>
    public class FreshQuestsSettings : ModSettings
    {
        /// <summary>The names of the quests that are off, not the ones that are on, so that new quests start on.</summary>
        private HashSet<string> off = new();

        /// <summary>1 is normal. <see cref="BalanceRules"/> has the range.</summary>
        private float howOften = 1f;

        public float HowOften
        {
            get => howOften;
            set => howOften = Mathf.Clamp(Mathf.Round(value / BalanceRules.OftenStep) * BalanceRules.OftenStep, BalanceRules.LeastOften, BalanceRules.MostOften);
        }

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
            Scribe_Values.Look(ref howOften, "howOften", 1f);
            HowOften = howOften;
        }
    }
}
