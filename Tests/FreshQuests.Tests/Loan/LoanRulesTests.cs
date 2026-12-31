using System;
using System.Linq;
using FreshQuests.Loan;
using Xunit;
using Claim = FreshQuests.Loan.LoanRules.Claim;
using Contents = FreshQuests.Loan.LoanRules.Contents;
using Debt = FreshQuests.Loan.LoanRules.Debt;

namespace FreshQuests.Tests
{
    public class LoanRulesTests
    {
        private const int Day = 60000;

        private static readonly float[] Rolls = { 0f, 0.25f, 0.5f, 0.75f, 0.999f };

        [Theory]
        [InlineData(LoanRules.MinSilver, 75, 150, 250)]
        [InlineData(2345, 350, 700, 1170)]
        [InlineData(100000, 1500, 3000, 5000)]
        public void The_amounts_are_shares_of_the_colonys_silver_up_to_a_limit(int silver, int small, int medium, int large)
        {
            Assert.Equal(new[] { small, medium, large }, LoanRules.Amounts(silver));
        }

        [Fact]
        public void A_debt_grows_by_the_same_amount_each_day()
        {
            Debt debt = Debt.New(1000, 5 * Day);

            Assert.Equal(1000, debt.Owed(5 * Day));
            Assert.Equal(1030, debt.Owed(6 * Day));
            Assert.Equal(1300, debt.Owed(15 * Day));
        }

        [Fact]
        public void A_second_loan_only_earns_from_when_its_made()
        {
            Debt debt = Debt.New(1000, 0).Add(500, 10 * Day);

            Assert.Equal(1800, debt.Owed(10 * Day));
            Assert.Equal(1845, debt.Owed(11 * Day));
        }

        [Fact]
        public void Letting_it_ride_lends_everything_owed_at_a_better_rate()
        {
            Debt debt = Debt.New(1000, 0).Ride(10 * Day);

            Assert.Equal(1300, debt.Owed(10 * Day));
            Assert.Equal(1352, debt.Owed(11 * Day));
        }

        [Fact]
        public void The_buyer_offers_a_profit_but_waiting_pays_more()
        {
            int soonest = Debt.New(1000, 0).Owed(LoanRules.TermTicks(0f));

            Assert.All(Rolls, roll => Assert.InRange(LoanRules.BuyerOffer(1000, roll), 1001, soonest - 1));
        }

        [Fact]
        public void The_case_is_never_worth_more_than_the_loan()
        {
            Assert.All(Enum.GetValues<Contents>().SelectMany(c => Rolls.Select(r => LoanRules.CaseValue(1000, c, r))), value => Assert.InRange(value, 1f, 1000f));
        }

        [Fact]
        public void A_stolen_case_holds_valuables()
        {
            Assert.All(Rolls, roll => Assert.Equal(Contents.Valuables, LoanRules.ContentsFor(stolen: true, roll)));
            Assert.Equal(2, Rolls.Select(roll => LoanRules.ContentsFor(stolen: false, roll)).Distinct().Count());
        }

        [Fact]
        public void Claims_can_be_honest_or_give_themselves_away()
        {
            Assert.Equal(Enum.GetValues<Claim>(), Rolls.Select(LoanRules.ClaimFor).Distinct());
        }

        [Fact]
        public void A_complication_always_comes_before_the_borrower_does()
        {
            Assert.All(Rolls, roll =>
            {
                int term = LoanRules.TermTicks(roll);
                Assert.All(Rolls, r => Assert.InRange(LoanRules.EventTicks(term, r), 1, term - Day));
            });
        }

        [Fact]
        public void Letting_it_ride_gets_riskier_but_is_still_worth_it_on_average()
        {
            Assert.True(LoanRules.RideRisks[1] > LoanRules.RideRisks[0]);
            float average = Debt.New(1000, 0).Ride(0).Owed(LoanRules.RideTicks(0.5f)) / 1000f;
            Assert.All(LoanRules.RideRisks, risk => Assert.True((1f - risk) * average > 1f));
        }

        [Fact]
        public void Helping_never_turns_success_into_ruin()
        {
            Assert.All(Rolls, roll => Assert.False(LoanRules.RescueFails(helped: true, roll) && !LoanRules.RescueFails(helped: false, roll)));
            Assert.Contains(Rolls, roll => LoanRules.RescueFails(helped: false, roll) && !LoanRules.RescueFails(helped: true, roll));
            Assert.Contains(Rolls, roll => LoanRules.RescueFails(helped: true, roll));
        }

        [Theory]
        [InlineData(35, 400)]
        [InlineData(1000, 750)]
        [InlineData(10000, 2500)]
        public void Each_side_of_a_feud_is_weaker_than_a_usual_raid_within_limits(float threat, float expected)
        {
            Assert.Equal(expected, LoanRules.FeudPoints(threat));
        }

        [Theory]
        [InlineData(100, 75)]
        [InlineData(1000, 750)]
        [InlineData(10000, 7500)]
        public void Each_rival_raid_is_three_quarters_of_a_usual_raid(float threat, float expected)
        {
            Assert.Equal(expected, LoanRules.RivalRaidPoints(threat));
        }
    }
}
