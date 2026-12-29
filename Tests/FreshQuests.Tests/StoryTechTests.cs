using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>Checks that leaving out the stories that don't suit a colony's technology never leaves too few.</summary>
    public class StoryTechTests
    {
        /// <summary>Every kind of story in the mod, including those of quests added later.</summary>
        private static readonly List<string> Kinds = Regex.Matches(ModTextTests.Source, @"\bclass (\w+) : StoryDef\b").Select(m => m.Groups[1].Value).ToList();

        /// <summary>The game's levels that a story could need. Anything lower suits everyone, so it shouldn't be set at all.</summary>
        private static readonly string[] Levels = { "Medieval", "Industrial", "Spacer", "Ultra", "Archotech" };

        internal static readonly List<XElement> Stories = ModTextTests.Defs().Where(d => Kinds.Contains(Kind(d))).ToList();

        [Fact]
        public void Every_quest_has_a_choice_of_stories_that_suit_anyone()
        {
            Assert.NotEmpty(Kinds);
            Assert.All(Kinds, kind => Assert.True(Stories.Count(s => Kind(s) == kind && s.Element("minTechLevel") == null) >= 4, kind));
        }

        [Fact]
        public void Every_minimum_is_a_level_in_the_game()
        {
            Assert.All(Stories.Elements("minTechLevel"), level => Assert.Contains(level.Value, Levels));
        }

        private static string Kind(XElement def) => def.Name.LocalName.Split('.')[^1];
    }
}
