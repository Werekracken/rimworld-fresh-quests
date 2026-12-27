using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FreshQuests.Sleep;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>Checks that each shared dream has a whole story, because a missing part would only show up on one night.</summary>
    public class SleepDreamTests
    {
        private static readonly List<XElement> Dreams = ModTextTests.Defs().Where(d => d.Name.LocalName.EndsWith("SleepDreamDef", StringComparison.Ordinal)).ToList();

        [Fact]
        public void There_are_enough_dreams_for_many_studies()
        {
            Assert.True(Dreams.Count >= 8);
        }

        [Fact]
        public void Every_dream_has_a_part_for_each_night_and_both_ways_to_leave()
        {
            Assert.All(Dreams, dream =>
            {
                Assert.All(new[] { "label", "finished", "unfinished" }, part => Assert.False(string.IsNullOrWhiteSpace(dream.Element(part)?.Value), $"no {part}"));
                var nights = dream.Element("nights").Elements("li").Select(li => li.Value).ToList();
                Assert.Equal(SleepRules.Nights, nights.Count);
                Assert.DoesNotContain(nights, string.IsNullOrWhiteSpace);
            });
        }

        /// <summary>The game only fills in the researcher, and only in the remarks. It doesn't capitalize a pronoun at the very start.</summary>
        [Fact]
        public void The_dreams_only_use_what_the_game_can_fill_in()
        {
            Assert.All(Dreams.Descendants("li"), night => Assert.DoesNotContain("{", night.Value));
            Assert.All(Dreams.SelectMany(d => new[] { d.Element("finished"), d.Element("unfinished") }), remark =>
            {
                Assert.All(Regex.Matches(remark.Value, @"\{([^}]*)\}"), m => Assert.Matches("^PAWN_(nameDef|pronoun|objective|possessive)$", m.Groups[1].Value));
                Assert.DoesNotMatch(@"(^|[.!?""] )\{PAWN_(pronoun|objective|possessive)\}", remark.Value.Replace(",\" {", ", {", StringComparison.Ordinal));
            });
        }
    }
}
