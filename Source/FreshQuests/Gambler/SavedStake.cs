using System.Collections.Generic;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>A wager that's waiting while the player thinks about it.</summary>
    public class SavedStake : IExposable
    {
        public List<SavedPart> bet = new();
        public List<SavedPart> prize = new();

        public void ExposeData()
        {
            Scribe_Collections.Look(ref bet, "bet", LookMode.Deep);
            Scribe_Collections.Look(ref prize, "prize", LookMode.Deep);
            bet ??= new List<SavedPart>();
            prize ??= new List<SavedPart>();
        }
    }
}
