using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests
{
    /// <summary>
    /// Whether something suits the technology of the game being played. Most quests and stories suit any level, and
    /// don't need this. It's here for the ones that don't. <see cref="TechRules"/> has the rules.
    /// </summary>
    public static class TechFit
    {
        /// <summary>
        /// How advanced the player's people are, going by their most advanced research. The game's own level for them
        /// only says how they started, and never goes up.
        /// </summary>
        public static TechLevel ColonyLevel => (TechLevel)TechRules.ColonyLevel(
            (int)Faction.OfPlayer.def.techLevel,
            DefDatabase<ResearchProjectDef>.AllDefs.Where(p => p.IsFinished).Select(p => (int)p.techLevel));

        /// <summary>Whether both the player's people and a visitor's are at least this advanced.</summary>
        /// <param name="minimum">Undefined if it suits everyone.</param>
        /// <param name="visitors">Where the visitor is from, or null to only check the player's people.</param>
        public static bool Suits(TechLevel minimum, Faction visitors)
        {
            return TechRules.Suits((int)minimum, (int)ColonyLevel, (int?)visitors?.def.techLevel);
        }
    }
}
