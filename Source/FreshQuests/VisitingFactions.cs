using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests
{
    /// <summary>Which factions can send someone to a colony.</summary>
    public static class VisitingFactions
    {
        /// <summary>Factions that could send someone, and whose opinion of the colony can change.</summary>
        public static IEnumerable<Faction> For(Map map)
        {
            return Find.FactionManager.GetFactions(allowHidden: false, allowDefeated: false, allowNonHumanlike: false, allowTemporary: false)
                .Where(f => !f.IsPlayer && f.HasGoodwill && !f.def.permanentEnemy && !f.HostileTo(Faction.OfPlayer)
                    && f.def.allowedArrivalTemperatureRange.Includes(map.mapTemperature.OutdoorTemp));
        }
    }
}
