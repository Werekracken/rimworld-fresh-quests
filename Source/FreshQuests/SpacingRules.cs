using System.Collections.Generic;
using System.Linq;

namespace FreshQuests
{
    /// <summary>
    /// How far apart quests should be, so that players aren't overwhelmed. Free of RimWorld code, so that the unit tests
    /// can run it. DESIGN.md explains why.
    /// </summary>
    public static class SpacingRules
    {
        private const int TicksPerDay = 60000;

        /// <summary>How long after one of this mod's quests ends before the next can start.</summary>
        public const int TicksBetweenOurs = 10 * TicksPerDay;

        /// <summary>
        /// How long after any new quest before one that isn't from RimWorld's random pool. It's the usual gap between
        /// quests that are.
        /// </summary>
        public const int TicksAfterAny = 3 * TicksPerDay;

        /// <summary>The most that all of this mod's quests in the random pool can weigh together. A unit test checks it.</summary>
        public const float MostPoolWeight = 4f;

        /// <summary>A quest that the player has been told about.</summary>
        /// <param name="IsOurs">Whether it's from this mod.</param>
        /// <param name="AppearedTick">When it was offered.</param>
        /// <param name="EndedTick">When it ended, or null if it hasn't.</param>
        public readonly record struct Past(bool IsOurs, int AppearedTick, int? EndedTick);

        /// <summary>Whether there's room for another of this mod's quests.</summary>
        /// <param name="quests">Every quest so far, from any mod.</param>
        /// <param name="now">The current tick.</param>
        /// <param name="fromPool">Whether it's from the random pool. The storyteller already spaces those from each other.</param>
        public static bool HasRoom(IEnumerable<Past> quests, int now, bool fromPool)
        {
            return quests.All(q => (!q.IsOurs || now - q.EndedTick >= TicksBetweenOurs) && (fromPool || now - q.AppearedTick >= TicksAfterAny));
        }
    }
}
