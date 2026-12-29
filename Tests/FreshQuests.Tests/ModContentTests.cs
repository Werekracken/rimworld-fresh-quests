using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace FreshQuests.Tests
{
    /// <summary>Checks the mod's XML and text without RimWorld.</summary>
    public class ModContentTests
    {
        internal static readonly string Root = FindRoot();

        public static IEnumerable<object[]> XmlFiles()
        {
            return new[] { "About", "Defs", "Languages", "Patches" }
                .Select(dir => Path.Combine(Root, dir))
                .Where(Directory.Exists)
                .SelectMany(dir => Directory.EnumerateFiles(dir, "*.xml", SearchOption.AllDirectories))
                .Select(path => new object[] { Path.GetRelativePath(Root, path) });
        }

        [Theory]
        [MemberData(nameof(XmlFiles))]
        public void Every_xml_file_is_well_formed(string relativePath)
        {
            XDocument.Load(Path.Combine(Root, relativePath));
        }

        [Fact]
        public void About_xml_declares_the_essentials()
        {
            var about = About();

            Assert.Equal("Fresh Quests", about.Element("name")?.Value);
            Assert.Equal("Werekracken.FreshQuests", about.Element("packageId")?.Value);
            Assert.Contains("1.7", about.Element("supportedVersions").Elements("li").Select(e => e.Value));
        }

        [Fact]
        public void The_changelog_covers_the_current_version()
        {
            string version = About().Element("modVersion")?.Value;
            Assert.Contains($"## {version}", File.ReadAllLines(Path.Combine(Root, "CHANGELOG.md")));
        }

        [Fact]
        public void The_mod_list_and_the_Workshop_page_open_with_the_same_words()
        {
            string modList = About().Element("description").Value.Split('\n')[0].Trim();
            string page = File.ReadAllLines(Path.Combine(Root, "Workshop", "Description.bbcode"))[1];

            Assert.StartsWith(modList, page);
        }

        /// <summary>Steam refuses a preview of 1 MB or more.</summary>
        [Fact]
        public void The_preview_is_a_PNG_that_Steam_accepts()
        {
            byte[] preview = File.ReadAllBytes(Path.Combine(Root, "About", "Preview.png"));

            Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, preview[..4]);
            Assert.InRange(preview.Length, 1, 1_000_000);
        }

        private static XElement About() => XDocument.Load(Path.Combine(Root, "About", "About.xml")).Root;

        private static string FindRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "About", "About.xml")))
            {
                dir = dir.Parent;
            }
            return dir?.FullName ?? throw new DirectoryNotFoundException("Can't find the repo folder (no About/About.xml above the tests).");
        }
    }
}
