using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>One side of a bet: amounts of one or more supplies.</summary>
    public sealed class Lot
    {
        private readonly List<(Supply Supply, int Count)> parts;

        public Lot(IEnumerable<(Supply Supply, int Count)> parts)
        {
            this.parts = parts.Where(p => p.Count > 0).ToList();
        }

        public string Label => parts.Select(p => p.Supply.LabelFor(p.Count)).ToCommaList(useAnd: true);

        public float Value => parts.Sum(p => p.Supply.UnitValue * p.Count);

        public IEnumerable<GamblerWindow.Row> Rows => parts.Select(p => p.Supply.RowFor(p.Count));

        public List<SavedPart> Save() => parts.ConvertAll(p => new SavedPart { def = p.Supply.Key.Def, stuff = p.Supply.Key.Stuff, thingId = p.Supply.Key.ThingId, count = p.Count });

        public void HandOver(Action<Thing, int> give) => parts.ForEach(p => p.Supply.HandOver(p.Count, give));
    }
}
