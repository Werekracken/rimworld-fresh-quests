using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace FreshQuests.Gambler
{
    /// <summary>
    /// The game's dialog window, with room between the text and the options to list both sides of the bet.
    /// The rows are the trade window's own, so they have its icons, descriptions, and info buttons.
    /// </summary>
    public sealed class GamblerWindow : Dialog_NodeTree
    {
        private const float RowHeight = 30f;
        private const float Gap = 12f;

        // These match the game's own dialog window.
        private const float TitleSpace = 53f;
        private const float ScrollbarWidth = 16f;

        /// <summary>A step of the conversation that makes an offer.</summary>
        public sealed class OfferNode : DiaNode
        {
            public readonly Stake stake;
            public readonly List<Row> bet;
            public readonly List<Row> prize;

            public OfferNode(TaggedString text, Stake stake) : base(text)
            {
                this.stake = stake;
                bet = stake.Rows.ToList();
                prize = stake.PrizeRows.ToList();
            }
        }

        /// <summary>Something in the bet, in the form that the trade window's rows need.</summary>
        public sealed class Row : Tradeable
        {
            private readonly string label;

            public Row(Thing thing, string label)
            {
                thingsColony.Add(thing);
                this.label = label;
            }

            public override string Label => label;

            /// <summary>The same as the trade window shows for people and animals.</summary>
            public override string TipDescription => AnyThing is Pawn pawn
                ? pawn.MainDesc(writeFaction: true) + "\n\n" + pawn.DescriptionDetailed
                : base.TipDescription;
        }

        public GamblerWindow(DiaNode firstNode) : base(firstNode, title: "FQ_GamblerTitle".Translate())
        {
        }

        public override Vector2 InitialSize => new(760f, Mathf.Min(600f, UI.screenHeight));

        public override void DoWindowContents(Rect inRect)
        {
            if (curNode is not OfferNode offer)
            {
                minOptionsAreaHeight = 0f;
                base.DoWindowContents(inRect);
                return;
            }

            Text.Font = GameFont.Small;
            float optionsHeight = offer.options.Count * (Text.LineHeight + OptVerticalSpace);
            float listHeight = RowHeight * (1 + Mathf.Max(offer.bet.Count, offer.prize.Count));
            minOptionsAreaHeight = optionsHeight + listHeight + (3f * Gap);
            base.DoWindowContents(inRect);

            Rect lists = inRect.AtZero();
            // Right under the text, or just above the options if the text is so long that it scrolls.
            float textBottom = TitleSpace + Text.CalcHeight(offer.text, lists.width - ScrollbarWidth);
            lists.y = Mathf.Min(textBottom + (2f * Gap), lists.yMax - optionsHeight - Gap - listHeight);
            lists.height = listHeight;
            DrawSide(lists.LeftPartPixels((lists.width - Gap) / 2f), "FQ_GamblerYouBet".Translate(offer.stake.Value.ToStringMoney()), offer.bet);
            DrawSide(lists.RightPartPixels((lists.width - Gap) / 2f), "FQ_GamblerYouGet".Translate(offer.stake.PrizeValue.ToStringMoney()), offer.prize);
        }

        private static void DrawSide(Rect rect, TaggedString heading, List<Row> rows)
        {
            Rect line = rect.TopPartPixels(RowHeight);
            Widgets.Label(line, heading);
            foreach (Row row in rows)
            {
                line.y += RowHeight;
                Widgets.BeginGroup(line);
                TransferableUIUtility.DrawTransferableInfo(row, line.AtZero(), Color.white);
                Widgets.EndGroup();
                Text.Anchor = TextAnchor.UpperLeft;
            }
        }
    }
}
