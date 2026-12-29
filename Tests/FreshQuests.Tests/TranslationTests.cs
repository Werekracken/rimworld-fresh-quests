using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>
    /// Checks every translation in Languages against the English text. A translation can be incomplete, because RimWorld
    /// shows English for anything it leaves out. These catch what would be broken in the game instead. Without any
    /// translations, they always pass.
    /// </summary>
    public class TranslationTests
    {
        private static readonly string Languages = Path.Combine(ModContentTests.Root, "Languages");

        [Fact]
        public void Translations_only_translate_text_that_exists()
        {
            Assert.Empty(Texts().Where(t => t.English == null).Select(t => t.Name));
        }

        /// <summary>Otherwise, the player would see the name in brackets.</summary>
        [Fact]
        public void Translations_only_use_names_the_English_text_has()
        {
            Assert.Empty(Texts().Where(t => t.English != null)
                .SelectMany(t => NamesIn(t.Translated).Except(NamesIn(t.English)).Except(RulesIn(t.Translated)).Select(name => $"{t.Name}: {name}")));
        }

        [Fact]
        public void Translations_keep_every_number()
        {
            Assert.Empty(Texts().Where(t => t.English != null)
                .SelectMany(t => NamesIn(t.English).Where(name => char.IsDigit(name[0])).Except(NamesIn(t.Translated)).Select(name => $"{t.Name}: {name}")));
        }

        /// <summary>RimWorld ignores a folder that it doesn't recognize.</summary>
        [RimWorldFact]
        public void Translation_folders_are_named_like_the_games_languages()
        {
            var known = Directory.EnumerateFileSystemEntries(Path.Combine(GameInstall.Dir, "Data", "Core", "Languages"))
                .Select(entry => Regex.Replace(Path.GetFileName(entry), @"\.tar$", ""))
                .SelectMany(name => new[] { name, name.Split(" (")[0] })
                .ToHashSet();

            Assert.Empty(Translations().Select(Path.GetFileName).Except(known));
        }

        private static IEnumerable<string> Translations() => Directory.EnumerateDirectories(Languages).Where(d => Path.GetFileName(d) != "English");

        /// <summary>Every translated text, and the English for it, or null if there's none.</summary>
        private static IEnumerable<(string Name, string English, string Translated)> Texts()
        {
            var keyed = Entries(Path.Combine(Languages, "English", "Keyed")).ToDictionary(e => e.Name.LocalName, e => e.Value);
            var defs = ModTextTests.Defs().ToDictionary(d => $"{d.Name.LocalName} {d.Element("defName")?.Value}");
            foreach (string language in Translations())
            {
                string name = Path.GetFileName(language);
                foreach (XElement entry in Entries(Path.Combine(language, "Keyed")))
                {
                    yield return ($"{name}: {entry.Name.LocalName}", keyed.GetValueOrDefault(entry.Name.LocalName), entry.Value);
                }
                string defFolder = Path.Combine(language, "DefInjected");
                foreach (string folder in Directory.Exists(defFolder) ? Directory.GetDirectories(defFolder) : [])
                {
                    foreach (XElement entry in Entries(folder))
                    {
                        string[] path = entry.Name.LocalName.Split('.');
                        XElement english = path.Skip(1).Aggregate(defs.GetValueOrDefault($"{Path.GetFileName(folder)} {path[0]}"), Step);
                        yield return ($"{name}: {Path.GetFileName(folder)} {entry.Name.LocalName}", TextOf(english), TextOf(entry));
                    }
                }
            }
        }

        /// <summary>Goes one step into a def: to a part of it, or to an item in a list by its number or the name of its comp.</summary>
        private static XElement Step(XElement parent, string step)
        {
            return int.TryParse(step, out int index)
                ? parent?.Elements("li").ElementAtOrDefault(index)
                : parent?.Element(step) ?? parent?.Elements("li").FirstOrDefault(li => li.Attribute("Class")?.Value.Replace("CompProperties_", "Comp", StringComparison.Ordinal) == step);
        }

        /// <summary>A text, or a whole list of rules with a line for each.</summary>
        private static string TextOf(XElement element) => element is { HasElements: true } ? string.Join("\n", element.Elements().Select(e => e.Value)) : element?.Value;

        private static IEnumerable<XElement> Entries(string folder)
        {
            return Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "*.xml", SearchOption.AllDirectories).SelectMany(f => XDocument.Load(f).Root.Elements()) : [];
        }

        /// <summary>
        /// Who and what the game fills in, such as PAWN for {PAWN_nameDef}. A translation can use another form, such as
        /// {PAWN_gender ? a : b}.
        /// </summary>
        private static HashSet<string> NamesIn(string text) => Regex.Matches(text, @"[{\[]([A-Za-z0-9]+)").Select(m => m.Groups[1].Value).ToHashSet();

        /// <summary>A list of rules can have new ones, which other rules in it can use.</summary>
        private static IEnumerable<string> RulesIn(string text) => Regex.Matches(text, @"^([A-Za-z0-9]+)\w*(?:\([^)]*\))?->", RegexOptions.Multiline).Select(m => m.Groups[1].Value);
    }
}
