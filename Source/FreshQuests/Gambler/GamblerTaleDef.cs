using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>
    /// Why a gambler plays, told a part at a time between the wagers. It only changes the story, never the odds or the
    /// stakes. {PAWN_...} is the gambler. The first part is for the quest's description, the next three are what they
    /// say, and the rest are the ways it can end.
    /// </summary>
    public class GamblerTaleDef : StoryDef
    {
        /// <summary>What the player hears about them first. A whole sentence.</summary>
        [MustTranslate]
        public string rumor;

        /// <summary>Said before the first wager.</summary>
        [MustTranslate]
        public string opening;

        /// <summary>Said before a wager that's neither the first nor the last. A short game doesn't have one, so the rest has to make sense without it.</summary>
        [MustTranslate]
        public string middle;

        /// <summary>Said before the last wager, unless it's the only one. The player might have skipped the one before, so it can't mention a win.</summary>
        [MustTranslate]
        public string last;

        /// <summary>The player won the last wager.</summary>
        [MustTranslate]
        public string cleanedOut;

        /// <summary>The player lost a wager.</summary>
        [MustTranslate]
        public string won;

        /// <summary>The player stopped with winnings.</summary>
        [MustTranslate]
        public string stopped;

        /// <summary>The player left without winning anything.</summary>
        [MustTranslate]
        public string refused;
    }
}
