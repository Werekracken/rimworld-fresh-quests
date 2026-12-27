using System;
using Xunit;

namespace FreshQuests.Tests
{
    public class TechRulesTests
    {
        // The same numbers as the game's levels.
        private const int Undefined = 0;
        private const int Neolithic = 2;
        private const int Medieval = 3;
        private const int Industrial = 4;
        private const int Ultra = 6;

        [Theory]
        [InlineData(Neolithic, Neolithic)]
        [InlineData(Neolithic, Undefined)]
        [InlineData(Ultra, Neolithic)]
        [InlineData(Neolithic, null)]
        public void Something_without_a_minimum_suits_everyone(int colony, int? visitors)
        {
            Assert.True(TechRules.Suits(Undefined, colony, visitors));
        }

        [Theory]
        [InlineData(Industrial, Industrial, true)]
        [InlineData(Ultra, Ultra, true)]
        [InlineData(Medieval, Industrial, false)]
        [InlineData(Industrial, Medieval, false)]
        [InlineData(Ultra, Neolithic, false)]
        [InlineData(Neolithic, Ultra, false)]
        public void Both_the_colony_and_the_visitor_have_to_reach_the_minimum(int colony, int visitors, bool suits)
        {
            Assert.Equal(suits, TechRules.Suits(Industrial, colony, visitors));
        }

        [Theory]
        [InlineData(Industrial, true)]
        [InlineData(Medieval, false)]
        public void Only_the_colony_counts_without_a_visitor(int colony, bool suits)
        {
            Assert.Equal(suits, TechRules.Suits(Industrial, colony, visitors: null));
        }

        [Fact]
        public void A_colony_is_as_advanced_as_its_best_research()
        {
            Assert.Equal(Industrial, TechRules.ColonyLevel(Neolithic, new[] { Neolithic, Industrial, Medieval }));
        }

        [Fact]
        public void A_colony_is_never_less_advanced_than_it_started()
        {
            Assert.Equal(Industrial, TechRules.ColonyLevel(Industrial, new[] { Neolithic, Undefined }));
            Assert.Equal(Neolithic, TechRules.ColonyLevel(Neolithic, Array.Empty<int>()));
        }
    }
}
