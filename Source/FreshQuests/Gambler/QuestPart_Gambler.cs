using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>Who the gambler is, and how the coin will fall.</summary>
    public class QuestPart_Gambler : QuestPart
    {
        public Pawn gambler;

        /// <summary>
        /// Whether the player wins each round, whichever side they call. It's decided when the quest starts
        /// and saved, so reloading and calling the other side doesn't change the result.
        /// </summary>
        public List<bool> wins = new();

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
            Scribe_Collections.Look(ref wins, "wins", LookMode.Value);
            Scribe_Values.Look(ref stakeSeed, "stakeSeed");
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
