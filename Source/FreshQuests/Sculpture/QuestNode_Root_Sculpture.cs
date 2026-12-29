using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FreshQuests.Sculpture
{
    /// <summary>Builds the sculpture quest: the offer, the visit, and the ways it can end without a sculpture.</summary>
    public class QuestNode_Root_Sculpture : QuestNode
    {
        private const int StayTicks = 5 * GenDate.TicksPerDay;

        /// <summary>What the game's own quests take off for losing or mistreating a guest.</summary>
        private const int MistreatedGoodwill = -5;

        protected override bool TestRunInt(Slate slate)
        {
            return !Find.QuestManager.QuestsListForReading.Any(q => q.root == FreshQuestsDefOf.FQ_Sculpture && !q.Historical)
                && QuestSpacing.CanStartFromPool(FreshQuestsDefOf.FQ_Sculpture, slate) && SuitableMaps().Any();
        }

        /// <summary>The colonies with someone assigned to art, a way to get a bench, a faction to visit from, and a material to ask for.</summary>
        private static IEnumerable<Map> SuitableMaps()
        {
            return Find.Maps.Where(map => map.IsPlayerHome && !map.Tile.LayerDef.isSpace
                && map.mapPawns.FreeColonistsSpawned.Any(p => !p.IsQuestLodger() && IsAssignedToArt(p))
                && CanHaveBench(map)
                && VisitingFactions.For(map).Any()
                && FavoriteMaterial.OptionsFor(map).Any());
        }

        /// <summary>Whether art is turned on for them in the Work tab, at any priority. Babies have no work settings to ask about.</summary>
        private static bool IsAssignedToArt(Pawn colonist) => colonist.workSettings is { EverWork: true } settings && settings.WorkIsActive(FreshQuestsDefOf.Art);

        /// <summary>The art bench needs no research in the game itself, but mods can change that.</summary>
        private static bool CanHaveBench(Map map)
        {
            return FreshQuestsDefOf.FQ_SculptureMake.AllRecipeUsers.Any(bench => bench.IsResearchFinished || map.listerBuildings.ColonistsHaveBuilding(bench));
        }

        protected override void RunInt()
        {
            Quest quest = QuestGen.quest;
            Slate slate = QuestGen.slate;
            Map map = SuitableMaps().RandomElement();
            Faction faction = VisitingFactions.For(map).RandomElement();
            Pawn visitor = quest.GeneratePawn(faction.def.basicMemberKind ?? faction.RandomPawnKind(), faction, mustBeCapableOfViolence: false, ensureNonNumericName: true, forceGenerateNewPawn: true);
            ThingDef favorite = FavoriteMaterial.OptionsFor(map).RandomElement();
            Thing heirloom = GiveHeirloom(visitor);

            SculptureStoryDef story = StoryHistory.Pick<SculptureStoryDef>(faction);
            StoryHistory.Add(story);

            slate.Set("map", map);
            slate.Set("faction", faction);
            slate.Set("visitor", visitor);
            slate.Set("favorite", favorite);
            slate.Set("heirloomLabel", heirloom?.LabelNoCount ?? "");
            slate.Set("hasHeirloom", heirloom != null);
            slate.Set("stayTicks", StayTicks);
            slate.Set("billLabel", FreshQuestsDefOf.FQ_SculptureMake.label);
            slate.Set("reason", Tell(story.reason));
            slate.Set("arrivalRemark", Tell(story.arrival));
            slate.Set("emptyHandedRemark", Tell(story.emptyHanded));

            var visitors = new List<Pawn> { visitor };
            quest.ExtraFaction(faction, visitors, ExtraFactionType.HomeFaction);
            quest.PawnsArrive(visitors, mapParent: map.Parent, joinPlayer: true, customLetterLabel: "[arrivedLetterLabel]", customLetterText: "[arrivedLetterText]");
            quest.SetAllApparelLocked(visitors);
            // They came to pose, and shouldn't be able to make their own sculpture.
            quest.AddPart(new QuestPart_WorkDisabled
            {
                inSignalEnable = slate.Get<string>("inSignal"),
                pawns = visitors.ToList(),
                disabledWorkTags = WorkTags.AllWork,
            });
            quest.AddPart(new QuestPart_Sculpture
            {
                visitor = visitor,
                story = story,
                faction = faction,
                favorite = favorite,
                heirloom = heirloom,
            });

            // They can still be given a sculpture on their way out, so the quest only ends once they're gone.
            quest.Delay(StayTicks, () =>
            {
                quest.Letter(LetterDefOf.NeutralEvent, relatedFaction: faction, lookTargets: visitors, label: "[leavingLetterLabel]", text: "[leavingLetterText]");
                quest.Leave(visitors, sendStandardLetter: false, leaveOnCleanup: false, wakeUp: true);
            }, inspectStringTargets: visitors, inspectString: "FQ_SculptureLeavesIn".Translate(), expiryInfoPart: "FQ_SculptureLeavesIn".Translate(), expiryInfoPartTip: "FQ_SculptureLeavesOn".Translate());

            // Arresting them already has the game's own consequences.
            foreach (string signal in new[] { "visitor.LeftMap", "visitor.Arrested", "map.MapRemoved" })
            {
                quest.End(QuestEndOutcome.Fail, inSignal: signal, sendStandardLetter: true);
            }
            // The game takes nothing off for these, because the visitor counts as one of the player's people.
            foreach (string signal in new[] { "visitor.Killed", "visitor.Destroyed", "visitor.Banished", "visitor.Kidnapped", "visitor.LeftBehind", "visitor.SurgeryViolation" })
            {
                quest.End(QuestEndOutcome.Fail, MistreatedGoodwill, faction, inSignal: signal, sendStandardLetter: true);
            }
            quest.End(QuestEndOutcome.Fail, inSignal: "faction.BecameHostileToPlayer", signalListenMode: QuestPart.SignalListenMode.OngoingOrNotYetAccepted, sendStandardLetter: true);

            string Tell(string text) => text.Formatted(visitor.Named("PAWN")).Resolve();
        }

        /// <summary>
        /// Puts a fine weapon or piece of apparel in the visitor's pack, out of the ones the game gives as high-quality
        /// rewards. It's something their people could have, if possible.
        /// </summary>
        private static Thing GiveHeirloom(Pawn visitor)
        {
            var options = DefDatabase<ThingDef>.AllDefsListForReading
                .Where(d => (d.IsWeapon || d.IsApparel) && d.HasComp<CompQuality>()
                    && d.thingSetMakerTags?.Contains("RewardStandardQualitySuper") == true && ThingSetMakerUtility.CanGenerate(d))
                .ToList();
            var familiar = options.Where(d => d.techLevel <= visitor.Faction.def.techLevel).ToList();
            if (!(familiar.Count > 0 ? familiar : options).TryRandomElement(out ThingDef def))
            {
                return null;
            }
            Thing heirloom = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.RandomStuffByCommonalityFor(def, visitor.Faction.def.techLevel) : null);
            ThingSetMakerUtility.AssignQuality(heirloom, QualityGenerator.Super);
            return visitor.inventory.innerContainer.TryAdd(heirloom) ? heirloom : null;
        }
    }
}
