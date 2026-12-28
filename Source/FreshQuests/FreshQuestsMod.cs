using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace FreshQuests
{
    /// <summary>The mod's page in RimWorld's mod settings. It lists every quest by itself, using the label and description of its def.</summary>
    public class FreshQuestsMod : Mod
    {
        public static FreshQuestsSettings Settings { get; private set; }

        public FreshQuestsMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<FreshQuestsSettings>();
        }

        public override string SettingsCategory() => Content.Name;

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("FQ_SharedSettingsIntro".Translate());
            listing.Gap();
            foreach (QuestScriptDef quest in DefDatabase<QuestScriptDef>.AllDefs.Where(q => q.modContentPack == Content && q.IsRootAny).OrderBy(q => q.label))
            {
                bool on = Settings.IsOn(quest);
                listing.CheckboxLabeled(quest.LabelCap, ref on, quest.description);
                Settings.Set(quest, on);
            }
            listing.End();
        }
    }
}
