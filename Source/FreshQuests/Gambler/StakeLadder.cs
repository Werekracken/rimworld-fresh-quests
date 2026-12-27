using System;
using System.Collections.Generic;
using System.Linq;

namespace FreshQuests.Gambler
{
    /// <summary>
    /// Picks the gambler's stakes, and what the caravan puts up against them: up to three rounds, each for
    /// more than the one before. Free of RimWorld code, so that the unit tests can run it.
    /// </summary>
    public static class StakeLadder
    {
        public const int Rounds = 3;

        /// <summary>The most valuable stake must be worth at least this much silver, or there's no gambler.</summary>
        public const float MinTopStake = 300f;

        /// <summary>No stake is worth less than this.</summary>
        public const float MinStake = 100f;

        /// <summary>
        /// How many items, people, or animals of one kind each side can bet in a whole game. It's more than
        /// one so that the colony can win a breeding pair. Goods have their own limit, in full stacks.
        /// </summary>
        public const int MaxOfAKind = 5;

        private const float WealthShare = 0.05f;
        private const float LowestCap = 400f;
        private const float HighestCap = 5000f;

        /// <summary>Each stake is worth at most this share of the next one up.</summary>
        public const float StepDown = 0.6f;

        /// <summary>Anything worth at least this share of the best option is a fair pick, so the stakes vary.</summary>
        private const float CloseEnough = 0.5f;

        /// <summary>How much of a stake's value the caravan must be able to put up against it.</summary>
        public const float FairShare = 0.95f;

        /// <summary>How much less to ask for when the caravan can't afford a stake.</summary>
        private const float Haggle = 0.8f;

        /// <summary>How many different kinds of things one bet can include.</summary>
        public const int MaxKindsInBet = 3;

        /// <summary>How many items, people, or animals one bet can include.</summary>
        public const int MaxSinglesInBet = 5;

        /// <summary>Something is only added to a bet if it's worth at least this share of the limit, so there are no trifles.</summary>
        private const float WorthAdding = 0.1f;

        /// <summary>
        /// Something either side could bet: a kind of goods, or a single item, person, or animal, which has a
        /// maximum count of 1. Things in the same category, such as weapons, can be bet together.
        /// </summary>
        public readonly record struct Entry(int Category, int Kind, float UnitValue, int MaxCount);

        /// <summary>Things from one category that are bet together.</summary>
        /// <param name="Parts">The index of each entry, and how many of it.</param>
        /// <param name="Value">What it's all worth.</param>
        public sealed record Pick(IReadOnlyList<(int Option, int Count)> Parts, float Value);

        /// <summary>One round: the colony's stake, and what the caravan puts up. The prize is null if it's all silver.</summary>
        public sealed record Bet(Pick Stake, Pick Prize, int Silver);

        /// <summary>The most a single stake can be worth for a colony with this much wealth.</summary>
        public static float CapFor(float wealth) => Math.Clamp(wealth * WealthShare, LowestCap, HighestCap);

        /// <summary>
        /// Picks from the most valuable down, and returns the bets in playing order: least valuable first.
        /// The caravan can cover all of them. Empty if nothing is worth betting on.
        /// </summary>
        /// <param name="colony">What the colony could bet.</param>
        /// <param name="caravan">What the caravan could bet, apart from silver.</param>
        /// <param name="silver">How much silver the caravan has.</param>
        /// <param name="cap">The most the top stake can be worth.</param>
        /// <param name="randomIndex">Given a count, returns a random index below it.</param>
        public static List<Bet> Choose(IReadOnlyList<Entry> colony, IReadOnlyList<Entry> caravan, int silver, float cap, Func<int, int> randomIndex)
        {
            return Choose(colony, caravan, silver, cap, MinTopStake, Rounds, randomIndex);
        }

        /// <summary>The same, with a minimum for the most valuable stake and a number of rounds.</summary>
        private static List<Bet> Choose(IReadOnlyList<Entry> colony, IReadOnlyList<Entry> caravan, int silver, float limit, float minimum, int rounds, Func<int, int> randomIndex)
        {
            var bets = new List<Bet>();
            var colonySide = new Side(colony, randomIndex);
            var caravanSide = new Side(caravan, randomIndex);
            while (bets.Count < rounds)
            {
                List<Pick> stakes = StakesWithin(limit);
                while (stakes.Count == 0 && limit >= minimum)
                {
                    limit *= Haggle;
                    stakes = StakesWithin(limit);
                }
                if (stakes.Count == 0)
                {
                    break;
                }
                Pick stake = colonySide.PickNearBest(stakes);
                List<Pick> prizes = PrizesFor(stake.Value).ToList();
                Pick prize = prizes.Count > 0 ? caravanSide.PickNearBest(prizes) : null;
                int added = SilverFor(stake.Value, prize?.Value ?? 0f);
                bets.Add(new Bet(stake, prize, added));
                colonySide.Use(stake);
                if (prize != null)
                {
                    caravanSide.Use(prize);
                }
                silver -= added;
                limit = stake.Value * StepDown;
                minimum = MinStake;
            }
            bets.Reverse();
            return bets;

            List<Pick> StakesWithin(float most) => colonySide.PicksWithin(most)
                .Where(p => p.Value >= minimum && (IsFair(p.Value, 0f) || PrizesFor(p.Value).Any()))
                .ToList();

            IEnumerable<Pick> PrizesFor(float value) => caravanSide.PicksWithin(value).Where(p => IsFair(value, p.Value));

            int SilverFor(float value, float prizeValue) => Math.Min(silver, (int)Math.Round(value - prizeValue));

            bool IsFair(float value, float prizeValue) => prizeValue + SilverFor(value, prizeValue) >= value * FairShare;
        }

        /// <summary>
        /// Goes back to a game that the player left to think about. Every wager that both sides can still cover stays
        /// the same. The others are replaced with something that fits between the ones that stay, if there is anything.
        /// </summary>
        /// <param name="waiting">The bets that were left, in playing order. Null for any with something in it that's gone.</param>
        /// <param name="colony">What the colony could bet now.</param>
        /// <param name="caravan">What the caravan could bet now, apart from silver.</param>
        /// <param name="silver">How much silver the caravan has now.</param>
        /// <param name="cap">The most a replacement can be worth.</param>
        /// <param name="randomIndex">Given a count, returns a random index below it.</param>
        /// <param name="isSame">Whether the first bet is still the one the player has seen.</param>
        public static List<Bet> Resume(IReadOnlyList<Bet> waiting, IReadOnlyList<Entry> colony, IReadOnlyList<Entry> caravan, int silver, float cap, Func<int, int> randomIndex, out bool isSame)
        {
            var bets = new List<Bet>();
            foreach (Bet bet in waiting)
            {
                bool isPossible = bet != null && bet.Silver <= silver && Has(colony, bet.Stake) && Has(caravan, bet.Prize);
                bets.Add(isPossible ? bet : null);
                silver -= isPossible ? bet.Silver : 0;
            }
            isSame = bets.Count > 0 && bets[0] != null;

            // From the most valuable down, like the first time.
            for (int i = bets.Count - 1; i >= 0; i--)
            {
                if (bets[i] != null)
                {
                    continue;
                }
                Bet below = bets.Take(i).LastOrDefault(b => b != null);
                Bet above = bets.Skip(i + 1).FirstOrDefault(b => b != null);
                float limit = above == null ? cap : above.Stake.Value * StepDown;
                float minimum = Math.Max(above == null ? MinTopStake : MinStake, below == null ? 0f : below.Stake.Value / StepDown);
                List<Entry> colonyLeft = Without(colony, bets.Select(b => b?.Stake));
                List<Entry> caravanLeft = Without(caravan, bets.Select(b => b?.Prize));
                bets[i] = Choose(colonyLeft, caravanLeft, silver, limit, minimum, rounds: 1, randomIndex).FirstOrDefault();
                silver -= bets[i]?.Silver ?? 0;
            }
            bets.RemoveAll(b => b == null);
            return bets;

            static bool Has(IReadOnlyList<Entry> side, Pick pick) => pick == null || pick.Parts.All(p => p.Count <= side[p.Option].MaxCount);

            static List<Entry> Without(IReadOnlyList<Entry> side, IEnumerable<Pick> picks)
            {
                var used = picks.Where(p => p != null).SelectMany(p => p.Parts.Select(x => x.Option)).ToHashSet();
                return side.Select((e, i) => used.Contains(i) ? e with { MaxCount = 0 } : e).ToList();
            }
        }

        /// <summary>What one side of the table still has to bet.</summary>
        private sealed class Side
        {
            private readonly IReadOnlyList<Entry> entries;
            private readonly Func<int, int> randomIndex;

            /// <summary>The unused options of each category, most valuable first.</summary>
            private readonly List<List<int>> categories;

            private readonly HashSet<int> categoriesUsed = new();
            private readonly Dictionary<int, int> singlesUsed = new();

            public Side(IReadOnlyList<Entry> entries, Func<int, int> randomIndex)
            {
                this.entries = entries;
                this.randomIndex = randomIndex;
                categories = Enumerable.Range(0, entries.Count)
                    .Where(i => entries[i].UnitValue > 0f && entries[i].MaxCount > 0)
                    .GroupBy(i => entries[i].Category)
                    .Select(g => g.OrderByDescending(i => entries[i].UnitValue).ToList())
                    .ToList();
            }

            /// <summary>
            /// Picks a category first, then a kind of thing, and then which of them, so that owning a whole herd
            /// doesn't make animals any likelier than steel. Prefers categories that haven't been bet yet.
            /// </summary>
            public Pick PickNearBest(List<Pick> picks)
            {
                float best = picks.Max(p => p.Value);
                List<Pick> near = picks.FindAll(p => p.Value >= best * CloseEnough);
                List<Pick> fresh = near.FindAll(p => !categoriesUsed.Contains(FirstOf(p).Category));
                List<Pick> category = RandomGroup(fresh.Count > 0 ? fresh : near, p => FirstOf(p).Category);
                List<Pick> kind = RandomGroup(category, p => FirstOf(p).Kind);
                return kind[randomIndex(kind.Count)];
            }

            private List<Pick> RandomGroup(List<Pick> picks, Func<Pick, int> key)
            {
                var groups = picks.GroupBy(key).ToList();
                return groups[randomIndex(groups.Count)].ToList();
            }

            private Entry FirstOf(Pick pick) => entries[pick.Parts[0].Option];

            public void Use(Pick pick)
            {
                categoriesUsed.Add(FirstOf(pick).Category);
                foreach ((int option, _) in pick.Parts)
                {
                    categories.ForEach(c => c.Remove(option));
                    if (IsSingle(option))
                    {
                        int kind = entries[option].Kind;
                        singlesUsed[kind] = singlesUsed.GetValueOrDefault(kind) + 1;
                    }
                }
            }

            /// <summary>For each option, a bet that starts with it and is filled up with similar things.</summary>
            public IEnumerable<Pick> PicksWithin(float limit)
            {
                return categories.SelectMany(c => c.Where(o => CanAdd(o, new(), limit)).Select(o => Fill(o, c, limit)));
            }

            /// <summary>Adds other kinds first, for variety, and then more of the same.</summary>
            private Pick Fill(int start, List<int> category, float limit)
            {
                var parts = new List<(int Option, int Count)>();
                var kinds = new HashSet<int>();
                float left = limit;
                // At first, only half the limit, to leave room for other kinds of goods.
                Add(start, limit / 2f);
                foreach (int option in category)
                {
                    if (kinds.Count < MaxKindsInBet && !kinds.Contains(entries[option].Kind))
                    {
                        AddIfWorthIt(option);
                    }
                }
                foreach (int option in category)
                {
                    if (kinds.Contains(entries[option].Kind) && parts.All(p => p.Option != option))
                    {
                        AddIfWorthIt(option);
                    }
                }
                // Whatever room is left goes to more of the goods that are already in.
                for (int i = 0; i < parts.Count; i++)
                {
                    (int option, int count) = parts[i];
                    float unitValue = entries[option].UnitValue;
                    int total = Math.Max(count, CountWithin(option, count * unitValue + left));
                    parts[i] = (option, total);
                    left -= (total - count) * unitValue;
                }
                return new Pick(parts, parts.Sum(p => p.Count * entries[p.Option].UnitValue));

                void AddIfWorthIt(int option)
                {
                    if (CanAdd(option, parts, left) && CountWithin(option, left) * entries[option].UnitValue >= limit * WorthAdding)
                    {
                        Add(option, left);
                    }
                }

                void Add(int option, float budget)
                {
                    int count = Math.Max(1, CountWithin(option, budget));
                    parts.Add((option, count));
                    kinds.Add(entries[option].Kind);
                    left -= count * entries[option].UnitValue;
                }
            }

            private bool CanAdd(int option, List<(int Option, int Count)> parts, float left)
            {
                Entry entry = entries[option];
                if (entry.UnitValue > left)
                {
                    return false;
                }
                List<int> singles = parts.ConvertAll(p => p.Option).FindAll(IsSingle);
                return !IsSingle(option)
                    || (singles.Count < MaxSinglesInBet
                        && singles.Count(o => entries[o].Kind == entry.Kind) + singlesUsed.GetValueOrDefault(entry.Kind) < MaxOfAKind);
            }

            private bool IsSingle(int option) => entries[option].MaxCount == 1;

            /// <summary>How many fit. Large amounts are rounded down to a multiple of 5.</summary>
            private int CountWithin(int option, float budget)
            {
                int count = (int)Math.Min(entries[option].MaxCount, budget / entries[option].UnitValue);
                return count >= 20 ? count - (count % 5) : count;
            }
        }
    }
}
