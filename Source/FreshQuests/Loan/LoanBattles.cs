using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace FreshQuests.Loan
{
    /// <summary>The fights that a loan can end in. They carry on after the quest is over.</summary>
    public static class LoanBattles
    {
        /// <summary>How long it takes raiders to follow the trail to the colony.</summary>
        private static readonly IntRange RaidDelay = new(4 * GenDate.TicksPerHour, 10 * GenDate.TicksPerHour);

        /// <summary>How long to keep trying if the raid can't start.</summary>
        private const int RaidRetryTicks = GenDate.TicksPerDay;

        /// <summary>
        /// Plans an ordinary raid by a hostile faction. Returns false if there isn't one, or if the player has turned
        /// off major threats or quest threats.
        /// </summary>
        public static bool TryPlanRaid(Map map, Pawn borrower)
        {
            Faction raiders = Find.FactionManager.GetFactions(allowNonHumanlike: false)
                .Where(f => f.HostileTo(Faction.OfPlayer) && !f.deactivated && CanFight(f.def)).RandomElementWithFallback();
            if (raiders == null || Find.Storyteller.difficulty is not { allowBigThreats: true, allowViolentQuests: true })
            {
                return false;
            }
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, map);
            parms.faction = raiders;
            parms.forced = true;
            parms.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
            parms.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
            // The game puts its usual text in place of the last part.
            parms.customLetterText = "FQ_LoanRaidLetter".Translate(borrower.Named("PAWN")).RawText + "\n\n{BASETEXT}";
            Find.Storyteller.incidentQueue.Add(IncidentDefOf.RaidEnemy, Find.TickManager.TicksGame + RaidDelay.RandomInRange, parms, RaidRetryTicks);
            return true;
        }

        /// <summary>
        /// Sends two made-up groups to fight near the colony. Neither is hostile to the player unless the player harms
        /// them. Returns false if the player has turned off violent quests, or if there's no way in.
        /// </summary>
        /// <param name="map">Where they fight.</param>
        /// <param name="borrower">Both groups are like the borrower's own people, so they suit the world.</param>
        /// <param name="nameFormat">What to call each group. {0} is its leader's last name.</param>
        /// <param name="first">One side.</param>
        /// <param name="second">The other side.</param>
        /// <param name="fighters">Everyone who came.</param>
        public static bool TryStartFeud(Map map, Pawn borrower, string nameFormat, out Faction first, out Faction second, out List<Pawn> fighters)
        {
            first = second = null;
            fighters = new List<Pawn>();
            FactionDef kind = KindOfGroup(borrower.Faction?.def);
            if (!Find.Storyteller.difficulty.allowViolentQuests || kind == null
                || !TryFindEntries(map, CellFinder.EdgeRoadChance_Friendly, out IntVec3 entry, out IntVec3 farEntry))
            {
                return false;
            }
            first = MakeGroup(kind, nameFormat);
            second = MakeGroup(kind, nameFormat, first);
            float points = LoanRules.FeudPoints(StorytellerUtility.DefaultThreatPointsNow(map));
            List<Pawn> firstSide = Generate(first, map, points);
            List<Pawn> secondSide = Generate(second, map, points);
            if (!RCellFinder.TryFindRandomSpotJustOutsideColony(entry, map, out IntVec3 meetingSpot))
            {
                meetingSpot = entry;
            }
            Send(firstSide, first, second, map, entry, meetingSpot);
            Send(secondSide, second, first, map, farEntry, meetingSpot);
            fighters.AddRange(firstSide);
            fighters.AddRange(secondSide);
            return true;
        }

        /// <summary>
        /// Starts two raids at once, by made-up groups who are hostile to the player and to each other. Returns false if
        /// the player has turned off major threats or quest threats, or if there's no way in.
        /// </summary>
        /// <param name="map">Where they attack.</param>
        /// <param name="borrower">Both groups are like the borrower's own people, so they suit the world.</param>
        /// <param name="nameFormat">What to call each group. {0} is its leader's last name.</param>
        /// <param name="first">One side.</param>
        /// <param name="second">The other side.</param>
        /// <param name="fighters">Everyone who came.</param>
        public static bool TryStartRivalRaids(Map map, Pawn borrower, string nameFormat, out Faction first, out Faction second, out List<Pawn> fighters)
        {
            first = second = null;
            fighters = new List<Pawn>();
            FactionDef kind = KindOfGroup(borrower.Faction?.def);
            if (Find.Storyteller.difficulty is not { allowBigThreats: true, allowViolentQuests: true } || kind == null
                || !TryFindEntries(map, CellFinder.EdgeRoadChance_Hostile, out IntVec3 entry, out IntVec3 farEntry))
            {
                return false;
            }
            first = MakeGroup(kind, nameFormat, Faction.OfPlayer);
            second = MakeGroup(kind, nameFormat, Faction.OfPlayer, first);
            // Both are worked out before anyone arrives, so that they're equal.
            float points = LoanRules.RivalRaidPoints(StorytellerUtility.DefaultThreatPointsNow(map));
            StartRaid(first, map, entry, points);
            StartRaid(second, map, farEntry, points);
            fighters.AddRange(map.mapPawns.SpawnedPawnsInFaction(first));
            fighters.AddRange(map.mapPawns.SpawnedPawnsInFaction(second));
            return fighters.Count > 0;
        }

        /// <summary>Starts one of the game's own raids, without its letter.</summary>
        private static void StartRaid(Faction faction, Map map, IntVec3 entry, float points)
        {
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, map);
            parms.faction = faction;
            parms.forced = true;
            parms.points = points;
            parms.spawnCenter = entry;
            parms.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
            parms.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
            parms.sendLetter = false;
            IncidentDefOf.RaidEnemy.Worker.TryExecute(parms);
        }

        /// <summary>Finds a way in for each group, on different sides of the map if possible, or else they'd start fighting at once.</summary>
        private static bool TryFindEntries(Map map, float roadChance, out IntVec3 entry, out IntVec3 farEntry)
        {
            farEntry = IntVec3.Invalid;
            if (!RCellFinder.TryFindRandomPawnEntryCell(out IntVec3 near, map, roadChance))
            {
                entry = IntVec3.Invalid;
                return false;
            }
            entry = near;
            if (!RCellFinder.TryFindRandomPawnEntryCell(out farEntry, map, roadChance, extraValidator: c => !c.InHorDistOf(near, map.Size.x / 2f)))
            {
                farEntry = near;
            }
            return true;
        }

        /// <summary>The borrower's kind of faction if possible, or else the one closest to it in technology.</summary>
        private static FactionDef KindOfGroup(FactionDef borrowers)
        {
            TechLevel techLevel = borrowers?.techLevel ?? TechLevel.Industrial;
            return DefDatabase<FactionDef>.AllDefs
                .Where(d => d.humanlikeFaction && !d.isPlayer && !d.hidden && d.fixedName == null && !d.HasRoyalTitles
                    && !d.PermanentlyHostileTo(Faction.OfPlayer.def) && CanFight(d))
                .OrderBy(d => d == borrowers ? 0 : 1)
                .ThenBy(d => Math.Abs((int)d.techLevel - (int)techLevel))
                .FirstOrDefault();
        }

        /// <summary>
        /// Makes a faction that only exists for the fight, the same way as the game's refugee quest. The player doesn't
        /// see it in the list of factions, and the game removes it when its people are gone.
        /// </summary>
        private static Faction MakeGroup(FactionDef kind, string nameFormat, params Faction[] enemies)
        {
            var relations = Find.FactionManager.AllFactionsListForReading
                .Where(f => enemies.Contains(f) || !f.def.PermanentlyHostileTo(kind))
                .Select(f => new FactionRelation(f, enemies.Contains(f) ? FactionRelationKind.Hostile : FactionRelationKind.Neutral))
                .ToList();
            Faction group = FactionGenerator.NewGeneratedFactionWithRelations(kind, relations, hidden: true);
            group.temporary = true;
            group.factionHostileOnHarmByPlayer = true;
            if (group.leader?.Name is { } name)
            {
                group.Name = nameFormat.Formatted(name is NameTriple { Last.Length: > 0 } full ? full.Last : name.ToStringShort);
            }
            Find.FactionManager.Add(group);
            return group;
        }

        private static bool CanFight(FactionDef def) => def.pawnGroupMakers?.Any(m => m.kindDef == PawnGroupKindDefOf.Combat) == true;

        private static List<Pawn> Generate(Faction faction, Map map, float points)
        {
            return PawnGroupMakerUtility.GeneratePawns(new PawnGroupMakerParms
            {
                groupKind = PawnGroupKindDefOf.Combat,
                tile = map.Tile,
                faction = faction,
                points = Math.Max(points, faction.def.MinPointsToGeneratePawnGroup(PawnGroupKindDefOf.Combat) * 1.05f),
                generateFightersOnly = true,
            }).ToList();
        }

        private static void Send(List<Pawn> pawns, Faction faction, Faction rival, Map map, IntVec3 entry, IntVec3 meetingSpot)
        {
            PawnsArrivalModeDefOf.EdgeWalkIn.Worker.Arrive(pawns, new IncidentParms { target = map, faction = faction, spawnCenter = entry });
            LordMaker.MakeNewLord(faction, new LordJob_Feud(rival, meetingSpot), map, pawns);
        }
    }
}
