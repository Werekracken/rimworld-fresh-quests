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
            listing.Gap();
            Settings.HowOften = listing.SliderLabeled(
                "FQ_SharedHowOften".Translate(Settings.HowOften.ToString("0.#")), Settings.HowOften, BalanceRules.LeastOften, BalanceRules.MostOften, tooltip: "FQ_SharedHowOftenTip".Translate());
            listing.Gap(36f);
            DoRemoval(listing);
            listing.End();
        }

        /// <summary>The game calls this when the player closes the settings, so a change counts right away.</summary>
        public override void WriteSettings()
        {
            base.WriteSettings();
            if (Current.ProgramState == ProgramState.Playing)
            {
                Current.Game.GetComponent<QuestBalance>()?.CheckOurs();
            }
        }

        /// <summary>The button that clears the mod out of the current game, for a player who wants to stop using it.</summary>
        private static void DoRemoval(Listing_Standard listing)
        {
            if (Current.ProgramState != ProgramState.Playing)
            {
                listing.Label("FQ_SharedRemovalNoGame".Translate());
            }
            else if (ModRemoval.IsPrepared)
            {
                listing.Label("FQ_SharedRemovalDone".Translate());
            }
            else if (ModRemoval.IsGravshipFlying)
            {
                listing.Label("FQ_SharedRemovalFlying".Translate());
            }
            else if (listing.ButtonText("FQ_SharedRemoval".Translate(), widthPct: 0.4f))
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("FQ_SharedRemovalConfirm".Translate(), () =>
                {
                    ModRemoval.Prepare();
                    Find.WindowStack.Add(new Dialog_MessageBox("FQ_SharedRemovalDone".Translate()));
                }, destructive: true));
            }
        }
    }
}
