using RimWorld;
using Verse;

namespace FreshQuests
{
    /// <summary>One of the stories that a quest can tell. <see cref="StoryHistory"/> picks which.</summary>
    public abstract class StoryDef : Def
    {
        /// <summary>
        /// How advanced the player's people and the visitor's both have to be for it to make sense. Leave it out if the
        /// story suits anyone, which is better if it's possible.
        /// </summary>
        public TechLevel minTechLevel = TechLevel.Undefined;
    }
}
