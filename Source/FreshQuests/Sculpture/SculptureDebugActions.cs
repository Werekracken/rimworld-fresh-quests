using System.Linq;
using LudeonTK;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FreshQuests.Sculpture
{
    /// <summary>Development mode tools for testing the sculpture. Players don't see these, so they aren't translated.</summary>
    public static class SculptureDebugActions
    {
        private const string Category = "Fresh Quests";

        [DebugAction(Category, "sculpture: offer the quest", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void Offer()
        {
            Slate slate = QuestSpacing.SlateForTesting();
            if (!FreshQuestsDefOf.FQ_Sculpture.CanRun(slate, Find.CurrentMap))
            {
                Reject("The sculpture can't be offered now. It needs a colonist who can do artistic work, the research for an art bench, a faction that isn't hostile, a suitable favorite material, and no other sculpture quest.");
                return;
            }
            QuestUtility.SendLetterQuestAvailable(QuestUtility.GenerateQuestAndMakeAvailable(FreshQuestsDefOf.FQ_Sculpture, slate));
        }

        [DebugAction(Category, "sculpture: make one of each quality", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void MakeSculptures()
        {
            QuestPart_Sculpture part = QuestPart_Sculpture.Ongoing().FirstOrDefault();
            if (part?.visitor is not { Spawned: true } visitor)
            {
                Reject("There's no visitor here now.");
                return;
            }
            foreach (QualityCategory quality in QualityUtility.AllQualityCategories)
            {
                Make(part.favorite, quality, visitor);
            }
            Make(ThingDefOf.WoodLog, QualityCategory.Excellent, visitor);
        }

        [DebugAction(Category, "sculpture: change the story...", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ChangeStory()
        {
            if (QuestPart_Sculpture.Ongoing().FirstOrDefault() is not { } part)
            {
                Reject("There's no visitor here now.");
                return;
            }
            Find.WindowStack.Add(new Dialog_DebugOptionListLister(DefDatabase<SculptureStoryDef>.AllDefs
                .Select(d => new DebugMenuOption(d.label, DebugMenuOptionMode.Action, () => part.ChangeStory(d)))));
        }

        [DebugAction(Category, "sculpture: run out of time", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void RunOutOfTime()
        {
            var delays = QuestPart_Sculpture.Ongoing().SelectMany(p => p.quest.PartsListForReading).OfType<QuestPart_Delay>()
                .Where(d => d.State == QuestPartState.Enabled).ToList();
            if (delays.Count == 0)
            {
                Reject("There's no visitor here with time left.");
            }
            delays.ForEach(d => d.DebugForceEnd());
        }

        private static void Make(ThingDef material, QualityCategory quality, Pawn visitor)
        {
            Thing sculpture = ThingMaker.MakeThing(FreshQuestsDefOf.FQ_SculptureItem, material);
            sculpture.TryGetComp<CompQuality>().SetQuality(quality, ArtGenerationContext.Colony);
            GenPlace.TryPlaceThing(sculpture.MakeMinified(), visitor.Position, visitor.Map, ThingPlaceMode.Near);
        }

        private static void Reject(string text) => Messages.Message(text, MessageTypeDefOf.RejectInput, historical: false);
    }
}
