using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;

namespace FreshQuests
{
    /// <summary>Development mode tools that aren't for one quest. Players don't see these, so they aren't translated.</summary>
    public static class SharedDebugActions
    {
        private const string Category = "Fresh Quests";

        [DebugAction(Category, "shared: show the balance", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ShowBalance()
        {
            if (Current.Game.GetComponent<QuestBalance>() is not { } balance)
            {
                return;
            }
            balance.CheckAll();
            string report = balance.Describe();
            // Only the third button can leave the window open.
            Find.WindowStack.Add(new Dialog_MessageBox(report)
            {
                buttonCText = "Copy to clipboard",
                buttonCAction = () =>
                {
                    GUIUtility.systemCopyBuffer = report;
                    Messages.Message("Copied to the clipboard.", MessageTypeDefOf.TaskCompletion, historical: false);
                },
                buttonCClose = false,
            });
        }
    }
}
