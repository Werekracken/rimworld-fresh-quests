using System.Collections.Generic;
using Verse;

namespace FreshQuests.Sleep
{
    /// <summary>
    /// Remembers who has had a hidden trait revealed, because the game forgets the details of a quest 30 days after it
    /// ends, and nobody should have a second one to find. RimWorld adds one of these to every game by itself.
    /// </summary>
    public class SleepHistory : GameComponent
    {
        /// <summary>The thing IDs of everyone a study has ever revealed a trait of.</summary>
        private HashSet<int> revealed = new();

#pragma warning disable IDE0060 // The game only makes one with a constructor like this.
        public SleepHistory(Game game)
        {
        }
#pragma warning restore IDE0060

        private static SleepHistory Instance => Current.Game.GetComponent<SleepHistory>();

        public static void AddRevealed(Pawn pawn) => Instance.revealed.Add(pawn.thingIDNumber);

        public static bool WasRevealed(Pawn pawn) => Instance.revealed.Contains(pawn.thingIDNumber);

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref revealed, "revealed", LookMode.Value);
            revealed ??= new HashSet<int>();
        }
    }
}
