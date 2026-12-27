using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>Something either side has to bet: every stack of one kind of goods, or a single item, person, or animal.</summary>
    public sealed class Supply
    {
        /// <summary>How many full stacks of goods can be bet at once, so that stakes lean toward precious things.</summary>
        private const int MaxStacks = 2;

        // Not the index of any of the game's categories.
        private const int People = -1;
        private const int Uncategorized = -2;

        private readonly List<Thing> things;

        /// <summary>One of the things, out of any crate it's packed in.</summary>
        private readonly Thing sample;

        public ThingDef Def => sample.def;

        /// <summary>What sets it apart from every other supply. The ID is only for a single item, person, or animal, and is 0 for goods.</summary>
        public (ThingDef Def, ThingDef Stuff, int ThingId) Key { get; }

        public int Total { get; }

        public float UnitValue { get; }

        public StakeLadder.Entry Entry => new(Category, Def.index, UnitValue, Math.Min(Total, Def.stackLimit * MaxStacks));

        /// <summary>
        /// What it counts as similar to, by the game's own categories, such as animals, weapons, or textiles.
        /// "Manufactured" and "items" hold all sorts of things, so those are split into the categories inside them.
        /// </summary>
        private int Category
        {
            get
            {
                if (sample is Pawn pawn)
                {
                    return pawn.RaceProps.Humanlike ? People : ThingCategoryDefOf.Animals.index;
                }
                ThingCategoryDef category = Def.FirstThingCategory;
                while (category?.parent != null && category.parent != ThingCategoryDefOf.Root
                    && category.parent != ThingCategoryDefOf.Manufactured && category.parent != ThingCategoryDefOf.Items)
                {
                    category = category.parent;
                }
                return category?.index ?? Uncategorized;
            }
        }

        private Supply(List<Thing> things)
        {
            this.things = things;
            Key = KeyOf(things[0]);
            sample = things[0].GetInnerIfMinified();
            Total = things.Sum(t => t.stackCount);
            // Worn stacks are worth less than fresh ones, so use the average.
            UnitValue = things.Sum(t => t.GetInnerIfMinified().MarketValue * t.stackCount) / Total;
        }

        public static List<Supply> Group(IEnumerable<Thing> things)
        {
            // In a fixed order, because the map can list its things differently after a reload.
            return things
                .OrderBy(t => t.GetInnerIfMinified().def.index).ThenBy(t => t.thingIDNumber)
                .GroupBy(KeyOf)
                .Select(g => new Supply(g.ToList()))
                .ToList();
        }

        private static (ThingDef Def, ThingDef Stuff, int ThingId) KeyOf(Thing thing) => (thing.def, thing.Stuff, thing.def.stackLimit > 1 ? 0 : thing.thingIDNumber);

        public GamblerWindow.Row RowFor(int count) => new(things[0], LabelFor(count));

        public string LabelFor(int count)
        {
            if (sample is Pawn pawn)
            {
                return LabelFor(pawn);
            }
            return Def.stackLimit > 1 ? GenLabel.ThingLabel(Def, sample.Stuff, count) : sample.LabelNoCount;
        }

        private static string LabelFor(Pawn pawn)
        {
            int age = (int)pawn.ageTracker.AgeBiologicalYearsFloat;
            if (!pawn.RaceProps.Humanlike)
            {
                string animal = pawn.LabelNoCount;
                if (pawn.Name is { Numerical: false })
                {
                    animal += ", " + pawn.def.label;
                }
                return "FQ_GamblerAnimal".Translate(animal, pawn.GetGenderLabel(), age);
            }
            string status = pawn.IsPrisonerOfColony ? "FQ_GamblerPrisoner"
                : pawn.IsSlaveOfColony ? "FQ_GamblerSlave"
                : pawn.guest?.joinStatus == JoinStatus.JoinAsSlave ? "FQ_GamblerJoinsAsSlave"
                : "FQ_GamblerJoinsAsColonist";
            return "FQ_GamblerPerson".Translate(pawn.LabelNoCount, pawn.GetGenderLabel(), age, status.Translate());
        }

        /// <summary>Hands over this many, a stack at a time.</summary>
        /// <param name="count">How many to hand over.</param>
        /// <param name="give">Gives away this many from a stack.</param>
        public void HandOver(int count, Action<Thing, int> give)
        {
            while (count > 0 && things.Count > 0)
            {
                Thing thing = things[0];
                int taken = Math.Min(count, thing.stackCount);
                if (taken == thing.stackCount)
                {
                    things.RemoveAt(0);
                }
                give(thing, taken);
                count -= taken;
            }
        }
    }
}
