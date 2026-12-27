using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>Who the gambler is, and what they want to bet on.</summary>
    public class QuestPart_Gambler : QuestPart
    {
        public Pawn gambler;

        /// <summary>Why they play. They tell it a part at a time.</summary>
        public GamblerTaleDef tale;

        /// <summary>
        /// For testing: whether the player wins each round, whichever side they call. It's empty in a normal game,
        /// where the coin is flipped once they call it.
        /// </summary>
        public List<bool> testWins = new();

        /// <summary>The wagers that are left while the player thinks about the first of them. Empty if they haven't talked yet.</summary>
        public List<SavedStake> waiting = new();

        /// <summary>How many wagers have been played or skipped.</summary>
        public int round;

        /// <summary>How many the player has won.</summary>
        public int wins;

        /// <summary>Whether the player has used their one skip.</summary>
        public bool skipped;

        /// <summary>Decides which stakes are picked. It's saved, so reloading doesn't offer different ones for the same goods.</summary>
        public int stakeSeed;

        public override IEnumerable<GlobalTargetInfo> QuestLookTargets
        {
            get
            {
                if (gambler != null)
                {
                    yield return gambler;
                }
            }
        }

        /// <summary>The ongoing quest where this person is the gambler, if there is one.</summary>
        public static QuestPart_Gambler For(Pawn pawn) => Ongoing().FirstOrDefault(p => p.gambler == pawn);

        public static IEnumerable<QuestPart_Gambler> Ongoing()
        {
            List<Quest> quests = Find.QuestManager.QuestsListForReading;
            for (int i = 0; i < quests.Count; i++)
            {
                if (quests[i].root == FreshQuestsDefOf.FQ_Gambler && quests[i].State == QuestState.Ongoing)
                {
                    foreach (QuestPart part in quests[i].PartsListForReading)
                    {
                        if (part is QuestPart_Gambler found)
                        {
                            yield return found;
                        }
                    }
                }
            }
        }

        public bool CanPlayNow => quest.State == QuestState.Ongoing
            && gambler is { Dead: false, Spawned: true, Downed: false }
            && gambler.CanCasuallyInteractNow()
            && !gambler.HostileTo(Faction.OfPlayer);

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref gambler, "gambler");
            Scribe_Collections.Look(ref testWins, "testWins", LookMode.Value);
            testWins ??= new List<bool>();
            Scribe_Collections.Look(ref waiting, "waiting", LookMode.Deep);
            waiting ??= new List<SavedStake>();
            Scribe_Values.Look(ref round, "round");
            Scribe_Values.Look(ref wins, "wonRounds");
            Scribe_Values.Look(ref skipped, "skipped");
            Scribe_Values.Look(ref stakeSeed, "stakeSeed");
            Scribe_Defs.Look(ref tale, "tale");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                // It might have come from another mod that has been removed.
                tale ??= StoryHistory.Pick<GamblerTaleDef>(gambler?.Faction);
            }
        }

        public override void ReplacePawnReferences(Pawn replace, Pawn with)
        {
            if (gambler == replace)
            {
                gambler = with;
            }
        }
    }
}
