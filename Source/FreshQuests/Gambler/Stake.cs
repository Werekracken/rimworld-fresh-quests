using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace FreshQuests.Gambler
{
    /// <summary>
    /// What the colony bets in one round, and what the caravan puts up against it. Stakes are picked when
    /// the bet starts, and RimWorld is paused until it ends, so they can't go missing and aren't saved.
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
            Pawn trader = TraderOf(gambler);
            if (trader == null)
            {
                return new List<Stake>();
            }
            var things = Tradeables(trader, negotiator, checkBeliefs);
            List<Supply> colony = Supply.Group(things.Colony);
            List<Supply> caravan = Supply.Group(things.Caravan);
            Supply silver = caravan.Find(s => s.Def == ThingDefOf.Silver);
            caravan.Remove(silver);
            float cap = StakeLadder.CapFor(gambler.Map.wealthWatcher.WealthTotal);
            return StakeLadder.Choose(colony.ConvertAll(s => s.Entry), caravan.ConvertAll(s => s.Entry), silver?.Total ?? 0, cap, n => Rand.Range(0, n))
                .ConvertAll(b => new Stake(new Lot(PartsOf(b.Stake, colony)), new Lot(PartsOf(b.Prize, caravan).Append((silver, b.Silver)))));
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
