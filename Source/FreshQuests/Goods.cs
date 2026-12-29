using System;
using Verse;

namespace FreshQuests
{
    /// <summary>Hands over what a quest pays.</summary>
    public static class Goods
    {
        /// <summary>Puts down this much of something, in full stacks.</summary>
        public static void Place(ThingDef def, int amount, IntVec3 position, Map map)
        {
            while (amount > 0)
            {
                Thing thing = ThingMaker.MakeThing(def);
                thing.stackCount = Math.Min(amount, def.stackLimit);
                amount -= thing.stackCount;
                GenPlace.TryPlaceThing(thing, position, map, ThingPlaceMode.Near);
            }
        }
    }
}
