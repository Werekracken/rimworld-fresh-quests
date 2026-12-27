using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests
{
    /// <summary>
    /// Remembers which stories the player has been told, because the game forgets the details of a quest 30 days after
    /// it ends. RimWorld adds one of these to every game by itself.
    /// </summary>
    public class StoryHistory : GameComponent
    {
        /// <summary>By name, because they're different kinds of defs. Each name starts with its quest's, so they never clash.</summary>
        private List<string> told = new();

#pragma warning disable IDE0060 // The game only makes one with a constructor like this.
        public StoryHistory(Game game)
        {
        }
#pragma warning restore IDE0060

        private static StoryHistory Instance => Current.Game.GetComponent<StoryHistory>();

        public static void Add(StoryDef story) => Instance.told.Add(story.defName);

        /// <summary>Picks a story of this kind that suits everyone's technology, and that the player has been told the least.</summary>
        /// <param name="visitors">Where the person telling it is from.</param>
        public static T Pick<T>(Faction visitors) where T : StoryDef
        {
            List<string> told = Instance.told;
            return DefDatabase<T>.AllDefs
                .Where(s => TechFit.Suits(s.minTechLevel, visitors))
                .GroupBy(s => told.Count(name => name == s.defName))
                .MinBy(g => g.Key)
                .RandomElement();
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref told, "told", LookMode.Value);
            told ??= new List<string>();
        }
    }
}
