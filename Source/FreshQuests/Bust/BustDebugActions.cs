using System.Linq;
using LudeonTK;
using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FreshQuests.Bust
{
    /// <summary>Development mode tools for testing the bust. Players don't see these, so they aren't translated.</summary>
    public static class BustDebugActions
    {
        private const string Category = "Fresh Quests";

        [DebugAction(Category, "bust: offer the quest", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void Offer()
        {
            Slate slate = QuestSpacing.SlateForTesting();
            if (!FreshQuestsDefOf.FQ_Bust.CanRun(slate, Find.CurrentMap))
            {
                Reject("The bust can't be offered now. It needs a colonist who can do artistic work, the research for an art bench, a faction that isn't hostile, a suitable favorite material, and no other bust quest.");
                return;
            }
            QuestUtility.SendLetterQuestAvailable(QuestUtility.GenerateQuestAndMakeAvailable(FreshQuestsDefOf.FQ_Bust, slate));
        }

        [DebugAction(Category, "bust: make one of each quality", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void MakeBusts()
        {
            QuestPart_Bust part = QuestPart_Bust.Ongoing().FirstOrDefault();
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

        [DebugAction(Category, "bust: run out of time", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void RunOutOfTime()
        {
            var delays = QuestPart_Bust.Ongoing().SelectMany(p => p.quest.PartsListForReading).OfType<QuestPart_Delay>()
                .Where(d => d.State == QuestPartState.Enabled).ToList();
            if (delays.Count == 0)
            {
                Reject("There's no visitor here with time left.");
            }
            delays.ForEach(d => d.DebugForceEnd());
        }

        private static void Make(ThingDef material, QualityCategory quality, Pawn visitor)
        {
            Thing bust = ThingMaker.MakeThing(FreshQuestsDefOf.FQ_BustSculpture, material);
            bust.TryGetComp<CompQuality>().SetQuality(quality, ArtGenerationContext.Colony);
            GenPlace.TryPlaceThing(bust.MakeMinified(), visitor.Position, visitor.Map, ThingPlaceMode.Near);
        }

        private static void Reject(string text) => Messages.Message(text, MessageTypeDefOf.RejectInput, historical: false);
    }
}
