using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace FreshQuests.Sculpture
{
    /// <summary>
    /// The conversation where the player picks a sculpture to hand over. It shows what the visitor would give for
    /// each one, and nothing happens until the player confirms.
    /// </summary>
    public sealed class Unveiling
    {
        /// <summary>The most sculptures to list, best payment first, so that the options fit in the window.</summary>
        private const int MaxListed = 8;

        private readonly QuestPart_Sculpture part;
        private readonly Pawn colonist;

        private Unveiling(QuestPart_Sculpture part, Pawn colonist)
        {
            this.part = part;
            this.colonist = colonist;
        }

        private Pawn Visitor => part.visitor;

        private SculptureRules.Stay Stay => SculptureRules.StayFor(Visitor.needs?.mood?.CurLevelPercentage ?? 0.5f);

        /// <summary>Opens the window, which pauses RimWorld.</summary>
        public static void Open(QuestPart_Sculpture part, Pawn colonist)
        {
            Find.WindowStack.Add(new Dialog_NodeTree(new Unveiling(part, colonist).ChooseNode(), title: "FQ_SculptureTitle".Translate()));
        }

        private DiaNode ChooseNode()
        {
            var offers = Sculptures().Select(b => (Sculpture: b, Payment: PaymentFor(b)))
                .OrderByDescending(o => o.Payment.Heirloom).ThenByDescending(o => o.Payment.Silver)
                .Take(MaxListed).ToList();
            TaggedString text = (offers.Count > 0 ? "FQ_SculptureChoose" : "FQ_SculptureNoneYet").Translate(Visitor.Named("PAWN"), part.favorite.label.Named("MATERIAL"));
            var node = new DiaNode(text + "\n\n" + MoodText());
            foreach (var (sculpture, payment) in offers)
            {
                node.options.Add(new DiaOption("FQ_SculptureOption".Translate(ShortLabelOf(sculpture), Describe(payment)).CapitalizeFirst()) { linkLateBind = () => ConfirmNode(sculpture, payment) });
            }
            node.options.Add(new DiaOption((offers.Count > 0 ? "FQ_SculptureNotYet" : "Close").Translate()) { resolveTree = true });
            return node;
        }

        private DiaNode ConfirmNode(Thing sculpture, SculptureRules.Payment payment)
        {
            string text = payment.Accepted ? "FQ_SculptureConfirm" : "FQ_SculptureConfirmAwful";
            var node = new DiaNode(text.Translate(LabelOf(sculpture), Describe(payment), Visitor.Named("PAWN")) + HeirloomText(payment));
            node.options.Add(new DiaOption("FQ_SculptureHandOver".Translate()) { linkLateBind = () => HandOver(sculpture, payment) });
            node.options.Add(new DiaOption("GoBack".Translate()) { linkLateBind = ChooseNode });
            return node;
        }

        private DiaNode HandOver(Thing sculpture, SculptureRules.Payment payment)
        {
            (string text, string reaction) = !payment.Accepted ? ("FQ_SculptureRefused", part.story.refused)
                : payment.Heirloom ? ("FQ_SculptureDelighted", part.story.delighted)
                : QualityOf(sculpture) <= QualityCategory.Poor ? ("FQ_SculptureDisappointed", part.story.disappointed)
                : ("FQ_SculpturePleased", part.story.pleased);
            var node = new DiaNode(text.Translate(Visitor.Named("PAWN"), Describe(payment).Named("PAYMENT"), part.StoryPart(reaction, "REACTION")) + HeirloomText(payment));
            node.options.Add(new DiaOption("Close".Translate()) { resolveTree = true });

            if (payment.Accepted)
            {
                Take(sculpture);
                Pay(payment);
            }
            part.SendHome();
            // Before the goodwill changes, because that could make them hostile, which would fail the quest.
            part.quest.End(QuestEndOutcome.Success, sendLetter: false, playSound: false);
            part.faction?.TryAffectGoodwillWith(Faction.OfPlayer, payment.Goodwill, reason: HistoryEventDefOf.QuestGoodwillReward, lookTarget: Visitor);
            return node;
        }

        /// <summary>The finished sculptures of this visitor on the map, whether they're on display or packed up.</summary>
        private IEnumerable<Thing> Sculptures()
        {
            Map map = Visitor.Map;
            return map.listerThings.ThingsOfDef(FreshQuestsDefOf.FQ_SculptureItem)
                .Concat(map.listerThings.ThingsInGroup(ThingRequestGroup.MinifiedThing))
                .Where(t => t.GetInnerIfMinified().TryGetComp<CompSculpture>()?.IsOf(Visitor) == true && !t.Position.Fogged(map));
        }

        private SculptureRules.Payment PaymentFor(Thing sculpture)
        {
            Thing inner = sculpture.GetInnerIfMinified();
            SculptureRules.Payment payment = SculptureRules.PaymentFor((int)QualityOf(sculpture), inner.MarketValue, inner.Stuff == part.favorite, Stay);
            return payment with { Heirloom = payment.Heirloom && part.HasHeirloom };
        }

        private static string LabelOf(Thing sculpture) => sculpture.GetInnerIfMinified().LabelNoCount;

        /// <summary>Only the material and quality, because longer options get cut off.</summary>
        private static string ShortLabelOf(Thing sculpture) => "FQ_SculptureShortLabel".Translate(QualityOf(sculpture).GetLabel(), sculpture.GetInnerIfMinified().Stuff.LabelAsStuff);

        private static QualityCategory QualityOf(Thing sculpture)
        {
            sculpture.GetInnerIfMinified().TryGetQuality(out QualityCategory quality);
            return quality;
        }

        private TaggedString MoodText()
        {
            string key = Stay switch
            {
                SculptureRules.Stay.Happy => "FQ_SculptureHappy",
                SculptureRules.Stay.Unhappy => "FQ_SculptureUnhappy",
                _ => "FQ_SculptureFine",
            };
            return key.Translate(Visitor.Named("PAWN"));
        }

        private TaggedString HeirloomText(SculptureRules.Payment payment)
        {
            return payment.Heirloom ? "\n\n" + "FQ_SculptureHeirloomIs".Translate(part.heirloom.LabelNoCount) : TaggedString.Empty;
        }

        /// <summary>What they'd give, such as "865 silver, +15 goodwill, and the heirloom".</summary>
        private static string Describe(SculptureRules.Payment payment)
        {
            var parts = new List<string>();
            if (payment.Silver > 0)
            {
                parts.Add("FQ_SculptureSilver".Translate(payment.Silver));
            }
            if (payment.Goodwill != 0)
            {
                parts.Add("FQ_SculptureGoodwill".Translate(payment.Goodwill.ToStringWithSign()));
            }
            if (payment.Heirloom)
            {
                parts.Add("FQ_SculptureHeirloom".Translate());
            }
            return parts.ToCommaList(useAnd: true);
        }

        private void Take(Thing sculpture)
        {
            if (sculpture is MinifiedThing)
            {
                sculpture.DeSpawn();
            }
            else
            {
                sculpture = sculpture.MakeMinified();
            }
            if (!Visitor.inventory.innerContainer.TryAdd(sculpture))
            {
                Log.Error($"[Fresh Quests] The visitor couldn't take {sculpture}.");
                sculpture.Destroy();
            }
        }

        private void Pay(SculptureRules.Payment payment)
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
