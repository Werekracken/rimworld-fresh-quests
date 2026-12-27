using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>An amount of one supply in a wager that's waiting for an answer. See <see cref="Supply.Key"/>.</summary>
    public class SavedPart : IExposable
    {
        public ThingDef def;
        public ThingDef stuff;
        public int thingId;
        public int count;

        public void ExposeData()
        {
            Scribe_Defs.Look(ref def, "def");
            Scribe_Defs.Look(ref stuff, "stuff");
            Scribe_Values.Look(ref thingId, "thingId");
            Scribe_Values.Look(ref count, "count");
        }
    }
}
