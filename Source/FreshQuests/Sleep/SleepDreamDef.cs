using System.Collections.Generic;
using System.Linq;
using Verse;

namespace FreshQuests.Sleep
{
    /// <summary>
    /// A dream that everyone in the study has, told a part at a time each morning. It's only a story, and never
    /// changes what the study pays or finds. In the remarks, {PAWN_...} is the researcher.
    /// </summary>
    public class SleepDreamDef : Def
    {
        /// <summary>What happens in the dream, one part for each night.</summary>
        [MustTranslate]
        public List<string> nights = new();

        /// <summary>How the researcher leaves, once they've heard all of it.</summary>
        [MustTranslate]
        public string finished;

        /// <summary>What the researcher says if they're sent home before the end. They seem to know what was coming, but the player never hears it.</summary>
        [MustTranslate]
        public string unfinished;

        /// <summary>Picks one that this colony has dreamed the least.</summary>
        /// <param name="dreamed">Every dream there's been in this game so far.</param>
        public static SleepDreamDef Pick(IEnumerable<SleepDreamDef> dreamed)
        {
            var seen = dreamed.ToList();
            return DefDatabase<SleepDreamDef>.AllDefs.GroupBy(d => seen.Count(s => s == d)).MinBy(g => g.Key).RandomElement();
        }

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (string error in base.ConfigErrors())
            {
                yield return error;
            }
            if (nights.Count != SleepRules.Nights)
            {
                yield return $"needs {SleepRules.Nights} nights, but has {nights.Count}";
            }
        }
    }
}
