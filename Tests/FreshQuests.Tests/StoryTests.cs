using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FreshQuests.Sculpture;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>
    /// Checks that each of the gambler's tales and the sculpture visitor's stories is whole, because a missing part
    /// would only show up in one ending.
    /// </summary>
    public class StoryTests
    {
        private static readonly string[] SpokenTaleParts = { "opening", "middle", "last" };
        private static readonly string[] TaleParts = { "label", "rumor", "opening", "middle", "last", "cleanedOut", "won", "stopped", "refused" };
        private static readonly string[] StoryParts = { "label", "reason", "arrival", "topic", "refused", "disappointed", "pleased", "delighted", "emptyHanded" };

        private static readonly List<XElement> Tales = DefsOf("GamblerTaleDef");
        private static readonly List<XElement> Stories = DefsOf("SculptureStoryDef");

        [Fact]
        public void There_are_enough_stories_for_many_quests()
        {
            Assert.True(Tales.Count >= 6);
            Assert.True(Stories.Count >= 6);
        }

        [Fact]
        public void Every_story_has_every_part()
        {
            Assert.All(Tales, tale => AssertHas(tale, TaleParts));
            Assert.All(Stories, story =>
            {
                AssertHas(story, StoryParts);
                var confessions = story.Element("confessions").Elements("li").Select(li => li.Value).ToList();
                Assert.Equal(SculptureRules.Confessions, confessions.Count);
                Assert.DoesNotContain(confessions, string.IsNullOrWhiteSpace);
            });
        }

        /// <summary>The game only fills in the person telling it, and doesn't capitalize a pronoun at the start of a sentence.</summary>
        [Fact]
        public void The_stories_only_use_what_the_game_can_fill_in()
        {
            Assert.All(Tales.Concat(Stories).SelectMany(s => s.Descendants()).Where(e => !e.HasElements), part =>
            {
                Assert.All(Regex.Matches(part.Value, @"\{([^}]*)\}"), m => Assert.Matches("^PAWN_(nameDef|pronoun|objective|possessive)$", m.Groups[1].Value));
                if (part.Name.LocalName != "topic")
                {
                    Assert.DoesNotMatch(@"(^|[.!?""] )\{PAWN_(pronoun|objective|possessive)\}", part.Value.Replace(",\" {", ", {", StringComparison.Ordinal));
                }
            });
        }

        /// <summary>These already go inside quotation marks.</summary>
        [Fact]
        public void What_people_say_has_no_quotation_marks_of_its_own()
        {
            var spoken = Tales.SelectMany(t => SpokenTaleParts.Select(part => t.Element(part).Value)).Concat(Stories.Descendants("li").Select(li => li.Value));

            Assert.All(spoken, text => Assert.DoesNotContain("\"", text));
        }

        /// <summary>The gambler's window also has to fit both sides of the bet, or else the text scrolls.</summary>
        [Fact]
        public void The_gambler_keeps_it_short()
        {
            Assert.All(Tales.SelectMany(t => SpokenTaleParts.Select(part => t.Element(part).Value)), text => Assert.InRange(text.Length, 1, 200));
        }

        private static void AssertHas(XElement def, string[] parts)
        {
            Assert.All(parts, part => Assert.False(string.IsNullOrWhiteSpace(def.Element(part)?.Value), $"{def.Element("defName")?.Value} has no {part}"));
        }

        private static List<XElement> DefsOf(string type) => ModTextTests.Defs().Where(d => d.Name.LocalName.EndsWith($".{type}", StringComparison.Ordinal)).ToList();
    }
}
