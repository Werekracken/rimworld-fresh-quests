using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>Checks that the names the C# code, defs, and English text use for each other match.</summary>
    public class ModTextTests
    {
        internal static readonly string Source = string.Join("\n", Files("Source", "*.cs").Select(File.ReadAllText));

        [Fact]
        public void The_code_and_the_English_text_use_the_same_keys()
        {
            var english = Files(Path.Combine("Languages", "English", "Keyed"), "*.xml")
                .SelectMany(f => XDocument.Load(f).Root.Elements())
                .Select(e => e.Name.LocalName)
                .ToList();
            var used = Regex.Matches(Source, "\"(FQ_\\w+)\"").Select(m => m.Groups[1].Value).Distinct();

            Assert.Equal(english.Distinct().Order(), english.Order());
            Assert.Equal(english.Order(), used.Order());
        }

        /// <summary>The game's own quests talk about the colony, not about the mouse.</summary>
        [Fact]
        public void The_text_never_mentions_the_controls()
        {
            var text = Defs().Concat(Files("Languages", "*.xml").Select(f => XDocument.Load(f).Root))
                .SelectMany(e => e.Descendants()).Where(e => !e.HasElements).Select(e => e.Value);

            Assert.DoesNotContain(text, t => Regex.IsMatch(t, @"\bclick|\bselect a colonist\b", RegexOptions.IgnoreCase));
        }

        [Fact]
        public void Every_def_named_in_the_code_exists()
        {
            var defs = Defs().Select(d => $"{d.Name.LocalName} {d.Element("defName")?.Value}").ToHashSet();
            string defOf = File.ReadAllText(Path.Combine(ModContentTests.Root, "Source", "FreshQuests", "FreshQuestsDefOf.cs"));
            var named = Regex.Matches(defOf, @"public static (\w+) (FQ_\w+);").Select(m => $"{m.Groups[1].Value} {m.Groups[2].Value}").ToList();

            Assert.NotEmpty(named);
            Assert.All(named, name => Assert.Contains(name, defs));
        }

        [Fact]
        public void Every_def_named_in_the_defs_exists()
        {
            var defNames = Defs().Select(d => d.Element("defName")?.Value).ToHashSet();
            var named = Defs().SelectMany(d => d.Descendants())
                .SelectMany(e => new[] { e.Name.LocalName, e.HasElements ? null : e.Value })
                .Where(name => name != null && Regex.IsMatch(name, @"^FQ_\w+$"));

            Assert.All(named, name => Assert.Contains(name, defNames));
        }

        [Fact]
        public void Every_class_named_in_the_defs_exists()
        {
            var classes = Defs()
                .SelectMany(d => d.DescendantsAndSelf())
                .SelectMany(e => new[] { e.Attribute("Class")?.Value, e.Name.LocalName.EndsWith("Class", StringComparison.Ordinal) ? e.Value : null })
                .Where(name => name != null && name.StartsWith("FreshQuests.", StringComparison.Ordinal))
                .ToList();

            Assert.NotEmpty(classes);
            Assert.All(classes, name =>
            {
                int dot = name.LastIndexOf('.');
                Assert.Contains($"namespace {name[..dot]}", Source);
                Assert.Matches($@"class {name[(dot + 1)..]}\b", Source);
            });
        }

        /// <summary>The mod settings list every quest by its label, with its description as a tooltip.</summary>
        [Fact]
        public void Every_quest_has_a_label_and_description_for_the_settings()
        {
            var quests = Defs().Where(d => d.Name.LocalName == "QuestScriptDef").ToList();

            Assert.NotEmpty(quests);
            Assert.All(quests, q => Assert.False(string.IsNullOrWhiteSpace(q.Element("label")?.Value)));
            Assert.All(quests, q => Assert.False(string.IsNullOrWhiteSpace(q.Element("description")?.Value)));
            Assert.Distinct(quests.Select(q => q.Element("label").Value));
        }

        [Fact]
        public void The_Workshop_page_describes_every_quest_like_the_settings_do()
        {
            string page = File.ReadAllText(Path.Combine(ModContentTests.Root, "Workshop", "Description.bbcode"));

            Assert.All(Defs().Where(d => d.Name.LocalName == "QuestScriptDef"),
                q => Assert.Contains($"[*][b]{q.Element("label")?.Value}.[/b] {q.Element("description")?.Value}", page));
        }

        [Fact]
        public void The_Workshop_page_counts_the_stories_and_quests_correctly()
        {
            string page = File.ReadAllText(Path.Combine(ModContentTests.Root, "Workshop", "Description.bbcode"));

            int quests = Defs().Count(d => d.Name.LocalName == "QuestScriptDef");
            Assert.Contains($"There are {StoryTechTests.Stories.Count} new stories across the {quests} new quest types", page);
        }

        /// <summary>Otherwise, the player would see the name in braces.</summary>
        [Fact]
        public void The_code_fills_in_everyone_and_everything_the_English_text_names()
        {
            var names = Files("Languages", "*.xml").SelectMany(f => Regex.Matches(File.ReadAllText(f), @"\{([A-Z]+)[_}]")).Select(m => m.Groups[1].Value).Distinct().ToList();

            Assert.NotEmpty(names);
            Assert.All(names, name => Assert.Contains($"\"{name}\"", Source));
        }

        /// <summary>Each quest has a folder in the source named after it, and "Shared" is for the rest. See the README.</summary>
        [Fact]
        public void Everything_a_quest_adds_is_named_after_its_folder()
        {
            var quests = Regex.Matches(Source, @"namespace FreshQuests\.(\w+)").Select(m => m.Groups[1].Value).Distinct().ToList();
            var names = Defs().Select(d => d.Element("defName")?.Value).Where(name => name != null)
                .Concat(Regex.Matches(Source, "\"(FQ_\\w+)\"").Select(m => m.Groups[1].Value));
            var debugActions = Regex.Matches(Source, @"\[DebugAction\(\w+, ""([^""]+)""").Select(m => m.Groups[1].Value).ToList();

            Assert.All(names, name => Assert.Contains(quests.Append("Shared"), q => name.StartsWith($"FQ_{q}", StringComparison.Ordinal)));
            Assert.NotEmpty(debugActions);
            Assert.All(debugActions, name => Assert.Contains(quests.Append("Shared"), q => name.StartsWith($"{q.ToLowerInvariant()}: ", StringComparison.Ordinal)));
        }

        /// <summary>Anything that isn't saved is lost when the player loads a game.</summary>
        [Fact]
        public void Everything_a_quest_keeps_track_of_is_saved()
        {
            var savedKinds = new Regex(@"class \w+ : (?:QuestPart|QuestPartActivable|ModSettings|MapComponent|GameComponent|LordJob|IExposable)\b|void (?:Post)?ExposeData\(\)");
            var files = Files("Source", "*.cs").Select(File.ReadAllText).Where(code => savedKinds.IsMatch(code)).ToList();

            Assert.NotEmpty(files);
            Assert.All(files, code =>
            {
                string saving = Regex.Match(code, @"void (?:Post)?ExposeData\(\).*?\n {8}\}", RegexOptions.Singleline).Value;
                var kept = Regex.Matches(code, @"^ {8}(?:public|private|internal) (?!const |static |readonly )[\w<>, ]+? (\w+)(?: = [^;\n]+;|;| \{ get; (?:private |internal )?set; \})", RegexOptions.Multiline)
                    .Select(m => m.Groups[1].Value);
                Assert.All(kept, name => Assert.Matches($@"\b{name}\b", saving));
            });
        }

        internal static IEnumerable<XElement> Defs() => Files("Defs", "*.xml").SelectMany(f => XDocument.Load(f).Root.Elements());

        private static IEnumerable<string> Files(string folder, string pattern)
        {
            string separator = Path.DirectorySeparatorChar.ToString();
            return Directory.EnumerateFiles(Path.Combine(ModContentTests.Root, folder), pattern, SearchOption.AllDirectories)
                .Where(f => !f.Contains($"{separator}obj{separator}", StringComparison.Ordinal));
        }
    }
}
