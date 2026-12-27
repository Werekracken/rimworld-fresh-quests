using System;
using System.Collections.Generic;
using System.Linq;
using FreshQuests.Gambler;
using Xunit;
using Entry = FreshQuests.Gambler.StakeLadder.Entry;

namespace FreshQuests.Tests
{
    public class StakeLadderTests
    {
        private const int PlentyOfSilver = 100000;

        private static readonly List<Entry> Nothing = new();

        private static int First(int count) => 0;

        [Fact]
        public void Stakes_are_played_from_least_to_most_valuable()
        {
            var colony = new List<Entry> { new(1, 1, 900f, 1), new(2, 2, 500f, 1), new(3, 3, 200f, 1), new(4, 4, 50f, 1) };

            var bets = StakeLadder.Choose(colony, Nothing, PlentyOfSilver, 1000f, First);

            Assert.Equal(new[] { 2, 1, 0 }, bets.Select(b => Assert.Single(b.Stake.Parts).Option));
        }

        [Fact]
        public void Every_colony_gets_rising_stakes_within_the_cap()
        {
            var random = new Random(1);
            for (int run = 0; run < 2000; run++)
            {
                var colony = RandomEntries(random);
                float cap = StakeLadder.CapFor(random.Next(0, 300000));

                var stakes = StakeLadder.Choose(colony, RandomEntries(random), random.Next(2000), cap, random.Next).ConvertAll(b => b.Stake);

                Assert.True(stakes.Count <= StakeLadder.Rounds);
                AssertUsesOnlyWhatThereIs(colony, stakes);
                Assert.All(stakes, p => Assert.InRange(p.Value, StakeLadder.MinStake, cap));
                for (int i = 1; i < stakes.Count; i++)
                {
                    Assert.True(stakes[i - 1].Value <= stakes[i].Value * StakeLadder.StepDown + 0.01f);
                }
                if (stakes.Count > 0)
                {
                    Assert.True(stakes[^1].Value >= StakeLadder.MinTopStake);
                }
            }
        }

        [Fact]
        public void The_caravan_can_pay_every_prize_from_its_stock_at_a_fair_value()
        {
            var random = new Random(2);
            for (int run = 0; run < 2000; run++)
            {
                var caravan = RandomEntries(random);
                int silver = random.Next(2000);

                var bets = StakeLadder.Choose(RandomEntries(random), caravan, silver, StakeLadder.CapFor(random.Next(0, 300000)), random.Next);

                var prizes = bets.Select(b => b.Prize).Where(p => p != null).ToList();
                AssertUsesOnlyWhatThereIs(caravan, prizes);
                Assert.All(bets, b => Assert.True(b.Silver >= 0));
                Assert.True(bets.Sum(b => b.Silver) <= silver);
                Assert.All(bets, b => Assert.InRange((b.Prize?.Value ?? 0f) + b.Silver, b.Stake.Value * StakeLadder.FairShare, b.Stake.Value + 1f));
            }
        }

        [Fact]
        public void A_pair_of_animals_can_be_won_together()
        {
            var caravan = new List<Entry> { new(2, 2, 300f, 1), new(2, 2, 280f, 1) };

            var bet = Assert.Single(StakeLadder.Choose(new List<Entry> { new(1, 1, 600f, 1) }, caravan, 1000, 1000f, First));

            Assert.Equal(new[] { (0, 1), (1, 1) }, bet.Prize.Parts);
            Assert.Equal(20, bet.Silver);
        }

        [Fact]
        public void No_more_than_five_of_a_kind_are_bet_in_a_whole_game()
        {
            var herd = Enumerable.Repeat(new Entry(1, 1, 100f, 1), 50).ToList();

            var bets = StakeLadder.Choose(herd, herd, PlentyOfSilver, 5000f, First);

            Assert.Equal(StakeLadder.MaxOfAKind, bets.Sum(b => b.Stake.Parts.Count));
            Assert.Equal(StakeLadder.MaxOfAKind, bets.Where(b => b.Prize != null).Sum(b => b.Prize.Parts.Count));
        }

        [Fact]
        public void Owning_a_herd_does_not_make_animals_a_likelier_stake()
        {
            var random = new Random(3);
            var herd = Enumerable.Repeat(new Entry(1, 1, 300f, 1), 20);
            var colony = herd.Append(new Entry(2, 2, 300f, 1)).Append(new Entry(3, 3, 1f, 300)).ToList();

            int herdBets = Enumerable.Range(0, 3000).Count(_ => StakeLadder.Choose(colony, Nothing, PlentyOfSilver, 300f, random.Next)[^1].Stake.Parts[0].Option < 20);

            Assert.InRange(herdBets, 900, 1100); // One in three, like the other two kinds.
        }

        [Fact]
        public void Similar_things_are_bet_together()
        {
            const int Weapons = 1;
            var colony = new List<Entry> { new(Weapons, 1, 300f, 1), new(Weapons, 1, 250f, 1), new(Weapons, 2, 200f, 1), new(2, 3, 150f, 1) };

            var bet = StakeLadder.Choose(colony, Nothing, PlentyOfSilver, 800f, First)[^1];

            Assert.Equal(new[] { (0, 1), (2, 1), (1, 1) }, bet.Stake.Parts); // Another kind first, then more of the same.
        }

        [Fact]
        public void Similar_goods_share_a_bet()
        {
            var colony = new List<Entry> { new(1, 1, 2f, 1000), new(1, 2, 1f, 1000) };

            var bet = StakeLadder.Choose(colony, Nothing, PlentyOfSilver, 1000f, First)[^1];

            Assert.Equal(new[] { (0, 250), (1, 500) }, bet.Stake.Parts);
        }

        [Fact]
        public void Each_round_is_about_something_different_if_possible()
        {
            var colony = Enumerable.Range(0, 60).Select(i => new Entry(i / 20, i / 20, 100f, 1)).ToList();

            var bets = StakeLadder.Choose(colony, Nothing, PlentyOfSilver, 500f, new Random(4).Next);

            Assert.Equal(StakeLadder.Rounds, bets.Select(b => colony[b.Stake.Parts[0].Option].Category).Distinct().Count());
        }

        [Fact]
        public void Silver_makes_up_the_difference_when_the_prize_is_worth_less()
        {
            var bet = Assert.Single(StakeLadder.Choose(new List<Entry> { new(1, 1, 500f, 1) }, new List<Entry> { new(2, 2, 420f, 1) }, 1000, 1000f, First));

            Assert.Equal(420f, bet.Prize.Value);
            Assert.Equal(80, bet.Silver);
        }

        [Fact]
        public void Goods_are_bet_in_a_smaller_amount_when_the_caravan_is_poor()
        {
            var bet = Assert.Single(StakeLadder.Choose(new List<Entry> { new(1, 1, 1f, 5000) }, Nothing, 400, 1000f, First));

            Assert.InRange(bet.Stake.Value, StakeLadder.MinTopStake, 400f / StakeLadder.FairShare);
        }

        [Fact]
        public void There_is_no_bet_the_caravan_cannot_match()
        {
            Assert.Empty(StakeLadder.Choose(new List<Entry> { new(1, 1, 500f, 1) }, new List<Entry> { new(2, 2, 100f, 1) }, 200, 1000f, First));
        }

        [Fact]
        public void Goods_are_bet_in_an_amount_that_fits_the_cap()
        {
            var bet = Assert.Single(StakeLadder.Choose(new List<Entry> { new(1, 1, 9f, 1000) }, Nothing, PlentyOfSilver, 700f, First));

            Assert.Equal(75, Assert.Single(bet.Stake.Parts).Count); // 77 fit, rounded down to a multiple of 5.
            Assert.Equal(675f, bet.Stake.Value);
        }

        [Fact]
        public void There_is_no_bet_without_a_stake_worth_300_silver()
        {
            Assert.Empty(StakeLadder.Choose(new List<Entry> { new(1, 1, 299f, 1), new(2, 2, 150f, 1) }, Nothing, PlentyOfSilver, 1000f, First));
            Assert.Empty(StakeLadder.Choose(Nothing, Nothing, PlentyOfSilver, 1000f, First));
        }

        [Fact]
        public void Items_too_valuable_for_the_colony_are_left_alone()
        {
            Assert.Empty(StakeLadder.Choose(new List<Entry> { new(1, 1, 5000f, 1) }, Nothing, PlentyOfSilver, 1000f, First));
        }

        [Theory]
        [InlineData(0f, 400f)]
        [InlineData(20000f, 1000f)]
        [InlineData(1000000f, 5000f)]
        public void The_cap_follows_colony_wealth_within_limits(float wealth, float cap)
        {
            Assert.Equal(cap, StakeLadder.CapFor(wealth), 1f);
        }

        [Fact]
        public void Thinking_about_it_changes_nothing_if_everything_is_still_there()
        {
            var random = new Random(3);
            for (int run = 0; run < 2000; run++)
            {
                var colony = RandomEntries(random);
                var caravan = RandomEntries(random);
                int silver = random.Next(2000);
                float cap = StakeLadder.CapFor(random.Next(0, 300000));
                var before = StakeLadder.Choose(colony, caravan, silver, cap, random.Next);

                var after = StakeLadder.Resume(before, colony, caravan, silver, cap, random.Next, out bool isSame);

                Assert.Equal(before, after);
                Assert.Equal(before.Count > 0, isSame);
            }
        }

        [Fact]
        public void The_wager_on_offer_stays_the_same_if_a_later_one_is_gone()
        {
            var colony = new List<Entry> { new(1, 1, 900f, 1), new(2, 2, 500f, 1), new(3, 3, 200f, 1), new(4, 4, 950f, 1) };
            var before = StakeLadder.Choose(colony, Nothing, PlentyOfSilver, 940f, First);
            var now = colony.ToList();
            now[0] = now[0] with { MaxCount = 0 };

            var after = StakeLadder.Resume(before, now, Nothing, PlentyOfSilver, 1000f, First, out bool isSame);

            Assert.True(isSame);
            Assert.Equal(before[0], after[0]);
            Assert.Equal(new[] { 2, 1, 3 }, after.Select(b => Assert.Single(b.Stake.Parts).Option));
        }

        [Fact]
        public void Another_wager_is_offered_if_the_one_on_offer_is_gone()
        {
            var colony = new List<Entry> { new(1, 1, 900f, 1), new(2, 2, 500f, 1), new(3, 3, 200f, 1) };
            var before = StakeLadder.Choose(colony, Nothing, PlentyOfSilver, 1000f, First);

            var after = StakeLadder.Resume(new[] { null, before[2] }, colony, Nothing, PlentyOfSilver, 1000f, First, out bool isSame);

            Assert.False(isSame);
            Assert.Equal(new[] { 1, 0 }, after.Select(b => Assert.Single(b.Stake.Parts).Option));
        }

        [Fact]
        public void Coming_back_never_offers_more_rounds_or_more_than_there_is()
        {
            var random = new Random(4);
            for (int run = 0; run < 2000; run++)
            {
                var colony = RandomEntries(random);
                var caravan = RandomEntries(random);
                int silver = random.Next(2000);
                float cap = StakeLadder.CapFor(random.Next(0, 300000));
                var before = StakeLadder.Choose(colony, caravan, silver, cap, random.Next).Skip(random.Next(2)).ToList();
                // Some things are used up or traded away in the meantime.
                colony = colony.ConvertAll(e => random.Next(4) == 0 ? e with { MaxCount = e.MaxCount / 2 } : e);
                caravan = caravan.ConvertAll(e => random.Next(4) == 0 ? e with { MaxCount = e.MaxCount / 2 } : e);
                silver = random.Next(silver + 1);

                var after = StakeLadder.Resume(before, colony, caravan, silver, cap, random.Next, out bool isSame);

                Assert.True(after.Count <= before.Count);
                Assert.True(after.Sum(b => b.Silver) <= silver);
                Assert.All(after.SelectMany(b => b.Stake.Parts), p => Assert.InRange(p.Count, 1, colony[p.Option].MaxCount));
                Assert.All(after.Where(b => b.Prize != null).SelectMany(b => b.Prize.Parts), p => Assert.InRange(p.Count, 1, caravan[p.Option].MaxCount));
                Assert.Equal(after.Count, after.Select(b => b.Stake.Value).Distinct().Count());
                Assert.Equal(after.OrderBy(b => b.Stake.Value), after);
                if (isSame)
                {
                    Assert.Equal(before[0], after[0]);
                }
            }
        }

        private static void AssertUsesOnlyWhatThereIs(List<Entry> entries, List<StakeLadder.Pick> picks)
        {
            var used = picks.SelectMany(p => p.Parts.Select(x => x.Option)).ToList();
            Assert.Equal(used.Count, used.Distinct().Count());
            Assert.All(picks, p =>
            {
                Assert.Single(p.Parts.Select(x => entries[x.Option].Category).Distinct());
                Assert.InRange(p.Parts.Select(x => entries[x.Option].Kind).Distinct().Count(), 1, StakeLadder.MaxKindsInBet);
                Assert.InRange(p.Parts.Count(x => entries[x.Option].MaxCount == 1), 0, StakeLadder.MaxSinglesInBet);
                Assert.All(p.Parts, x => Assert.InRange(x.Count, 1, entries[x.Option].MaxCount));
                Assert.Equal(p.Parts.Sum(x => entries[x.Option].UnitValue * x.Count), p.Value, 0.1f);
            });
            Assert.All(used.Where(i => entries[i].MaxCount == 1).GroupBy(i => entries[i].Kind), g => Assert.InRange(g.Count(), 1, StakeLadder.MaxOfAKind));
        }

        private static List<Entry> RandomEntries(Random random)
        {
            return Enumerable.Range(0, random.Next(0, 30))
                .Select(_ => random.Next(12))
                .Select(kind => new Entry(kind / 3, kind, (float)(random.NextDouble() * 1500), random.Next(2) == 0 ? 1 : random.Next(1, 400)))
                .ToList();
        }
    }
}
