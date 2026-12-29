using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using System.Xml.Linq;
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
        /// <summary>The parts of my defs that name the game's defs, by themselves or in a list.</summary>
        private static readonly HashSet<string> NamesADef = new HashSet<string>
        {
            "categories", "disallowedThingDefs", "effectWorking", "initiatorXpGainSkill", "minifiedDef", "recipeUsers", "requiredCapacities", "soundWorking",
            "stuffCategories", "stuffCategoriesToAllow", "thingCategories", "unfinishedThingDef", "useJob", "workSkill", "workSpeedStat", "workType",
        };

        [RimWorldFact]
        public void The_game_still_sends_the_signals_that_end_a_quest()
        {
            var signals = Regex.Matches(ModTextTests.Source, "\"(?:gambler|visitor|researcher|faction|map)\\.([A-Z]\\w+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();
            var gameText = TextInTheGamesCode();

            Assert.NotEmpty(signals);
            Assert.All(signals, signal => Assert.Contains(signal, gameText));
        }

        [RimWorldFact]
        public void The_game_still_has_the_defs_mine_refer_to()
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
        public void The_game_still_has_the_text_rules_mine_use()
        {
            var gameRules = GameDefFiles().Where(f => Path.GetFileName(f).StartsWith("RulePacks_Art_", StringComparison.Ordinal)).Select(File.ReadAllText).ToList();

            Assert.All(TextRuleTests.FromTheGame, symbol => Assert.Contains(gameRules, text => text.Contains($"<li>{symbol}->", StringComparison.Ordinal)));
        }

        [RimWorldFact]
        public void The_game_still_has_the_places_I_add_behavior_to()
        {
            var places = ModTextTests.Defs().SelectMany(d => d.Elements("insertTag")).Select(e => e.Value).ToList();
            var gameTrees = GameDefFiles().Where(f => f.Contains("ThinkTreeDefs", StringComparison.Ordinal)).Select(File.ReadAllText).ToList();

            Assert.NotEmpty(places);
            Assert.All(places, place => Assert.Contains(gameTrees, text => text.Contains($"<insertTag>{place}</insertTag>", StringComparison.Ordinal)));
        }

        /// <summary>A trait without a dream of its own still works, but a dream for a trait that's gone would never be seen.</summary>
        [RimWorldFact]
        public void Every_trait_in_the_base_game_has_a_dream_and_every_dream_has_a_trait()
        {
            var traits = Directory.EnumerateFiles(Path.Combine(GameInstall.Dir, "Data", "Core", "Defs", "TraitDefs"), "*.xml")
                .SelectMany(f => XDocument.Load(f).Root.Elements("TraitDef"))
                .Where(d => d.Element("defName") != null)
                .SelectMany(d => d.Element("degreeDatas").Elements("li").Select(li => $"{d.Element("defName").Value} {li.Element("degree")?.Value ?? "0"}"));
            var dreams = ModTextTests.Defs().Single(d => d.Element("defName")?.Value == "FQ_SleepDreams").Descendants("li")
                .Select(li => Regex.Match(li.Value, @"^dream\(trait==(\w+)(?:,degree==(-?\d+))?,"))
                .Where(m => m.Success)
                .Select(m => $"{m.Groups[1].Value} {(m.Groups[2].Success ? m.Groups[2].Value : "0")}");

            Assert.Equal(traits.Order(), dreams.Order());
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

        [RimWorldFact]
        public void The_game_still_has_the_defs_the_code_names()
        {
            var coreDefs = DefNames(Directory.EnumerateFiles(Path.Combine(GameInstall.Dir, "Data", "Core", "Defs"), "*.xml", SearchOption.AllDirectories));
            var named = Regex.Matches(ModTextTests.Source, @"(?:\.GetNamed|TraitDef\.Named)\(([^;]+);").SelectMany(m => Regex.Matches(m.Groups[1].Value, @"""(\w+)""")).Select(m => m.Groups[1].Value).ToList();

            Assert.NotEmpty(named);
            Assert.All(named, name => Assert.Contains(name, coreDefs));
        }

        [RimWorldFact]
        public void The_game_still_has_the_text_the_code_uses()
        {
            var keyed = Directory.EnumerateFiles(Path.Combine(GameInstall.Dir, "Data", "Core", "Languages", "English", "Keyed"), "*.xml").SelectMany(f => XDocument.Load(f).Root.Elements()).Select(e => e.Name.LocalName).ToHashSet();
            var used = Regex.Matches(ModTextTests.Source, @"""(?!FQ_)(\w+)""\.Translate\(").Select(m => m.Groups[1].Value).ToList();

            Assert.NotEmpty(used);
            Assert.All(used, key => Assert.Contains(key, keyed));
        }

        /// <summary>Without these, a feud's fighters would never stop to wait, a raid's letter would be incomplete, and visitors would have no heirloom.</summary>
        [RimWorldFact]
        public void The_game_still_uses_the_names_the_code_relies_on()
        {
            var gameText = TextInTheGamesCode();
            Assert.All(new[] { "TravelArrived", "BASETEXT" }, name =>
            {
                Assert.Contains(name, ModTextTests.Source);
                Assert.Contains(name, gameText);
            });

            const string HeirloomTag = "RewardStandardQualitySuper";
            Assert.Contains($"\"{HeirloomTag}\"", ModTextTests.Source);
            Assert.Contains(GameDefFiles(), f => File.ReadAllText(f).Contains($"<li>{HeirloomTag}</li>", StringComparison.Ordinal));
        }

        [RimWorldFact]
        public void The_game_still_has_the_pictures_the_mod_borrows()
        {
            var inDefs = Directory.EnumerateFiles(Path.Combine(ModContentTests.Root, "Defs"), "*.xml", SearchOption.AllDirectories)
                .Append(Path.Combine(ModContentTests.Root, "About", "About.xml"))
                .SelectMany(f => XDocument.Load(f).Descendants())
                .Where(e => e.Name.LocalName is "texPath" or "symbol" or "modIconPath")
                .Select(e => e.Value);
            var inCode = Regex.Matches(ModTextTests.Source, @"MaterialPool\.MatFrom\(""([^""]+)""").Select(m => m.Groups[1].Value).ToList();
            Assert.NotEmpty(inCode);

            // Only the base game's, because the mod doesn't need an expansion.
            using var zip = ZipFile.OpenRead(Path.Combine(GameInstall.Dir, "Assets.zip"));
            var pictures = zip.Entries.Select(e => e.FullName).ToList();
            var gameText = TextInTheGamesCode();

            // Some are a folder of pictures, and the game picks one. Identical pictures are only stored under one of their
            // names, so a picture also counts if the game's own code uses it.
            Assert.All(inDefs.Concat(inCode), path => Assert.True(
                gameText.Contains(path) || pictures.Exists(name => Regex.IsMatch(name, $"^Resources/Textures/{Regex.Escape(path)}[./]")), path));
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
