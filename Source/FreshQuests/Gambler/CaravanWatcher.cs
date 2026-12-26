using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace FreshQuests.Gambler
{
    /// <summary>
    /// Watches a map for newly arrived trader caravans, and sometimes makes one of the guards a gambler.
    /// Also draws the question mark above the gambler. RimWorld adds one of these to every map by itself.
    /// </summary>
    [StaticConstructorOnStartup]
    public class CaravanWatcher : MapComponent
    {
        private const int CheckInterval = 60;
        private const float ChancePerCaravan = 0.5f;
        private const int MinTicksBetweenGamblers = GenDate.TicksPerYear;

        /// <summary>
        /// Turns the yellow of the game's question mark into cyan. It multiplies the picture's colors, which have
        /// little blue, so blue is above 1. The outline stays dark, which keeps the mark as thin as the trader's.
        /// </summary>
        private static readonly Color MarkTint = new(0f, 1.04f, 4.5f);

        private static readonly MaterialPropertyBlock MarkProperties = new();

        /// <summary>The caravans on the map that already had their chance.</summary>
        private List<int> seenLords = new();

        public CaravanWatcher(Map map) : base(map)
        {
        }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % CheckInterval != 0)
            {
                return;
            }
            List<Lord> lords = map.lordManager.lords;
            for (int i = 0; i < lords.Count; i++)
            {
                if (lords[i].LordJob is LordJob_TradeWithColony && !seenLords.Contains(lords[i].loadID))
                {
                    seenLords.RemoveAll(id => !lords.Any(l => l.loadID == id));
                    seenLords.Add(lords[i].loadID);
                    if (map.IsPlayerHome && !HadGamblerRecently() && Rand.Chance(ChancePerCaravan))
                    {
                        TryStartQuest(lords[i], checkCanRun: true);
                    }
                    // A quest can change the list of lords, so leave any other caravan for the next check.
                    return;
                }
            }
        }

        private static bool HadGamblerRecently()
        {
            int now = Find.TickManager.TicksGame;
            return Find.QuestManager.QuestsListForReading.Any(q => q.root == FreshQuestsDefOf.FQ_Gambler && now - q.appearanceTick < MinTicksBetweenGamblers);
        }

        /// <summary>
        /// Makes one of a caravan's guards the gambler. Returns null if none of them can be, or if the colony has
        /// nothing worth betting, such as an early tribe.
        /// </summary>
        /// <param name="caravan">A trader caravan on the map.</param>
        /// <param name="checkCanRun">Whether to skip it if the quest can't run now, or the scenario turned it off.</param>
        public static Quest TryStartQuest(Lord caravan, bool checkCanRun)
        {
            if (!caravan.ownedPawns.Where(CanBeGambler).TryRandomElement(out Pawn gambler) || !Stake.AnyFor(gambler))
            {
                return null;
            }
            var slate = new Slate();
            slate.Set(QuestNode_Root_Gambler.GamblerVar, gambler);
            if (checkCanRun && !FreshQuestsDefOf.FQ_Gambler.CanRun(slate, caravan.Map))
            {
                return null;
            }
            Quest quest = QuestUtility.GenerateQuestAndMakeAvailable(FreshQuestsDefOf.FQ_Gambler, slate);
            Find.LetterStack.ReceiveLetter(LetterMaker.MakeLetter(
                "FQ_GamblerLetterLabel".Translate(), quest.description, LetterDefOf.PositiveEvent, gambler, gambler.Faction, quest));
            return quest;
        }

        /// <summary>A grown guard who can talk: not the trader, a slave for sale, or an animal.</summary>
        private static bool CanBeGambler(Pawn pawn)
        {
            return pawn.Spawned
                && pawn.RaceProps.Humanlike
                && pawn.GetTraderCaravanRole() == TraderCaravanRole.Guard
                && pawn.DevelopmentalStage.Adult()
                && !pawn.IsMutant
                && !pawn.Downed
                && pawn.health.capacities.CapableOf(PawnCapacityDefOf.Talking)
                && pawn.questTags.NullOrEmpty();
        }

        /// <summary>Draws the trader's question mark above the gambler, with the same pulse but in another color.</summary>
        public override void MapComponentUpdate()
        {
            if (map != Find.CurrentMap || WorldRendererUtility.WorldSelected)
            {
                return;
            }
            foreach (QuestPart_Gambler part in QuestPart_Gambler.Ongoing())
            {
                Pawn gambler = part.gambler;
                if (gambler?.MapHeld != map || !part.CanPlayNow || gambler.Position.Fogged(map))
                {
                    continue;
                }
                // The position, size, and pulse match OverlayDrawer's question mark.
                Vector3 position = gambler.DrawPos;
                position.x += gambler.def.size.x - 0.52f;
                position.y = AltitudeLayer.MetaOverlays.AltitudeFor() + 0.22f;
                position.z += gambler.def.size.z - 0.45f;
                double wave = Math.Sin((Time.realtimeSinceStartup + 397f * (gambler.thingIDNumber % 571)) * 4f);
                float alpha = 0.3f + ((float)wave + 1f) * 0.5f * 0.7f;
                // Set here because the game's shared materials limit colors to 1.
                MarkProperties.SetColor(ShaderPropertyIDs.Color, new Color(MarkTint.r, MarkTint.g, MarkTint.b, alpha));
                Material material = MaterialPool.MatFrom("UI/Overlays/QuestionMark", ShaderDatabase.MetaOverlay);
                Graphics.DrawMesh(MeshPool.plane05, Matrix4x4.Translate(position), material, 0, null, 0, MarkProperties);
            }
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref seenLords, "seenLords", LookMode.Value);
            seenLords ??= new List<int>();
        }
    }
}
