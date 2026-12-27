using RimWorld;
using RimWorld.QuestGen;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>
    /// Builds the gambler quest around someone already on the map: the "gambler" in the slate.
    /// <see cref="CaravanWatcher"/> chooses them from a trader caravan.
    /// </summary>
    public class QuestNode_Root_Gambler : QuestNode
    {
        public const string GamblerVar = "gambler";

        protected override bool TestRunInt(Slate slate)
        {
            return slate.TryGet(GamblerVar, out Pawn gambler) && gambler.Spawned;
        }

        protected override void RunInt()
        {
            Quest quest = QuestGen.quest;
            Slate slate = QuestGen.slate;
            Pawn gambler = slate.Get<Pawn>(GamblerVar);
            slate.Set("map", gambler.Map);
            slate.Set("faction", gambler.Faction);

            GamblerTaleDef tale = StoryHistory.Pick<GamblerTaleDef>(gambler.Faction);
            slate.Set("rumor", tale.rumor.Formatted(gambler.Named("PAWN")).Resolve());

            quest.AddPart(new QuestPart_Gambler { gambler = gambler, tale = tale, stakeSeed = Rand.Int });

            // The bet is off as soon as they can't be talked to anymore.
            foreach (string signal in new[]
            {
                "gambler.LeftMap", "gambler.Killed", "gambler.Destroyed", "gambler.Arrested", "gambler.ChangedHostFaction",
                "faction.BecameHostileToPlayer", "map.MapRemoved",
            })
            {
                quest.End(QuestEndOutcome.Unknown, inSignal: QuestGenUtility.HardcodedSignalWithQuestID(signal));
            }
        }
    }
}
