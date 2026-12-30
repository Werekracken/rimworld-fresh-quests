using System.Globalization;
using System.Linq;
using Xunit;

namespace FreshQuests.Tests
{
    public class BalanceTests
    {
        [Theory]
        [InlineData(1f)]
        [InlineData(1.8f)]
        public void Mine_are_normally_as_likely_as_the_likeliest_other_quest(float likeliest)
        {
            Assert.Equal(likeliest, BalanceRules.TargetWeight(likeliest, defWeight: 1f, howOften: 1f));
        }

        [Fact]
        public void The_slider_multiplies_how_likely_mine_are()
        {
            Assert.Equal(3.6f, BalanceRules.TargetWeight(likeliest: 1.8f, defWeight: 1f, howOften: 2f), 0.001f);
        }

        /// <summary>Otherwise, one of mine would be likelier than any other quest, even at the normal setting.</summary>
        [Fact]
        public void No_def_makes_a_quest_likelier_than_the_others()
        {
            var weights = ModTextTests.Defs().Select(d => d.Element("rootSelectionWeight")?.Value).Where(w => w != null).Select(w => float.Parse(w, CultureInfo.InvariantCulture)).ToList();

            Assert.NotEmpty(weights);
            Assert.All(weights, weight => Assert.InRange(weight, 0f, 1f));
        }

        [Theory]
        [InlineData(0.5f, 0.25f)]
        [InlineData(1f, 0.5f)]
        [InlineData(10f, 1f)]
        public void The_slider_changes_the_gamblers_chance_up_to_certain(float howOften, float chance)
        {
            Assert.Equal(chance, BalanceRules.GamblerChance(howOften));
        }
    }
}
