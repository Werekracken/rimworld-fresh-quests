using System.Linq;
using LudeonTK;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FreshQuests.Sleep
{
    /// <summary>Development mode tools for testing the sleep study. Players don't see these, so they aren't translated.</summary>
    public static class SleepDebugActions
    {
        private const string Category = "Fresh Quests";

        [DebugAction(Category, "sleep: offer the quest", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void Offer()
        {
            Slate slate = QuestSpacing.SlateForTesting();
            if (!FreshQuestsDefOf.FQ_Sleep.CanRun(slate, Find.CurrentMap))
            {
                Reject($"The sleep study can't be offered now. It needs {SleepRules.MinSubjects} adult colonists who haven't had a trait revealed by one, a faction that isn't hostile, and no other sleep study.");
                return;
            }
            QuestUtility.SendLetterQuestAvailable(QuestUtility.GenerateQuestAndMakeAvailable(FreshQuestsDefOf.FQ_Sleep, slate));
        }

        [DebugAction(Category, "sleep: skip to the morning", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void SkipToMorning() => Skip(revealAll: false);

        [DebugAction(Category, "sleep: skip to the morning, and reveal everyone", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void RevealEveryone() => Skip(revealAll: true);

        [DebugAction(Category, "sleep: change the shared dream...", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ChangeDream()
        {
            if (QuestPart_Sleep.Ongoing().FirstOrDefault() is not { } part)
            {
                Reject("There's no sleep study here now.");
                return;
            }
            Find.WindowStack.Add(new Dialog_DebugOptionListLister(DefDatabase<SleepDreamDef>.AllDefs
                .Select(d => new DebugMenuOption(d.label, DebugMenuOptionMode.Action, () => part.ChangeDream(d)))));
        }

        private static void Skip(bool revealAll)
        {
            if (QuestPart_Sleep.Ongoing().FirstOrDefault() is { } part)
            {
                part.SkipToMorning(revealAll);
            }
            else
            {
                Reject("There's no sleep study here now.");
            }
        }

        private static void Reject(string text) => Messages.Message(text, MessageTypeDefOf.RejectInput, historical: false);
    }
}
