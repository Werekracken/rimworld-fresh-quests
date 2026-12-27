using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FreshQuests.Loan;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>Checks that each venture has a whole story, because a missing part would only show up in one ending.</summary>
    public class LoanVentureTests
    {
        private static readonly string[] Parts = { "label", "purpose", "pitch", "trouble", "buyerRemark", "claimantRemark", "note", "filler", "keepsake" };

        private static readonly List<XElement> Ventures = ModTextTests.Defs().Where(d => d.Name.LocalName.EndsWith("LoanVentureDef", StringComparison.Ordinal)).ToList();

        [Fact]
        public void Every_venture_has_every_part_of_its_story()
        {
            Assert.NotEmpty(Ventures);
            Assert.All(Ventures, venture =>
            {
                Assert.All(Parts, part => Assert.False(string.IsNullOrWhiteSpace(venture.Element(part)?.Value), $"no {part}"));

                var stages = venture.Element("stages").Elements("li").ToList();
                Assert.Equal(LoanRules.RideRisks.Length + 1, stages.Count);
                Assert.All(stages, stage => Assert.True(stage.Element("returned") != null && stage.Element("lost") != null));
                // There's a reason to let it ride at every stage but the last.
                Assert.Equal(stages.SkipLast(1), stages.Where(stage => stage.Element("ride") != null));
            });
        }

        [Fact]
        public void The_least_advanced_factions_have_a_choice_of_ventures()
        {
            Assert.True(Ventures.Count(v => v.Element("minTechLevel") == null) >= 3);
        }

        /// <summary>The game only fills in the borrower here, and doesn't capitalize a pronoun at the very start.</summary>
        [Fact]
        public void The_stories_only_use_what_the_game_can_fill_in()
        {
            Assert.All(Ventures.SelectMany(v => v.Descendants()).Where(e => !e.HasElements && e.Name.LocalName != "rivals"), part =>
            {
                string person = part.Name.LocalName.EndsWith("Remark", StringComparison.Ordinal) ? "BORROWER" : "PAWN";
                Assert.All(Regex.Matches(part.Value, @"\{([^}]*)\}"), m => Assert.Matches($"^{person}_(nameDef|pronoun|objective|possessive)$", m.Groups[1].Value));
                Assert.DoesNotMatch(@"^\{\w+_(pronoun|objective|possessive)\}", part.Value);
            });
        }

        [Fact]
        public void Some_failures_end_in_a_raid_and_some_in_a_feud()
        {
            var after = Ventures.Descendants("afterLost").Select(e => Enum.Parse<LoanRules.Aftermath>(e.Value)).ToList();

            Assert.Contains(LoanRules.Aftermath.Raid, after);
            Assert.Contains(LoanRules.Aftermath.Feud, after);
            Assert.All(Ventures.Where(v => v.Descendants("afterLost").Any(e => e.Value == "Feud")), v => Assert.Contains("{0}", v.Element("rivals")?.Value));
            // The borrower takes the case back after paying, so there's nothing left to fight over.
            Assert.All(Ventures.Descendants("afterRepaid"), e => Assert.Equal(LoanRules.Aftermath.Raid, Enum.Parse<LoanRules.Aftermath>(e.Value)));
        }
    }
}
