using System.Linq;
using LudeonTK;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace FreshQuests.Gambler
{
    /// <summary>Development mode tools for testing the gambler. Players don't see these, so they aren't translated.</summary>
    public static class GamblerDebugActions
    {
        private const string Category = "Fresh Quests";

        [DebugAction(Category, "gambler: send a caravan with one", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void SendCaravan()
        {
            Map map = Find.CurrentMap;
            var before = map.lordManager.lords.ToList();
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(IncidentDefOf.TraderCaravanArrival.category, map);
            parms.forced = true;
            if (!IncidentDefOf.TraderCaravanArrival.Worker.TryExecute(parms))
            {
                Reject("No trader caravan can come here now.");
                return;
            }
            Lord caravan = map.lordManager.lords.FirstOrDefault(l => l.LordJob is LordJob_TradeWithColony && !before.Contains(l));
            if (caravan == null || CaravanWatcher.TryStartQuest(caravan, checkCanRun: false) == null)
            {
                Reject($"The caravan came without a gambler. Either no guard can be one, or there's nothing to bet on: the colony needs something it can sell worth at least {StakeLadder.MinTopStake} silver, and the caravan must be able to match it.");
            }
        }

        [DebugAction(Category, "gambler: win every flip", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void WinAll() => SetFlips(true, true, true);

        [DebugAction(Category, "gambler: lose the first flip", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void LoseFirst() => SetFlips(false, false, false);

        [DebugAction(Category, "gambler: win two, lose the last", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void LoseLast() => SetFlips(true, true, false);

        [DebugAction(Category, "gambler: change the tale...", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ChangeTale()
        {
            if (QuestPart_Gambler.Ongoing().FirstOrDefault() is not { } part)
            {
                Reject("There's no gambler here now.");
                return;
            }
            Find.WindowStack.Add(new Dialog_DebugOptionListLister(DefDatabase<GamblerTaleDef>.AllDefs
                .Select(d => new DebugMenuOption(d.label, DebugMenuOptionMode.Action, () => part.tale = d))));
        }

        private static void SetFlips(params bool[] wins)
        {
            var parts = QuestPart_Gambler.Ongoing().ToList();
            if (parts.Count == 0)
            {
                Reject("There's no gambler here now.");
            }
            parts.ForEach(p => p.testWins = wins.ToList());
        }

        private static void Reject(string text) => Messages.Message(text, MessageTypeDefOf.RejectInput, historical: false);
    }
}
