using System.Collections.Generic;
using Verse;

namespace FreshQuests.Sculpture
{
    /// <summary>
    /// Why a visitor wants a sculpture of themselves. It only changes the story, never what they pay. {PAWN_...} is
    /// the visitor. The player might not hear the confessions, so nothing else can depend on them.
    /// </summary>
    public class SculptureStoryDef : StoryDef
    {
        /// <summary>For the quest's description, right after their name and where they're from.</summary>
        [MustTranslate]
        public string reason;

        /// <summary>For the letter when they arrive. A whole sentence.</summary>
        [MustTranslate]
        public string arrival;

        /// <summary>What they tell the artists who study them, one part at a time.</summary>
        [MustTranslate]
        public List<string> confessions = new();

        /// <summary>Something they talked about while posing, for the sculpture's description.</summary>
        [MustTranslate]
        public string topic;

        /// <summary>How they take awful work, which they refuse.</summary>
        [MustTranslate]
        public string refused;

        /// <summary>How they take poor work.</summary>
        [MustTranslate]
        public string disappointed;

        /// <summary>How they take good work.</summary>
        [MustTranslate]
        public string pleased;

        /// <summary>How they take work that earns the heirloom.</summary>
        [MustTranslate]
        public string delighted;

        /// <summary>For the letter when they run out of time without a sculpture. A whole sentence.</summary>
        [MustTranslate]
        public string emptyHanded;

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (string error in base.ConfigErrors())
            {
                yield return error;
            }
            if (confessions.Count != SculptureRules.Confessions)
            {
                yield return $"needs {SculptureRules.Confessions} confessions, but has {confessions.Count}";
            }
        }
    }
}
