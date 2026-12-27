using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>
    /// Integration tests: they check the names of things in RimWorld that the mod finds by text, which
    /// the C# compiler can't check. Run these after every game update.
    ///
    /// They read the installed game's files without running it. Where RimWorld isn't installed (such as
    /// GitHub CI), they're skipped. Set RIMWORLD_DIR if it isn't in the default Steam folder.
    /// </summary>
    [Trait("Category", "Integration")]
    public class GameIntegrationTests
    {
        /// <summary>The parts of our defs that name the game's defs, by themselves or in a list.</summary>
        private static readonly HashSet<string> NamesADef = new HashSet<string>
        {
            "categories", "disallowedThingDefs", "effectWorking", "initiatorXpGainSkill", "minifiedDef", "recipeUsers", "soundWorking",
            "stuffCategories", "stuffCategoriesToAllow", "thingCategories", "unfinishedThingDef", "workSkill", "workSpeedStat", "workType",
        };

        [RimWorldFact]
        public void The_game_still_sends_the_signals_that_end_a_quest()
        {
            var signals = Regex.Matches(ModTextTests.Source, "\"(?:gambler|visitor|faction|map)\\.([A-Z]\\w+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();
            var gameText = TextInTheGamesCode();

            Assert.NotEmpty(signals);
            Assert.All(signals, signal => Assert.Contains(signal, gameText));
        }

        [RimWorldFact]
        public void The_game_still_has_the_defs_ours_refer_to()
        {
            var everyDef = DefNames(GameDefFiles());
            string coreFolder = Path.Combine(GameInstall.Dir, "Data", "Core");
            var coreDefs = DefNames(GameDefFiles().Where(f => f.StartsWith(coreFolder, StringComparison.Ordinal)));
            var named = ModTextTests.Defs().SelectMany(d => d.Descendants())
                .Where(e => !e.HasElements && NamesADef.Contains((e.Name.LocalName == "li" ? e.Parent : e).Name.LocalName) && IsInstalled(e.Attribute("MayRequire")?.Value))
                .Select(e => (Name: e.Value, NeedsExpansion: e.Attribute("MayRequire") != null))
                .Concat(ModTextTests.Defs().Where(d => d.Attribute("ParentName") != null).Select(d => (Name: d.Attribute("ParentName").Value, NeedsExpansion: false)))
                .Distinct().ToList();

            Assert.NotEmpty(named);
            Assert.All(named, def => Assert.Contains(def.Name, def.NeedsExpansion ? everyDef : coreDefs));
        }

        /// <summary>Searching the text is much faster than loading it all as XML.</summary>
        private static HashSet<string> DefNames(IEnumerable<string> files)
        {
            return files.SelectMany(f => Regex.Matches(File.ReadAllText(f), "<defName>(\\w+)</defName>| Name=\"(\\w+)\""))
                .Select(m => m.Groups[1].Value + m.Groups[2].Value).ToHashSet();
        }

        [RimWorldFact]
        public void The_game_still_has_the_text_rules_ours_use()
        {
            var gameRules = GameDefFiles().Where(f => Path.GetFileName(f).StartsWith("RulePacks_Art_", StringComparison.Ordinal)).Select(File.ReadAllText).ToList();

            Assert.All(TextRuleTests.FromTheGame, symbol => Assert.Contains(gameRules, text => text.Contains($"<li>{symbol}->", StringComparison.Ordinal)));
        }

        private static IEnumerable<string> GameDefFiles()
        {
            return Directory.EnumerateDirectories(Path.Combine(GameInstall.Dir, "Data"))
                .Select(expansion => Path.Combine(expansion, "Defs"))
                .Where(Directory.Exists)
                .SelectMany(defs => Directory.EnumerateFiles(defs, "*.xml", SearchOption.AllDirectories));
        }

        /// <param name="packageId">An expansion, such as Ludeon.RimWorld.Anomaly, or null if it's not needed.</param>
        private static bool IsInstalled(string packageId)
        {
            return packageId == null || Directory.Exists(Path.Combine(GameInstall.Dir, "Data", packageId.Split('.')[^1]));
        }

        private static HashSet<string> TextInTheGamesCode()
        {
            using var file = new PEReader(File.OpenRead(GameInstall.GameAssembly));
            MetadataReader metadata = file.GetMetadataReader();
            var text = new HashSet<string>(StringComparer.Ordinal);
            for (var handle = MetadataTokens.UserStringHandle(1); !handle.IsNil; handle = metadata.GetNextHandle(handle))
            {
                text.Add(metadata.GetUserString(handle));
            }
            return text;
        }
    }
}
