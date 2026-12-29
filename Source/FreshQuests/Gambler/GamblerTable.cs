using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>The bet itself: a conversation that shows each stake and lets the player call the coin, or stop.</summary>
    public sealed class GamblerTable
    {
        private readonly QuestPart_Gambler part;
        private readonly Pawn colonist;

        /// <summary>The wagers that are left. The first is the one on offer.</summary>
        private readonly List<Stake> stakes;

        /// <summary>Whether the player left to think about it, and is back.</summary>
        private readonly bool isBack;

        /// <summary>Whether they're back to the same wager.</summary>
        private readonly bool isSame;

        /// <summary>Whether the conversation got to an ending. Until then, there's an offer on the table.</summary>
        private bool isOver;

        private bool lost;

        private GamblerTable(QuestPart_Gambler part, Pawn colonist)
        {
            this.part = part;
            this.colonist = colonist;
            isBack = part.waiting.Count > 0;
            Rand.PushState(part.stakeSeed);
            try
            {
                stakes = isBack ? Stake.Resume(part.waiting, part.gambler, colonist, out isSame) : Stake.ChooseFor(part.gambler, colonist);
            }
            finally
            {
                Rand.PopState();
            }
        }

        private Pawn Gambler => part.gambler;

        private GamblerTaleDef Tale => part.tale;

        private bool IsLastRound => stakes.Count == 1;

        /// <summary>Opens the window, which pauses RimWorld. Closing it ends the quest, unless there's still an offer to think about.</summary>
        public static void Open(QuestPart_Gambler part, Pawn colonist)
        {
            var table = new GamblerTable(part, colonist);
            if (table.stakes.Count > 0 && !table.isBack)
            {
                StoryHistory.Add(part.tale);
            }
            var window = new GamblerWindow(table.FirstNode())
            {
                closeAction = table.Finish,
            };
            Find.WindowStack.Add(window);
        }

        private DiaNode FirstNode()
        {
            return stakes.Count == 0 ? EndNode("FQ_GamblerNothingToBet".Translate(Gambler.Named("PAWN")))
                : isBack ? OfferNode((isSame ? "FQ_GamblerBack" : "FQ_GamblerBackChanged").Translate(Gambler.Named("PAWN")))
                : OfferNode((stakes.Count == 1 ? "FQ_GamblerIntroOneRound" : "FQ_GamblerIntro").Translate(Gambler.Named("PAWN"), TalePart(Tale.opening)));
        }

        private TaggedString Tell(string text) => text.Formatted(Gambler.Named("PAWN"));

        /// <summary>A part of the gambler's story, to put inside a longer text.</summary>
        private NamedArgument TalePart(string text) => Tell(text).Named("TALE");

        /// <summary>What they tell the player on the way to the next wager, whether the one before was won or skipped.</summary>
        private NamedArgument NextTalePart() => TalePart(IsLastRound ? Tale.last : Tale.middle);

        private GamblerWindow.OfferNode OfferNode(TaggedString opening)
        {
            var node = new GamblerWindow.OfferNode(opening, stakes[0]);
            node.options.Add(new DiaOption("FQ_GamblerCallHeads".Translate()) { linkLateBind = () => Flip(heads: true) });
            node.options.Add(new DiaOption("FQ_GamblerCallTails".Translate()) { linkLateBind = () => Flip(heads: false) });
            if (!part.skipped && !IsLastRound)
            {
                node.options.Add(new DiaOption("FQ_GamblerSkip".Translate()) { linkLateBind = Skip });
            }
            node.options.Add(new DiaOption("FQ_GamblerLater".Translate()) { resolveTree = true });
            node.options.Add(new DiaOption((part.wins > 0 ? "FQ_GamblerStop" : "FQ_GamblerRefuse").Translate()) { linkLateBind = Leave });
            return node;
        }

        /// <summary>Keeps the wager open until the player comes back, or the caravan leaves.</summary>
        private void ThinkAboutIt()
        {
            part.waiting = stakes.ConvertAll(s => s.Save());
            if (part.wins > 0)
            {
                // Leaving with winnings is a success, even if they never come back.
                foreach (QuestPart_QuestEnd end in part.quest.PartsListForReading.OfType<QuestPart_QuestEnd>())
                {
                    end.outcome = QuestEndOutcome.Success;
                }
            }
        }

        /// <summary>Takes the wager on offer off the table, once it's been played or skipped.</summary>
        private void NextRound()
        {
            stakes.RemoveAt(0);
            part.round++;
        }

        /// <summary>Moves on to the next wager without playing this one. Only once, so that it's a choice worth thinking about.</summary>
        private GamblerWindow.OfferNode Skip()
        {
            part.skipped = true;
            NextRound();
            return OfferNode((IsLastRound ? "FQ_GamblerSkippedToLast" : "FQ_GamblerSkipped").Translate(Gambler.Named("PAWN"), NextTalePart()));
        }

        private DiaNode Leave() => EndNode(Tell(part.wins > 0 ? Tale.stopped : Tale.refused));

        private DiaNode Flip(bool heads)
        {
            Stake stake = stakes[0];
            bool landedHeads = Rand.Bool;
            if (part.testWins.Count > part.round)
            {
                landedHeads = heads == part.testWins[part.round];
            }
            bool won = heads == landedHeads;
            string side = (landedHeads ? "FQ_GamblerHeads" : "FQ_GamblerTails").Translate();
            NextRound();
            if (!won)
            {
                lost = true;
                string label = stake.Label;
                stake.Forfeit(Gambler, colonist);
                return EndNode("FQ_GamblerLost".Translate(side, label, Gambler.Named("PAWN"), TalePart(Tale.won)));
            }

            TaggedString result = "FQ_GamblerWon".Translate(side, stake.PrizeLabel, Gambler.Named("PAWN"));
            stake.PayOut(Gambler, colonist);
            part.wins++;
            if (stakes.Count == 0)
            {
                return EndNode(result + "\n\n" + Tell(Tale.cleanedOut));
            }
            string next = !IsLastRound ? "FQ_GamblerAgain" : part.wins == 1 ? "FQ_GamblerAgainLast" : "FQ_GamblerAgainLastTwoWins";
            return OfferNode(result + "\n\n" + next.Translate(Gambler.Named("PAWN"), NextTalePart()));
        }

        private DiaNode EndNode(TaggedString text)
        {
            isOver = true;
            var node = new DiaNode(text);
            node.options.Add(new DiaOption("Close".Translate()) { resolveTree = true });
            return node;
        }

        /// <summary>Runs when the window closes. RimWorld does that before it runs the action of the option that closed it.</summary>
        private void Finish()
        {
            if (!isOver)
            {
                ThinkAboutIt();
            }
            else if (part.quest.State == QuestState.Ongoing)
            {
                QuestEndOutcome outcome = lost ? QuestEndOutcome.Fail : part.wins > 0 ? QuestEndOutcome.Success : QuestEndOutcome.Unknown;
                part.quest.End(outcome, sendLetter: false, playSound: false);
            }
        }
    }
}
