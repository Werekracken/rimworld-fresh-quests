using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Bust
{
    /// <summary>
    /// The conversation where the player picks a bust to hand over. It shows what the visitor would give for
    /// each one, and nothing happens until the player confirms.
    /// </summary>
    public sealed class Unveiling
    {
        /// <summary>The most busts to list, best payment first, so that the options fit in the window.</summary>
        private const int MaxListed = 8;

        private readonly QuestPart_Bust part;
        private readonly Pawn colonist;

        private Unveiling(QuestPart_Bust part, Pawn colonist)
        {
            this.part = part;
            this.colonist = colonist;
        }

        private Pawn Visitor => part.visitor;

        private BustRules.Stay Stay => BustRules.StayFor(Visitor.needs?.mood?.CurLevelPercentage ?? 0.5f);

        /// <summary>Opens the window, which pauses RimWorld.</summary>
        public static void Open(QuestPart_Bust part, Pawn colonist)
        {
            Find.WindowStack.Add(new Dialog_NodeTree(new Unveiling(part, colonist).ChooseNode(), title: "FQ_BustTitle".Translate()));
        }

        private DiaNode ChooseNode()
        {
            var offers = Busts().Select(b => (Bust: b, Payment: PaymentFor(b)))
                .OrderByDescending(o => o.Payment.Heirloom).ThenByDescending(o => o.Payment.Silver)
                .Take(MaxListed).ToList();
            TaggedString text = (offers.Count > 0 ? "FQ_BustChoose" : "FQ_BustNoneYet").Translate(Visitor.Named("PAWN"), part.favorite.label.Named("MATERIAL"));
            var node = new DiaNode(text + "\n\n" + MoodText());
            foreach (var (bust, payment) in offers)
            {
                node.options.Add(new DiaOption("FQ_BustOption".Translate(ShortLabelOf(bust), Describe(payment)).CapitalizeFirst()) { linkLateBind = () => ConfirmNode(bust, payment) });
            }
            node.options.Add(new DiaOption((offers.Count > 0 ? "FQ_BustNotYet" : "Close").Translate()) { resolveTree = true });
            return node;
        }

        private DiaNode ConfirmNode(Thing bust, BustRules.Payment payment)
        {
            string text = payment.Accepted ? "FQ_BustConfirm" : "FQ_BustConfirmAwful";
            var node = new DiaNode(text.Translate(LabelOf(bust), Describe(payment), Visitor.Named("PAWN")) + HeirloomText(payment));
            node.options.Add(new DiaOption("FQ_BustHandOver".Translate()) { linkLateBind = () => HandOver(bust, payment) });
            node.options.Add(new DiaOption("GoBack".Translate()) { linkLateBind = ChooseNode });
            return node;
        }

        private DiaNode HandOver(Thing bust, BustRules.Payment payment)
        {
            string text = !payment.Accepted ? "FQ_BustRefused"
                : payment.Heirloom ? "FQ_BustDelighted"
                : QualityOf(bust) <= QualityCategory.Poor ? "FQ_BustDisappointed"
                : "FQ_BustPleased";
            var node = new DiaNode(text.Translate(Visitor.Named("PAWN"), Describe(payment).Named("PAYMENT")) + HeirloomText(payment));
            node.options.Add(new DiaOption("Close".Translate()) { resolveTree = true });

            if (payment.Accepted)
            {
                Take(bust);
                Pay(payment);
            }
            part.SendHome();
            // Before the goodwill changes, because that could make them hostile, which would fail the quest.
            part.quest.End(QuestEndOutcome.Success, sendLetter: false, playSound: false);
            part.faction?.TryAffectGoodwillWith(Faction.OfPlayer, payment.Goodwill, reason: HistoryEventDefOf.QuestGoodwillReward, lookTarget: Visitor);
            return node;
        }

        /// <summary>The finished busts of this visitor on the map, whether they're on display or packed up.</summary>
        private IEnumerable<Thing> Busts()
        {
            Map map = Visitor.Map;
            return map.listerThings.ThingsOfDef(FreshQuestsDefOf.FQ_BustSculpture)
                .Concat(map.listerThings.ThingsInGroup(ThingRequestGroup.MinifiedThing))
                .Where(t => t.GetInnerIfMinified().TryGetComp<CompBust>()?.IsOf(Visitor) == true && !t.Position.Fogged(map));
        }

        private BustRules.Payment PaymentFor(Thing bust)
        {
            Thing inner = bust.GetInnerIfMinified();
            BustRules.Payment payment = BustRules.PaymentFor((int)QualityOf(bust), inner.MarketValue, inner.Stuff == part.favorite, Stay);
            return payment with { Heirloom = payment.Heirloom && part.HasHeirloom };
        }

        private static string LabelOf(Thing bust) => bust.GetInnerIfMinified().LabelNoCount;

        /// <summary>Only the material and quality, because longer options get cut off.</summary>
        private static string ShortLabelOf(Thing bust) => "FQ_BustShortLabel".Translate(QualityOf(bust).GetLabel(), bust.GetInnerIfMinified().Stuff.LabelAsStuff);

        private static QualityCategory QualityOf(Thing bust)
        {
            bust.GetInnerIfMinified().TryGetQuality(out QualityCategory quality);
            return quality;
        }

        private TaggedString MoodText()
        {
            string key = Stay switch
            {
                BustRules.Stay.Happy => "FQ_BustHappy",
                BustRules.Stay.Unhappy => "FQ_BustUnhappy",
                _ => "FQ_BustFine",
            };
            return key.Translate(Visitor.Named("PAWN"));
        }

        private TaggedString HeirloomText(BustRules.Payment payment)
        {
            return payment.Heirloom ? "\n\n" + "FQ_BustHeirloomIs".Translate(part.heirloom.LabelNoCount) : TaggedString.Empty;
        }

        /// <summary>What they'd give, such as "865 silver, +15 goodwill, and the heirloom".</summary>
        private static string Describe(BustRules.Payment payment)
        {
            var parts = new List<string>();
            if (payment.Silver > 0)
            {
                parts.Add("FQ_BustSilver".Translate(payment.Silver));
            }
            if (payment.Goodwill != 0)
            {
                parts.Add("FQ_BustGoodwill".Translate(payment.Goodwill.ToStringWithSign()));
            }
            if (payment.Heirloom)
            {
                parts.Add("FQ_BustHeirloom".Translate());
            }
            return parts.ToCommaList(useAnd: true);
        }

        private void Take(Thing bust)
        {
            if (bust is MinifiedThing)
            {
                bust.DeSpawn();
            }
            else
            {
                bust = bust.MakeMinified();
            }
            if (!Visitor.inventory.innerContainer.TryAdd(bust))
            {
                Log.Error($"[Fresh Quests] The visitor couldn't take {bust}.");
                bust.Destroy();
            }
        }

        private void Pay(BustRules.Payment payment)
        {
            for (int left = payment.Silver; left > 0;)
            {
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = System.Math.Min(left, silver.def.stackLimit);
                left -= silver.stackCount;
                GenPlace.TryPlaceThing(silver, colonist.Position, colonist.Map, ThingPlaceMode.Near);
            }
            if (payment.Heirloom)
            {
                Visitor.inventory.innerContainer.TryDrop(part.heirloom, colonist.Position, colonist.Map, ThingPlaceMode.Near, out _);
            }
        }
    }
}
