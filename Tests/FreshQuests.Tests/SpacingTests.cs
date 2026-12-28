using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;
using Past = FreshQuests.SpacingRules.Past;

namespace FreshQuests.Tests
{
    public class SpacingTests
    {
        private const int Now = 100 * 60000;

        private static readonly List<XElement> PoolQuests = ModTextTests.Defs()
            .Where(d => d.Name.LocalName == "QuestScriptDef" && Weight(d) > 0f).ToList();

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void The_first_quest_always_has_room(bool fromPool)
        {
            Assert.True(SpacingRules.HasRoom(Array.Empty<Past>(), Now, fromPool));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Only_one_of_ours_happens_at_a_time(bool fromPool)
        {
            Assert.False(SpacingRules.HasRoom(new[] { new Past(IsOurs: true, AppearedTick: 0, EndedTick: null) }, Now, fromPool));
        }

        [Theory]
        [InlineData(1, false)]
        [InlineData(0, true)]
        public void Ours_leave_a_gap_after_the_last_one_ends(int ticksShort, bool hasRoom)
        {
            var last = new Past(IsOurs: true, AppearedTick: 0, EndedTick: Now - SpacingRules.TicksBetweenOurs + ticksShort);

            Assert.Equal(hasRoom, SpacingRules.HasRoom(new[] { last }, Now, fromPool: true));
        }

        [Theory]
        [InlineData(1, false)]
        [InlineData(0, true)]
        public void A_quest_from_outside_the_pool_also_waits_after_any_other_quest(int ticksShort, bool hasRoom)
        {
            var other = new Past(IsOurs: false, AppearedTick: Now - SpacingRules.TicksAfterAny + ticksShort, EndedTick: null);

            Assert.Equal(hasRoom, SpacingRules.HasRoom(new[] { other }, Now, fromPool: false));
            // The storyteller has already decided that it's time for one from the pool.
            Assert.True(SpacingRules.HasRoom(new[] { other }, Now, fromPool: true));
        }

        [Fact]
        public void Our_quests_dont_take_over_the_random_pool()
        {
            Assert.NotEmpty(PoolQuests);
            Assert.InRange(PoolQuests.Sum(Weight), 0f, SpacingRules.MostPoolWeight);
        }

        /// <summary>This also makes sure that the player can turn it off in the mod settings.</summary>
        [Fact]
        public void Every_quest_asks_if_it_can_start()
        {
            var pool = PoolQuests.Select(d => d.Element("defName").Value).ToHashSet();
            Assert.All(ModTextTests.Defs().Where(d => d.Name.LocalName == "QuestScriptDef").Select(d => d.Element("defName").Value), name =>
            {
                string folder = Path.Combine(ModContentTests.Root, "Source", "FreshQuests", Regex.Replace(name, "^FQ_", ""));
                string source = string.Join("\n", Directory.EnumerateFiles(folder, "*.cs").Select(File.ReadAllText));
                Assert.Contains($"QuestSpacing.{(pool.Contains(name) ? "CanStartFromPool" : "CanStartOutsidePool")}(FreshQuestsDefOf.{name}", source);
            });
        }

        private static float Weight(XElement quest) => float.Parse(quest.Element("rootSelectionWeight")?.Value ?? "0", CultureInfo.InvariantCulture);
    }
}
