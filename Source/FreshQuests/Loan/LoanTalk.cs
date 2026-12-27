using System;
using RimWorld;
using Verse;
using Visit = FreshQuests.Loan.QuestPart_Loan.Visit;

namespace FreshQuests.Loan
{
    /// <summary>
    /// The conversations about a loan. Each one says what's at stake, and can be closed and started again until the
    /// visitor leaves.
    /// </summary>
    public sealed class LoanTalk
    {
        private readonly QuestPart_Loan part;
        private readonly Pawn colonist;

        /// <summary>Kept here, because the quest forgets who it was when the conversation is over.</summary>
        private readonly Pawn visitor;

        private LoanTalk(QuestPart_Loan part, Pawn colonist)
        {
            this.part = part;
            this.colonist = colonist;
            visitor = part.Visitor;
        }

        private NamedArgument Person => visitor.Named("PAWN");

        private NamedArgument Borrower => part.borrower.Named("BORROWER");

        /// <summary>A part of the venture's story, to put inside a longer text.</summary>
        private NamedArgument Story(string text, string name) => text.Formatted(Person, Borrower).Named(name);

        /// <summary>What the borrower admits could happen if it goes wrong.</summary>
        private NamedArgument Stake => (part.Risk switch
        {
            LoanRules.Aftermath.Raid => "FQ_LoanStakeRaid",
            LoanRules.Aftermath.Feud => "FQ_LoanStakeFeud",
            _ => "FQ_LoanStakeCase",
        }).Translate().Named("STAKE");

        /// <summary>Opens the window, which pauses RimWorld.</summary>
        public static void Open(QuestPart_Loan part, Pawn colonist)
        {
            Find.WindowStack.Add(new Dialog_NodeTree(new LoanTalk(part, colonist).FirstNode(), title: "FQ_LoanTitle".Translate()));
        }

        private DiaNode FirstNode() => part.CurrentVisit switch
        {
            Visit.Offer => OfferNode(),
            Visit.Buyer => part.HasCase ? BuyerNode() : NoCaseNode(part.SendStrangerHome),
            Visit.Claimant => part.HasCase ? ClaimantNode() : NoCaseNode(part.SendStrangerHome),
            Visit.SecondLoan => SecondLoanNode(),
            _ => RepaymentNode(),
        };

        private DiaNode OfferNode()
        {
            var node = new DiaNode("FQ_LoanOffer".Translate(LoanRules.DailyRate.ToStringPercent(), Person, Story(part.venture.pitch, "PITCH")));
            int silver = ColonySilver.CountOn(part.Map);
            foreach (int amount in LoanRules.Amounts(Math.Max(silver, LoanRules.MinSilver)))
            {
                int daily = (int)Math.Round(amount * LoanRules.DailyRate);
                AddCostly(node, "FQ_LoanLend".Translate(amount, daily), amount, () =>
                {
                    part.Lend(amount, colonist);
                    return EndNode("FQ_LoanLent".Translate(Person));
                });
            }
            Add(node, "FQ_LoanTurnDown".Translate(), () =>
            {
                part.TurnDownOffer();
                return EndNode("FQ_LoanTurnedDown".Translate(Person));
            });
            return WithLater(node);
        }

        private DiaNode BuyerNode()
        {
            var node = new DiaNode("FQ_LoanBuyer".Translate(part.BuyerOffer, part.lent, Person, Borrower, Story(part.venture.buyerRemark, "REMARK")));
            Add(node, "FQ_LoanSell".Translate(part.BuyerOffer), () =>
            {
                part.SellCase(colonist);
                return EndNode("FQ_LoanSold".Translate(Person, Borrower));
            });
            Add(node, "FQ_LoanKeepCase".Translate(), () =>
            {
                part.SendStrangerHome();
                return EndNode("FQ_LoanNotSold".Translate(Person, Borrower));
            });
            return WithLater(node);
        }

        private DiaNode ClaimantNode()
        {
            TaggedString proof = part.claim switch
            {
                LoanRules.Claim.Honest => "FQ_LoanClaimMark".Translate(part.Contents.Mark, Person),
                LoanRules.Claim.WrongMark => "FQ_LoanClaimMark".Translate(part.Contents.WrongMark, Person),
                _ => "FQ_LoanClaimVague".Translate(Person),
            };
            NamedArgument faction = visitor.Faction.Named("FACTION");
            var node = new DiaNode("FQ_LoanClaimant".Translate(Person, Borrower, Story(part.venture.claimantRemark, "REMARK")) + "\n\n" + proof + "\n\n"
                + "FQ_LoanClaimStakes".Translate(part.lent, LoanRules.ReturnedGoodwill.ToStringWithSign(), LoanRules.RefusedGoodwill.ToStringWithSign(), Person, Borrower, faction));
            Add(node, "FQ_LoanGiveUp".Translate(), () =>
            {
                part.GiveUpCase(colonist);
                return EndNode((part.claim == LoanRules.Claim.Honest ? "FQ_LoanGaveToOwner" : "FQ_LoanGaveToLiar").Translate(part.lent, Person, Borrower, faction));
            });
            Add(node, "FQ_LoanKeepCase".Translate(), () =>
            {
                part.RefuseClaim();
                return EndNode((part.claim == LoanRules.Claim.Honest ? "FQ_LoanRefusedOwner" : "FQ_LoanRefusedLiar").Translate(Person, Borrower));
            });
            return WithLater(node);
        }

        private DiaNode SecondLoanNode()
        {
            var node = new DiaNode("FQ_LoanSecond".Translate(part.SecondLoan, LoanRules.RescuedChance.ToStringPercent(), LoanRules.NotRescuedChance.ToStringPercent(), Person, Story(part.venture.trouble, "TROUBLE"), Stake));
            AddCostly(node, "FQ_LoanHelp".Translate(part.SecondLoan), part.SecondLoan, () =>
            {
                part.AnswerSecondLoan(help: true);
                return EndNode("FQ_LoanHelped".Translate(Person));
            });
            Add(node, "FQ_LoanDontHelp".Translate(), () =>
            {
                part.AnswerSecondLoan(help: false);
                return EndNode("FQ_LoanNotHelped".Translate(Person));
            });
            return WithLater(node);
        }

        private DiaNode RepaymentNode()
        {
            int payment = part.Repayment;
            if (!part.HasCase)
            {
                var noCase = new DiaNode("FQ_LoanReturnNoCase".Translate(payment, Person));
                Add(noCase, "FQ_LoanTake".Translate(payment), () =>
                {
                    part.Repay(colonist.Position);
                    return EndNode("FQ_LoanRepaidNoCase".Translate(Person));
                });
                return WithLater(noCase);
            }

            TaggedString text = "FQ_LoanReturn".Translate(payment, part.lent, Person, Story(part.Stage.returned, "STORY"));
            if (part.CanRide)
            {
                text += "\n\n" + "FQ_LoanRideOffer".Translate(LoanRules.RideRate.ToStringPercent(), part.RideRisk.ToStringPercent(), Person, Story(part.Stage.ride, "PLAN"), Stake);
            }
            var node = new DiaNode(text);
            Add(node, "FQ_LoanTake".Translate(payment), () =>
            {
                string inside = part.Contents.Description;
                part.Repay(colonist.Position);
                return EndNode("FQ_LoanRepaid".Translate(Person, inside.Named("INSIDE")));
            });
            if (part.CanRide)
            {
                Add(node, "FQ_LoanRide".Translate(payment), () =>
                {
                    part.LetItRide();
                    return EndNode("FQ_LoanRiding".Translate(Person));
                });
            }
            return WithLater(node);
        }

        /// <summary>The case was lost or moved away before the player talked to someone who came for it.</summary>
        private DiaNode NoCaseNode(Action finish)
        {
            finish();
            return EndNode("FQ_LoanNothingToSee".Translate(Person));
        }

        private static void Add(DiaNode node, TaggedString label, Func<DiaNode> choose)
        {
            node.options.Add(new DiaOption(label) { linkLateBind = choose });
        }

        /// <summary>An option that needs silver, and says so if there isn't enough.</summary>
        private void AddCostly(DiaNode node, TaggedString label, int cost, Func<DiaNode> choose)
        {
            Add(node, label, choose);
            if (ColonySilver.CountOn(part.Map) < cost)
            {
                node.options[^1].Disable("FQ_LoanNotEnough".Translate());
            }
        }

        private static DiaNode WithLater(DiaNode node)
        {
            node.options.Add(new DiaOption("FQ_LoanLater".Translate()) { resolveTree = true });
            return node;
        }

        private static DiaNode EndNode(TaggedString text)
        {
            var node = new DiaNode(text);
            node.options.Add(new DiaOption("Close".Translate()) { resolveTree = true });
            return node;
        }
    }
}
