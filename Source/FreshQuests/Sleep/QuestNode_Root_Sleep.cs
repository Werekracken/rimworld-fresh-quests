using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FreshQuests.Sleep
{
    /// <summary>Builds the sleep study quest: the offer, the visit, and the ways it can go wrong.</summary>
    public class QuestNode_Root_Sleep : QuestNode
    {
        /// <summary>What the game's own quests take off for losing or mistreating a guest.</summary>
        private const int MistreatedGoodwill = -5;

        protected override bool TestRunInt(Slate slate)
        {
            return !Find.QuestManager.QuestsListForReading.Any(q => q.root == FreshQuestsDefOf.FQ_Sleep && !q.Historical)
                && QuestSpacing.HasRoomInPool(slate) && SuitableMaps().Any();
        }

        /// <summary>The colonies with enough dreamers that something is left to find out about, and a faction to visit from.</summary>
        private static IEnumerable<Map> SuitableMaps()
        {
            var known = QuestPart_Sleep.EveryoneRevealed();
            return Find.Maps.Where(map => map.IsPlayerHome && !map.Tile.LayerDef.isSpace
                && QuestPart_Sleep.SubjectsOn(map).Count(p => !known.Contains(p.thingIDNumber)) >= SleepRules.MinSubjects
                && VisitingFactions.For(map).Any());
        }

        protected override void RunInt()
        {
            Quest quest = QuestGen.quest;
            Slate slate = QuestGen.slate;
            Map map = SuitableMaps().RandomElement();
            Faction faction = VisitingFactions.For(map).RandomElement();
            Pawn researcher = quest.GeneratePawn(faction.def.basicMemberKind ?? faction.RandomPawnKind(), faction, forcedTraits: new[] { TraitDef.Named("NightOwl") }, mustBeCapableOfViolence: false, ensureNonNumericName: true, forceGenerateNewPawn: true);

            slate.Set("map", map);
            slate.Set("faction", faction);
            slate.Set("researcher", researcher);
            slate.Set("nights", SleepRules.Nights);
            slate.Set("silverEach", SleepRules.SilverEach);

            var visitors = new List<Pawn> { researcher };
            quest.ExtraFaction(faction, visitors, ExtraFactionType.HomeFaction);
            quest.PawnsArrive(visitors, mapParent: map.Parent, joinPlayer: true, customLetterLabel: "[arrivedLetterLabel]", customLetterText: "[arrivedLetterText]");
            quest.SetAllApparelLocked(visitors);
            // They have their own work to do.
            quest.AddPart(new QuestPart_WorkDisabled
            {
                inSignalEnable = slate.Get<string>("inSignal"),
                pawns = visitors.ToList(),
                disabledWorkTags = WorkTags.AllWork,
            });
            // After they arrive, because it changes their schedule, which only colonists have.
            quest.AddPart(new QuestPart_Sleep
            {
                inSignalEnable = slate.Get<string>("inSignal"),
                researcher = researcher,
                faction = faction,
                seed = Rand.Int,
            });

            // Arresting them already has the game's own consequences.
            foreach (string signal in new[] { "researcher.LeftMap", "researcher.Arrested", "map.MapRemoved" })
            {
                quest.End(QuestEndOutcome.Fail, inSignal: signal, sendStandardLetter: true);
            }
            // The game takes nothing off for these, because the researcher counts as one of the player's people.
            foreach (string signal in new[] { "researcher.Killed", "researcher.Destroyed", "researcher.Banished", "researcher.Kidnapped", "researcher.LeftBehind", "researcher.SurgeryViolation" })
            {
                quest.End(QuestEndOutcome.Fail, MistreatedGoodwill, faction, inSignal: signal, sendStandardLetter: true);
            }
            quest.End(QuestEndOutcome.Fail, inSignal: "faction.BecameHostileToPlayer", signalListenMode: QuestPart.SignalListenMode.OngoingOrNotYetAccepted, sendStandardLetter: true);
        }
    }
}
