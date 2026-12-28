using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using Verse;
using Verse.AI.Group;

namespace FreshQuests.Gambler
{
    /// <summary>
    /// Watches a map for newly arrived trader caravans, and sometimes makes one of the guards a gambler.
    /// Also draws the question mark above the gambler. RimWorld adds one of these to every map by itself.
    /// </summary>
    public class CaravanWatcher : MapComponent
    {
        private const int CheckInterval = 60;
        private const float ChancePerCaravan = 0.5f;
        private const int MinTicksBetweenGamblers = GenDate.TicksPerYear;

        /// <summary>The caravans on the map that already had their chance.</summary>
        private List<int> seenLords = new();

        public CaravanWatcher(Map map) : base(map)
        {
        }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % CheckInterval != 0)
            {
                return;
            }
            List<Lord> lords = map.lordManager.lords;
            for (int i = 0; i < lords.Count; i++)
            {
                if (lords[i].LordJob is LordJob_TradeWithColony && !seenLords.Contains(lords[i].loadID))
                {
                    seenLords.RemoveAll(id => !lords.Any(l => l.loadID == id));
                    seenLords.Add(lords[i].loadID);
                    if (map.IsPlayerHome && !HadGamblerRecently() && QuestSpacing.CanStartOutsidePool(FreshQuestsDefOf.FQ_Gambler) && Rand.Chance(ChancePerCaravan))
                    {
                        TryStartQuest(lords[i], checkCanRun: true);
                    }
                    // A quest can change the list of lords, so leave any other caravan for the next check.
                    return;
                }
            }
        }

        private static bool HadGamblerRecently()
        {
            int now = Find.TickManager.TicksGame;
            return Find.QuestManager.QuestsListForReading.Any(q => q.root == FreshQuestsDefOf.FQ_Gambler && now - q.appearanceTick < MinTicksBetweenGamblers);
        }

        /// <summary>
        /// Makes one of a caravan's guards the gambler. Returns null if none of them can be, or if the colony has
        /// nothing worth betting, such as an early tribe.
        /// </summary>
        /// <param name="caravan">A trader caravan on the map.</param>
        /// <param name="checkCanRun">Whether to skip it if the quest can't run now, or the scenario turned it off.</param>
        public static Quest TryStartQuest(Lord caravan, bool checkCanRun)
        {
            if (!caravan.ownedPawns.Where(CanBeGambler).TryRandomElement(out Pawn gambler) || !Stake.AnyFor(gambler))
            {
                return null;
            }
            var slate = new Slate();
            slate.Set(QuestNode_Root_Gambler.GamblerVar, gambler);
            if (checkCanRun && !FreshQuestsDefOf.FQ_Gambler.CanRun(slate, caravan.Map))
            {
                return null;
            }
            Quest quest = QuestUtility.GenerateQuestAndMakeAvailable(FreshQuestsDefOf.FQ_Gambler, slate);
            Find.LetterStack.ReceiveLetter(LetterMaker.MakeLetter(
                "FQ_GamblerLetterLabel".Translate(), quest.description, LetterDefOf.PositiveEvent, gambler, gambler.Faction, quest));
            return quest;
        }

        /// <summary>A grown guard who can talk: not the trader, a slave for sale, or an animal.</summary>
        private static bool CanBeGambler(Pawn pawn)
        {
            return pawn.Spawned
                && pawn.RaceProps.Humanlike
                && pawn.GetTraderCaravanRole() == TraderCaravanRole.Guard
                && pawn.DevelopmentalStage.Adult()
                && !pawn.IsMutant
                && !pawn.Downed
                && pawn.health.capacities.CapableOf(PawnCapacityDefOf.Talking)
                && pawn.questTags.NullOrEmpty();
        }

        /// <summary>Draws the trader's question mark above the gambler, but in another color.</summary>
        public override void MapComponentUpdate()
        {
            if (map != Find.CurrentMap || WorldRendererUtility.WorldSelected)
            {
                return;
            }
            foreach (QuestPart_Gambler part in QuestPart_Gambler.Ongoing())
            {
                if (part.gambler?.MapHeld == map && part.CanPlayNow)
                {
                    QuestMark.Draw(part.gambler);
                }
            }
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref seenLords, "seenLords", LookMode.Value);
            seenLords ??= new List<int>();
        }
    }
}
