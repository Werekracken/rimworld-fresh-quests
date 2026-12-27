using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace FreshQuests.Gambler
{
    /// <summary>
    /// What the colony bets in one round, and what the caravan puts up against it. RimWorld is paused while the
    /// player looks at one, so nothing in it can go missing. They're only saved while the player thinks about it.
    /// </summary>
    public sealed class Stake
    {
        private readonly Lot bet;

        /// <summary>The caravan's side, with any silver that makes up the difference.</summary>
        private readonly Lot prize;

        private Stake(Lot bet, Lot prize)
        {
            this.bet = bet;
            this.prize = prize;
        }

        public string Label => bet.Label;

        public float Value => bet.Value;

        public string PrizeLabel => prize.Label;

        public float PrizeValue => prize.Value;

        public IEnumerable<GamblerWindow.Row> Rows => bet.Rows;

        public IEnumerable<GamblerWindow.Row> PrizeRows => prize.Rows;

        /// <summary>Picks up to three stakes, least valuable first. Empty if there's nothing worth betting on.</summary>
        /// <param name="gambler">The gambler, who is with a trader caravan.</param>
        /// <param name="negotiator">The colonist making the bet. Never null, because other mods' trade rules can depend on them.</param>
        /// <param name="checkBeliefs">Whether to leave out what this colonist's beliefs forbid them to trade.</param>
        public static List<Stake> ChooseFor(Pawn gambler, Pawn negotiator, bool checkBeliefs = true)
        {
            return Supplies.For(gambler, negotiator, checkBeliefs) is { } supplies
                ? supplies.StakesFrom(StakeLadder.Choose(supplies.ColonyEntries, supplies.CaravanEntries, supplies.SilverTotal, CapFor(gambler), RandomIndex))
                : new List<Stake>();
        }

        /// <summary>Goes back to the wagers that were left when the player went to think about it, with others in place of any that aren't possible anymore.</summary>
        /// <param name="waiting">The wagers that were left. The first is the one the player has seen.</param>
        /// <param name="gambler">The gambler, who is with a trader caravan.</param>
        /// <param name="negotiator">The colonist making the bet, who might not be the same one as before.</param>
        /// <param name="isSame">Whether the first is still the one the player has seen.</param>
        public static List<Stake> Resume(List<SavedStake> waiting, Pawn gambler, Pawn negotiator, out bool isSame)
        {
            isSame = false;
            if (Supplies.For(gambler, negotiator, checkBeliefs: true) is not { } supplies)
            {
                return new List<Stake>();
            }
            var bets = StakeLadder.Resume(waiting.ConvertAll(supplies.BetFrom), supplies.ColonyEntries, supplies.CaravanEntries, supplies.SilverTotal, CapFor(gambler), RandomIndex, out isSame);
            return supplies.StakesFrom(bets);
        }

        public SavedStake Save() => new() { bet = bet.Save(), prize = prize.Save() };

        private static float CapFor(Pawn gambler) => StakeLadder.CapFor(gambler.Map.wealthWatcher.WealthTotal);

        private static int RandomIndex(int count) => Rand.Range(0, count);

        /// <summary>What each side has to bet right now. The silver is apart from the rest of the caravan's stock, and null if there's none.</summary>
        private sealed record Supplies(List<Supply> Colony, List<Supply> Caravan, Supply Silver)
        {
            public List<StakeLadder.Entry> ColonyEntries => Colony.ConvertAll(s => s.Entry);

            public List<StakeLadder.Entry> CaravanEntries => Caravan.ConvertAll(s => s.Entry);

            public int SilverTotal => Silver?.Total ?? 0;

            /// <summary>Null if the trader is gone.</summary>
            public static Supplies For(Pawn gambler, Pawn negotiator, bool checkBeliefs)
            {
                Pawn trader = TraderOf(gambler);
                if (trader == null)
                {
                    return null;
                }
                var things = Tradeables(trader, negotiator, checkBeliefs);
                List<Supply> caravan = Supply.Group(things.Caravan);
                Supply silver = caravan.Find(s => s.Def == ThingDefOf.Silver);
                caravan.Remove(silver);
                return new Supplies(Supply.Group(things.Colony), caravan, silver);
            }

            public List<Stake> StakesFrom(List<StakeLadder.Bet> bets)
            {
                return bets.ConvertAll(b => new Stake(new Lot(PartsOf(b.Stake, Colony)), new Lot(PartsOf(b.Prize, Caravan).Append((Silver, b.Silver)))));
            }

            /// <summary>Null if anything in it is gone.</summary>
            public StakeLadder.Bet BetFrom(SavedStake saved)
            {
                var silver = saved.prize.Where(p => p.def == ThingDefOf.Silver).ToList();
                var goods = saved.prize.Except(silver).ToList();
                StakeLadder.Pick stake = PickFrom(saved.bet, Colony);
                StakeLadder.Pick prize = PickFrom(goods, Caravan);
                return stake == null || (prize == null && goods.Count > 0) ? null : new StakeLadder.Bet(stake, prize, silver.Sum(p => p.count));
            }

            private static StakeLadder.Pick PickFrom(List<SavedPart> saved, List<Supply> supplies)
            {
                var parts = saved.ConvertAll(p => (Option: supplies.FindIndex(s => s.Key == (p.def, p.stuff, p.thingId)), Count: p.count));
                return parts.Count == 0 || parts.Any(p => p.Option < 0) ? null : new StakeLadder.Pick(parts, parts.Sum(p => p.Count * supplies[p.Option].UnitValue));
            }
        }

        private static IEnumerable<(Supply, int)> PartsOf(StakeLadder.Pick pick, List<Supply> supplies)
        {
            return pick == null ? Enumerable.Empty<(Supply, int)>() : pick.Parts.Select(p => (supplies[p.Option], p.Count));
        }

        /// <summary>Whether there would be a bet if a colonist talked to the gambler now. Which one isn't known yet, so any will do.</summary>
        public static bool AnyFor(Pawn gambler)
        {
            Pawn colonist = gambler.Map.mapPawns.FreeColonistsSpawned.FirstOrDefault();
            return colonist != null && ChooseFor(gambler, colonist, checkBeliefs: false).Count > 0;
        }

        /// <summary>The caravan's trader, whose stock the gambler bets. Null if they're gone.</summary>
        private static Pawn TraderOf(Pawn gambler)
        {
            Lord caravan = gambler.GetLord();
            Pawn trader = caravan == null ? null : TraderCaravanUtility.FindTrader(caravan);
            return trader is { Spawned: true, trader: not null } ? trader : null;
        }

        /// <summary>
        /// Everything the trade window would list for each side. The game builds the lists itself, so its rules
        /// apply, along with any from other mods. This includes what this kind of trader wouldn't buy or sell.
        /// </summary>
        private static (List<Thing> Colony, List<Thing> Caravan) Tradeables(Pawn trader, Pawn negotiator, bool checkBeliefs)
        {
            var before = (TradeSession.trader, TradeSession.playerNegotiator, TradeSession.giftMode, TradeSession.deal);
            try
            {
                // Not TradeSession.SetupWith, which shows a message about anything that can't be sold now.
                TradeSession.trader = trader;
                TradeSession.playerNegotiator = negotiator;
                TradeSession.giftMode = false;
                TradeSession.deal = new TradeDeal();
                List<Tradeable> all = TradeSession.deal.AllTradeables;
                // Without repeats, because the game can list what's in a gene bank twice.
                var colony = all.SelectMany(t => t.thingsColony).Distinct()
                    .Where(t => t != negotiator && IsAllowed(t, selling: true));
                var caravan = all.SelectMany(t => t.thingsTrader).Distinct()
                    .Where(t => t.stackCount > 0 && IsAllowed(t, selling: false));
                return (colony.ToList(), caravan.ToList());
            }
            finally
            {
                (TradeSession.trader, TradeSession.playerNegotiator, TradeSession.giftMode, TradeSession.deal) = before;
            }

            bool IsAllowed(Thing thing, bool selling) => !checkBeliefs || IsWilling(negotiator, thing, trader, selling);
        }

        /// <summary>Whether the colonist's beliefs let them trade this, by the same rules as the trade window.</summary>
        private static bool IsWilling(Pawn negotiator, Thing thing, Pawn trader, bool selling)
        {
            return EventsFor(thing, trader, selling).All(e => EventBy(negotiator, e).DoerWillingToDo());
        }

        /// <summary>What the game counts trading this as, which some beliefs have opinions about.</summary>
        private static IEnumerable<HistoryEventDef> EventsFor(Thing thing, Pawn trader, bool selling)
        {
            if (!ModsConfig.IdeologyActive)
            {
                yield break;
            }
            if (selling && thing is Pawn pawn && GuestUtility.IsSellingToSlavery(pawn, trader.Faction))
            {
                yield return HistoryEventDefOf.SoldSlave;
            }
            if (thing.def.IsNaturalOrgan)
            {
                yield return HistoryEventDefOf.TradedOrgan;
                if (selling)
                {
                    yield return HistoryEventDefOf.SoldOrgan;
                }
            }
        }

        private static HistoryEvent EventBy(Pawn negotiator, HistoryEventDef def) => new(def, negotiator.Named(HistoryEventArgsNames.Doer));

        /// <summary>Hands over the caravan's side as if the colony bought it: goods are laid on the ground, and people and animals join.</summary>
        public void PayOut(Pawn gambler, Pawn negotiator)
        {
            Pawn trader = TraderOf(gambler);
            prize.HandOver((thing, count) =>
            {
                var events = EventsFor(thing, trader, selling: false).ToList();
                trader.trader.GiveSoldThingToPlayer(thing, count, negotiator);
                Record(events, negotiator);
            });
        }

        /// <summary>
        /// Hands over the colony's side as if it was sold, except that things go into the gambler's own pack.
        /// People and animals join the caravan.
        /// </summary>
        public void Forfeit(Pawn gambler, Pawn negotiator)
        {
            Pawn trader = TraderOf(gambler);
            bet.HandOver((thing, count) =>
            {
                // Before the trade, which changes whose prisoner or slave they are.
                var events = EventsFor(thing, trader, selling: true).ToList();
                if (thing is Pawn)
                {
                    trader.trader.GiveSoldThingToTrader(thing, count, negotiator);
                }
                else
                {
                    Thing taken = thing.SplitOff(count);
                    taken.PreTraded(TradeAction.PlayerSells, negotiator, trader);
                    if (!gambler.inventory.innerContainer.TryAdd(taken))
                    {
                        Log.Error($"[Fresh Quests] The gambler couldn't take {taken}.");
                        taken.Destroy();
                    }
                }
                Record(events, negotiator);
            });
        }

        private static void Record(List<HistoryEventDef> events, Pawn negotiator)
        {
            events.ForEach(e => Find.HistoryEventsManager.RecordEvent(EventBy(negotiator, e)));
        }
    }
}
