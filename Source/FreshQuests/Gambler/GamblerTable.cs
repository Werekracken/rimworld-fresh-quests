using System.Collections.Generic;
using RimWorld;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>The bet itself: a conversation that shows each stake and lets the player call the coin, or stop.</summary>
    public sealed class GamblerTable
    {
        private readonly QuestPart_Gambler part;
        private readonly Pawn colonist;
        private readonly List<Stake> stakes;
        private int round;
        private int wins;
        private bool skipped;
        private bool lost;

        private GamblerTable(QuestPart_Gambler part, Pawn colonist)
        {
            this.part = part;
            this.colonist = colonist;
            Rand.PushState(part.stakeSeed);
            try
            {
                stakes = Stake.ChooseFor(part.gambler, colonist);
            }
            finally
            {
                Rand.PopState();
            }
        }

        private Pawn Gambler => part.gambler;

        private bool IsLastRound => round == stakes.Count - 1;

        /// <summary>
        /// Opens the window. It pauses RimWorld and can't be left half finished: closing it ends the quest.
        /// </summary>
        public static void Open(QuestPart_Gambler part, Pawn colonist)
        {
            var table = new GamblerTable(part, colonist);
            var window = new GamblerWindow(table.FirstNode())
            {
                closeAction = table.Finish,
            };
            Find.WindowStack.Add(window);
        }

        private DiaNode FirstNode()
        {
            return stakes.Count == 0
                ? EndNode("FQ_GamblerNothingToBet".Translate(Gambler.Named("PAWN")))
                : OfferNode((stakes.Count == 1 ? "FQ_GamblerIntroOneRound" : "FQ_GamblerIntro").Translate(Gambler.Named("PAWN")));
        }

        private GamblerWindow.OfferNode OfferNode(TaggedString opening)
        {
            var node = new GamblerWindow.OfferNode(opening, stakes[round]);
            node.options.Add(new DiaOption("FQ_GamblerCallHeads".Translate()) { linkLateBind = () => Flip(heads: true) });
            node.options.Add(new DiaOption("FQ_GamblerCallTails".Translate()) { linkLateBind = () => Flip(heads: false) });
            if (!skipped && !IsLastRound)
            {
                node.options.Add(new DiaOption("FQ_GamblerSkip".Translate()) { linkLateBind = Skip });
            }
            node.options.Add(new DiaOption((wins > 0 ? "FQ_GamblerStop" : "FQ_GamblerRefuse").Translate()) { linkLateBind = Leave });
            return node;
        }

        /// <summary>Moves on to the next wager without playing this one. Only once, so that it's a choice worth thinking about.</summary>
        private GamblerWindow.OfferNode Skip()
        {
            skipped = true;
            round++;
            return OfferNode((IsLastRound ? "FQ_GamblerSkippedToLast" : "FQ_GamblerSkipped").Translate(Gambler.Named("PAWN")));
        }

        private DiaNode Leave() => EndNode((wins > 0 ? "FQ_GamblerStopped" : "FQ_GamblerRefused").Translate(Gambler.Named("PAWN")));

        private DiaNode Flip(bool heads)
        {
            Stake stake = stakes[round];
            bool won = part.wins[round];
            string side = (heads == won ? "FQ_GamblerHeads" : "FQ_GamblerTails").Translate();
            round++;
            if (!won)
            {
                lost = true;
                string label = stake.Label;
                stake.Forfeit(Gambler, colonist);
                return EndNode("FQ_GamblerLost".Translate(side, label, Gambler.Named("PAWN")));
            }

            TaggedString result = "FQ_GamblerWon".Translate(side, stake.PrizeLabel, Gambler.Named("PAWN"));
            stake.PayOut(Gambler, colonist);
            wins++;
            if (round == stakes.Count)
            {
                return EndNode(result + "\n\n" + "FQ_GamblerCleanedOut".Translate(Gambler.Named("PAWN")));
            }
            string next = !IsLastRound ? "FQ_GamblerAgain" : wins == 1 ? "FQ_GamblerAgainLast" : "FQ_GamblerAgainLastTwoWins";
            return OfferNode(result + "\n\n" + next.Translate(Gambler.Named("PAWN")));
        }

        private static DiaNode EndNode(TaggedString text)
        {
            var node = new DiaNode(text);
            node.options.Add(new DiaOption("Close".Translate()) { resolveTree = true });
            return node;
        }

        private void Finish()
        {
            if (part.quest.State == QuestState.Ongoing)
            {
                QuestEndOutcome outcome = lost ? QuestEndOutcome.Fail : wins > 0 ? QuestEndOutcome.Success : QuestEndOutcome.Unknown;
                part.quest.End(outcome, sendLetter: false, playSound: false);
            }
        }
    }
}
