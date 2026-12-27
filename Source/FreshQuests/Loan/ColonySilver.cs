using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Loan
{
    /// <summary>The silver the colony has in storage, which is what it can lend.</summary>
    public static class ColonySilver
    {
        public static int CountOn(Map map) => StacksOn(map).Sum(t => t.stackCount);

        private static IEnumerable<Thing> StacksOn(Map map)
        {
            return map.listerThings.ThingsOfDef(ThingDefOf.Silver)
                .Where(t => t.IsInAnyStorage() && !t.IsForbidden(Faction.OfPlayer) && !t.Position.Fogged(map));
        }

        /// <summary>Hands over silver, which the person then carries.</summary>
        public static void Give(Map map, int amount, Pawn to)
        {
            foreach (Thing stack in StacksOn(map).ToList())
            {
                if (amount <= 0)
                {
                    return;
                }
                Thing taken = stack.SplitOff(Math.Min(amount, stack.stackCount));
                amount -= taken.stackCount;
                if (!to.inventory.innerContainer.TryAdd(taken))
                {
                    taken.Destroy();
                }
            }
        }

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
