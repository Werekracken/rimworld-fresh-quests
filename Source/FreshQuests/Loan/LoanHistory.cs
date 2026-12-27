using System.Collections.Generic;
using System.Linq;
using Verse;

namespace FreshQuests.Loan
{
    /// <summary>
    /// Remembers which ventures the player has seen, because the game forgets the details of a quest 30 days after it
    /// ends. RimWorld adds one of these to every game by itself.
    /// </summary>
    public class LoanHistory : GameComponent
    {
        private List<LoanVentureDef> seen = new();

#pragma warning disable IDE0060 // The game only makes one with a constructor like this.
        public LoanHistory(Game game)
        {
        }
#pragma warning restore IDE0060

        public void Add(LoanVentureDef venture) => seen.Add(venture);

        public int TimesSeen(LoanVentureDef venture) => seen.Count(v => v == venture);

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref seen, "seen", LookMode.Def);
            seen ??= new List<LoanVentureDef>();
            // Any from another mod that has been removed.
            seen.RemoveAll(v => v == null);
        }
    }
}
