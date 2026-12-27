using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Sculpture
{
    /// <summary>Works out which materials a visitor to this map could have as their favorite.</summary>
    public static class FavoriteMaterial
    {
        /// <summary>Everything a sculpture can be made of, including materials from other mods, that suits this colony.</summary>
        public static IEnumerable<ThingDef> OptionsFor(Map map)
        {
            float wealth = map.wealthWatcher.WealthTotal;
            return GenStuff.AllowedStuffsFor(FreshQuestsDefOf.FQ_SculptureItem).Where(m => SculptureRules.IsSuitable(Describe(m, map), wealth));
        }

        private static SculptureRules.Material Describe(ThingDef material, Map map)
        {
            // Small units, such as silver's, need more of them to make the same thing.
            int needed = (int)Math.Ceiling(FreshQuestsDefOf.FQ_SculptureItem.CostStuffCount / material.VolumePerUnit);
            return new SculptureRules.Material(needed, material.BaseMarketValue, map.resourceCounter.GetCount(material), CanGet(material, needed, map), material.smallVolume);
        }

        /// <summary>Whether this many can be mined, harvested, or made. It includes ore that hasn't been found yet.</summary>
        private static bool CanGet(ThingDef material, int needed, Map map)
        {
            return Minable(material, map) + Harvestable(material, map) + Cuttable(material, map) >= needed || CanMake(material, map);
        }

        private static float Minable(ThingDef thing, Map map)
        {
            return DefDatabase<ThingDef>.AllDefsListForReading
                .Where(rock => rock.building?.mineableThing == thing)
                .Sum(rock => CountOf(rock, map) * rock.building.EffectiveMineableYield * rock.building.mineableDropChance);
        }

        private static float Harvestable(ThingDef thing, Map map)
        {
            return DefDatabase<ThingDef>.AllDefsListForReading
                .Where(plant => plant.plant?.harvestedThingDef == thing)
                .Sum(plant => CountOf(plant, map) * plant.plant.harvestYield);
        }

        /// <summary>Stone blocks, which the game treats differently from what other workbenches make.</summary>
        private static float Cuttable(ThingDef blocks, Map map)
        {
            if (!RecipesAt(map).Any(r => r.specialProducts?.Contains(SpecialProductType.StoneBlocks) == true))
            {
                return 0f;
            }
            return DefDatabase<ThingDef>.AllDefsListForReading
                .Where(chunk => chunk.IsWithinCategory(ThingCategoryDefOf.StoneChunks) && chunk.butcherProducts?.Any(p => p.thingDef == blocks) == true)
                .Sum(chunk => (CountOf(chunk, map) + Minable(chunk, map)) * chunk.butcherProducts.First(p => p.thingDef == blocks).count);
        }

        private static bool CanMake(ThingDef thing, Map map)
        {
            return RecipesAt(map).Any(r => r.products.Any(p => p.thingDef == thing) && !r.PotentiallyMissingIngredients(null, map).Any());
        }

        private static IEnumerable<RecipeDef> RecipesAt(Map map)
        {
            return map.listerBuildings.allBuildingsColonist.OfType<Building_WorkTable>()
                .GroupBy(table => table.def)
                .SelectMany(tables => tables.Key.AllRecipes.Where(r => r.AvailableNow && r.AvailableOnNow(tables.First())));
        }

        private static int CountOf(ThingDef def, Map map) => map.listerThings.ThingsOfDef(def).Sum(t => t.stackCount);
    }
}
