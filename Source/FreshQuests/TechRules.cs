using System.Collections.Generic;
using System.Linq;

namespace FreshQuests
{
    /// <summary>
    /// How to compare technology levels. Free of RimWorld code, so that the unit tests can run it. The levels are the
    /// game's, as numbers: a higher one is more advanced, and 0 is undefined.
    /// </summary>
    public static class TechRules
    {
        /// <summary>How advanced the player's people are.</summary>
        /// <param name="start">The level they started at, which is the least it can be.</param>
        /// <param name="researched">The level of each project they've finished.</param>
        public static int ColonyLevel(int start, IEnumerable<int> researched) => researched.Append(start).Max();

        /// <summary>Whether both the player's people and a visitor's are at least this advanced.</summary>
        /// <param name="minimum">0 if it suits everyone.</param>
        /// <param name="colony">The level of the player's people.</param>
        /// <param name="visitors">The level of the visitor's people, or null if there's no visitor.</param>
        public static bool Suits(int minimum, int colony, int? visitors) => colony >= minimum && (visitors ?? minimum) >= minimum;
    }
}
