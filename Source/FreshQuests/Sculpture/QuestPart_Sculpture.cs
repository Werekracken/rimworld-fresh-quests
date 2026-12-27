using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FreshQuests.Sculpture
{
    /// <summary>
    /// Who the visitor is, and what they want. While they stay, they're a temporary colonist, like the guests in
    /// the game's own quests.
    /// </summary>
    public class QuestPart_Sculpture : QuestPart
    {
        public Pawn visitor;

        /// <summary>Why they want a sculpture.</summary>
        public SculptureStoryDef story;

        /// <summary>Where they come from. Their own faction is the player's while they stay.</summary>
        public Faction faction;

        public ThingDef favorite;

        /// <summary>Carried by the visitor. Null if it's gone.</summary>
        public Thing heirloom;

        /// <summary>When each artist last studied the visitor, by the artist's thing ID.</summary>
        private Dictionary<int, int> lastStudied = new Dictionary<int, int>();

        /// <summary>How many parts of their story they've told, and when they told the last one.</summary>
        private int confessed;
        private int lastConfessedTick = -1;

        public override IEnumerable<GlobalTargetInfo> QuestLookTargets
        {
            get
            {
                if (visitor != null)
                {
                    yield return visitor;
                }
            }
        }

        /// <summary>Lets the player inspect the heirloom in the quest's tab, even before they accept.</summary>
        public override IEnumerable<Dialog_InfoCard.Hyperlink> Hyperlinks
        {
            get
            {
                if (HasHeirloom)
                {
                    yield return new Dialog_InfoCard.Hyperlink(heirloom);
                }
                if (favorite != null)
                {
                    yield return new Dialog_InfoCard.Hyperlink(favorite);
                }
            }
        }

        public bool HasHeirloom => heirloom is { Destroyed: false } && visitor?.inventory?.innerContainer.Contains(heirloom) == true;

        public bool ReadyToStudy(Pawn artist)
        {
            int now = Find.TickManager.TicksGame;
            return SculptureRules.IsReadyToStudy(
                now - quest.acceptanceTick,
                lastStudied.TryGetValue(artist.thingIDNumber, out int tick) ? now - tick : null,
                lastStudied.Count > 0 ? now - lastStudied.Values.Max() : null);
        }

        public void Notify_Studied(Pawn artist)
        {
            int now = Find.TickManager.TicksGame;
            lastStudied[artist.thingIDNumber] = now;
            if (SculptureRules.IsReadyToConfess(confessed, lastConfessedTick >= 0 ? now - lastConfessedTick : null))
            {
                Confess(artist);
            }
        }

        /// <summary>For testing: starts a different story from the beginning.</summary>
        public void ChangeStory(SculptureStoryDef other)
        {
            story = other;
            confessed = 0;
            lastConfessedTick = -1;
        }

        /// <summary>A part of the visitor's story, to put inside a longer text.</summary>
        public NamedArgument StoryPart(string text, string name) => text.Formatted(visitor.Named("PAWN")).Named(name);

        /// <summary>Tells the player the next part of the visitor's story.</summary>
        private void Confess(Pawn artist)
        {
            string part = story.confessions[confessed++];
            lastConfessedTick = Find.TickManager.TicksGame;
            string key = confessed < SculptureRules.Confessions ? "FQ_SculptureConfession" : "FQ_SculptureConfessionLast";
            Find.LetterStack.ReceiveLetter(
                "FQ_SculptureConfessionLabel".Translate(visitor.Named("PAWN")),
                key.Translate(artist.Named("ARTIST"), visitor.Named("PAWN"), StoryPart(part, "STORY")),
                LetterDefOf.NeutralEvent, visitor, faction, quest);
        }

        public bool CanTalkNow => quest.State == QuestState.Ongoing
            && visitor is { Dead: false, Spawned: true, Downed: false }
            && visitor.CanCasuallyInteractNow(canInteractWhileDrafted: true)
            && !visitor.HostileTo(Faction.OfPlayer);

        /// <summary>The ongoing quest where this person is the visitor, if there is one.</summary>
        public static QuestPart_Sculpture For(Pawn pawn) => Ongoing().FirstOrDefault(p => p.visitor == pawn);

        public static IEnumerable<QuestPart_Sculpture> Ongoing() => All().Where(p => p.quest.State == QuestState.Ongoing);

        /// <summary>The current visitor's quest, or the last one if they just left.</summary>
        public static QuestPart_Sculpture Latest() => Ongoing().FirstOrDefault() ?? All().Where(p => p.quest.EverAccepted).MaxBy(p => p.quest.acceptanceTick);

        private static IEnumerable<QuestPart_Sculpture> All()
        {
            return Find.QuestManager.QuestsListForReading
                .Where(q => q.root == FreshQuestsDefOf.FQ_Sculpture)
                .SelectMany(q => q.PartsListForReading)
                .OfType<QuestPart_Sculpture>();
        }

        public override bool QuestPartReserves(Pawn p) => p == visitor;

        /// <summary>Sends the visitor home if they're still staying, and clears away work on more sculptures.</summary>
        public override void Cleanup()
        {
            base.Cleanup();
            if (visitor is { Dead: false } && visitor.Faction == Faction.OfPlayer)
            {
                SendHome();
            }
            foreach (Map map in Find.Maps)
            {
                CancelWork(map);
            }
        }

        public void SendHome() => LeaveQuestPartUtility.MakePawnsLeave(new List<Pawn> { visitor }, sendLetter: false, quest, wakeUp: true);

        /// <summary>Removes the bills, and gives back most of the material from anything half finished, as canceling it does.</summary>
        private static void CancelWork(Map map)
        {
            RecipeDef recipe = FreshQuestsDefOf.FQ_SculptureMake;
            foreach (Building_WorkTable table in map.listerBuildings.allBuildingsColonist.OfType<Building_WorkTable>())
            {
                foreach (Bill bill in table.BillStack.Bills.Where(b => b.recipe == recipe).ToList())
                {
                    table.BillStack.Delete(bill);
                }
            }
            foreach (UnfinishedThing unfinished in map.listerThings.ThingsOfDef(recipe.unfinishedThingDef).OfType<UnfinishedThing>().Where(u => u.Recipe == recipe).ToList())
            {
                unfinished.Destroy(DestroyMode.Cancel);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref visitor, "visitor");
            Scribe_References.Look(ref faction, "faction");
            Scribe_Defs.Look(ref favorite, "favorite");
            Scribe_References.Look(ref heirloom, "heirloom");
            Scribe_Collections.Look(ref lastStudied, "lastStudied", LookMode.Value, LookMode.Value);
            lastStudied ??= new Dictionary<int, int>();
            Scribe_Defs.Look(ref story, "story");
            Scribe_Values.Look(ref confessed, "confessed");
            Scribe_Values.Look(ref lastConfessedTick, "lastConfessedTick", -1);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                // It might have come from another mod that has been removed.
                story ??= StoryHistory.Pick<SculptureStoryDef>(faction);
            }
        }

        public override void Notify_FactionRemoved(Faction faction)
        {
            if (this.faction == faction)
            {
                this.faction = null;
            }
        }

        public override void ReplacePawnReferences(Pawn replace, Pawn with)
        {
            if (visitor == replace)
            {
                visitor = with;
            }
        }
    }
}
