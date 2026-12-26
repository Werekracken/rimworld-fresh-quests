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
        [RimWorldFact]
        public void The_game_still_sends_the_signals_that_end_a_quest()
        {
            var signals = Regex.Matches(ModTextTests.Source, "\"(?:gambler|faction|map)\\.([A-Z]\\w+)\"").Select(m => m.Groups[1].Value).Distinct().ToList();
            var gameText = TextInTheGamesCode();

            Assert.NotEmpty(signals);
            Assert.All(signals, signal => Assert.Contains(signal, gameText));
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
