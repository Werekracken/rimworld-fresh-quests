using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>
    /// Checks the rules that RimWorld builds quest text, art descriptions, and log entries from. In play, a
    /// mistake in these only shows up when the game happens to pick the wrong one.
    /// </summary>
    public class TextRuleTests
    {
        /// <summary>Rules we use from the game's own art descriptions.</summary>
        internal static readonly string[] FromTheGame = { "style_clause" };

        /// <summary>Where the game starts, for the kinds of text that our code doesn't ask for by name.</summary>
        private static readonly string[] GameRoots = { "questName", "questDescription", "r_logentry" };

        /// <summary>The people in a log entry, whose names and so on the game fills in.</summary>
        private static readonly string[] GamePeople = { "INITIATOR", "RECIPIENT" };

        private sealed record Rule(string Keyword, string Constraints, string Text);

        [Fact]
        public void Every_symbol_can_be_filled_in()
        {
            Assert.All(RulesByDef(), def =>
            {
                var keywords = def.Rules.Select(r => r.Keyword).ToHashSet();
                Assert.All(def.Rules.SelectMany(SymbolsIn), symbol =>
                    Assert.True(keywords.Contains(symbol) || FromTheGame.Contains(symbol) || IsSetByCode(symbol), $"{def.Name} uses [{symbol}], which nothing defines."));
            });
        }

        [Fact]
        public void Every_rule_is_used()
        {
            Assert.All(RulesByDef(), def =>
            {
                var used = def.Rules.SelectMany(SymbolsIn).Concat(GameRoots).ToHashSet();
                Assert.All(def.Rules, rule =>
                    Assert.True(used.Contains(rule.Keyword) || Regex.IsMatch(ModTextTests.Source, $@"""\[?{rule.Keyword}\]?"""), $"{def.Name} never uses {rule.Keyword}."));
            });
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        public void A_sculpture_of_any_quality_has_a_choice_of_descriptions(int quality)
        {
            var likenesses = RulesByDef().Single(d => d.Name == "FQ_SculptureArt").Rules.Where(r => r.Keyword == "likeness");

            Assert.True(likenesses.Count(r => Allows(r, quality)) >= 8, "Too few to keep several sculptures of one visitor from sounding alike.");
        }

        private static List<(string Name, List<Rule> Rules)> RulesByDef()
        {
            var defs = ModTextTests.Defs()
                .Select(d => (d.Element("defName").Value, d.Descendants("rulesStrings").SelectMany(r => r.Elements("li")).Select(Parse).ToList()))
                .Where(d => d.Item2.Count > 0)
                .ToList();
            Assert.NotEmpty(defs);
            return defs;
        }

        private static Rule Parse(XElement li)
        {
            Match match = Regex.Match(li.Value, @"^(\w+)(?:\(([^)]*)\))?->(.*)$", RegexOptions.Singleline);
            Assert.True(match.Success, $"Not a text rule: {li.Value}");
            return new Rule(match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value);
        }

        private static IEnumerable<string> SymbolsIn(Rule rule) => Regex.Matches(rule.Text, @"\[(\w+)\]").Select(m => m.Groups[1].Value);

        /// <summary>Whether it's something the code sets by name, or a detail of it, such as visitor_nameDef.</summary>
        private static bool IsSetByCode(string symbol)
        {
            string subject = symbol.Split('_')[0];
            return GamePeople.Contains(subject) || new[] { symbol, subject }.Any(name => ModTextTests.Source.Contains($"\"{name}\"", StringComparison.Ordinal));
        }

        private static bool Allows(Rule rule, int quality)
        {
            return Regex.Matches(rule.Constraints, @"quality(<=|>=)(\d)").All(m =>
            {
                int limit = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
                return m.Groups[1].Value == "<=" ? quality <= limit : quality >= limit;
            });
        }
    }
}
