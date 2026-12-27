using System;
using System.Linq;
using FreshQuests.Sleep;
using Xunit;

namespace FreshQuests.Tests
{
    public class SleepRulesTests
    {
        private const int Hour = 2500;

        [Theory]
        [InlineData(8f, 24)] // Right after a morning, the next one is a day away.
        [InlineData(14f, 18)]
        [InlineData(20f, 12)]
        [InlineData(21f, 35)] // Too late for a full night, so it waits for the next one.
        [InlineData(2f, 30)]
        [InlineData(0f, 32)]
        public void A_morning_always_has_a_whole_night_before_it(float hour, int expectedHours)
        {
            Assert.Equal(expectedHours * Hour, SleepRules.TicksToMorning(hour));
        }

        /// <summary>The first is the game's own schedule, and the rest are ones that players make.</summary>
        [Theory]
        [InlineData(22, 6)]
        [InlineData(11, 19)] // Night owls.
        [InlineData(17, 1)]
        [InlineData(3, 11)]
        public void The_researcher_is_up_while_the_colony_sleeps(int from, int to)
        {
            bool Asleep(int hour) => from < to ? hour >= from && hour < to : hour >= from || hour < to;

            int bed = SleepRules.BedHour(hour => Asleep(hour) ? 5 : 0);

            Assert.DoesNotContain(Enumerable.Range(0, 24), hour => SleepRules.IsInBed(hour, bed) && Asleep(hour));
        }

        [Fact]
        public void The_researcher_usually_sleeps_when_a_night_owl_would()
        {
            int bed = SleepRules.BedHour(hour => hour is >= 22 or < 6 ? 5 : 0);

            Assert.Equal(Enumerable.Range(11, 8), Enumerable.Range(0, 24).Where(hour => SleepRules.IsInBed(hour, bed)));
        }

        [Fact]
        public void The_researcher_suits_most_of_a_mixed_colony()
        {
            // Four sleep at night, and one in the day.
            int bed = SleepRules.BedHour(hour => (hour is >= 22 or < 6 ? 4 : 0) + (hour is >= 11 and < 19 ? 1 : 0));

            Assert.DoesNotContain(Enumerable.Range(0, 24), hour => SleepRules.IsInBed(hour, bed) && (hour is >= 22 or < 6));
        }

        /// <summary>Something will probably turn up, but it's never certain, whatever the size of the colony.</summary>
        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        [InlineData(10)]
        [InlineData(50)]
        public void A_whole_study_probably_reveals_something(int dreamers)
        {
            double nothing = Math.Pow(1.0 - SleepRules.RevealChance(dreamers), dreamers * SleepRules.Nights);

            Assert.InRange(1.0 - nothing, 0.8, 0.95);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(10)]
        [InlineData(50)]
        public void A_whole_study_reveals_only_a_few_on_average(int dreamers)
        {
            Assert.InRange(SleepRules.RevealChance(dreamers) * dreamers * SleepRules.Nights, 1.0, 2.5);
        }

        [Fact]
        public void Nothing_is_revealed_if_nobody_is_left_to_find_out_about()
        {
            Assert.Equal(0f, SleepRules.RevealChance(0));
        }

        [Fact]
        public void Everyone_studied_earns_the_same()
        {
            Assert.Equal(new[] { 0, 40, 80, 120 }, Enumerable.Range(0, 4).Select(SleepRules.PayFor));
        }
    }
}
