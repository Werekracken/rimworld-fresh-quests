using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using FreshQuests.Sculpture;
using Xunit;
using Material = FreshQuests.Sculpture.SculptureRules.Material;
using Stay = FreshQuests.Sculpture.SculptureRules.Stay;

namespace FreshQuests.Tests
{
    public class SculptureRulesTests
    {
        private const float Rich = 1000000f;

        [Theory]
        [InlineData(500, 10000f, false)] // Enough for a sculpture, but it would take everything they have.
        [InlineData(1999, 10000f, false)]
        [InlineData(2000, 10000f, true)]
        [InlineData(2000, 9000f, false)] // They can spare it, but it's too much for a colony this poor.
        public void Silver_is_only_asked_for_if_the_colony_can_spare_and_afford_it(int inStock, float wealth, bool expected)
        {
            Assert.Equal(expected, SculptureRules.IsSuitable(new Material(500, 1f, inStock, true, true), wealth));
        }

        [Theory]
        [InlineData(2000, 100000f, true)]
        [InlineData(2000, 90000f, false)]
        [InlineData(1000, Rich, false)]
        public void Gold_is_only_for_rich_colonies(int inStock, float wealth, bool expected)
        {
            Assert.Equal(expected, SculptureRules.IsSuitable(new Material(500, 10f, inStock, true, true), wealth));
        }

        [Theory]
        [InlineData(0, true, true)] // Somewhere in the mountain.
        [InlineData(0, false, false)]
        [InlineData(50, false, false)]
        [InlineData(200, false, true)]
        public void Other_materials_can_be_obtained_or_spared(int inStock, bool canGetMore, bool expected)
        {
            Assert.Equal(expected, SculptureRules.IsSuitable(new Material(50, 5f, inStock, canGetMore, false), 0f));
        }

        [Fact]
        public void Better_work_never_earns_less()
        {
            var payments = Enumerable.Range(0, 7).Select(q => SculptureRules.PaymentFor(q, 160f, isFavorite: true, Stay.Fine)).ToList();

            for (int i = 1; i < payments.Count; i++)
            {
                Assert.True(payments[i].Silver > payments[i - 1].Silver);
                Assert.True(payments[i].Goodwill > payments[i - 1].Goodwill);
            }
        }

        [Fact]
        public void Awful_work_is_refused_and_poor_work_only_covers_its_value()
        {
            Assert.Equal(new SculptureRules.Payment(false, 0, -15, false), SculptureRules.PaymentFor(0, 80f, isFavorite: true, Stay.Fine));
            Assert.Equal(new SculptureRules.Payment(true, 120, -5, false), SculptureRules.PaymentFor(1, 120f, isFavorite: true, Stay.Fine));
        }

        [Fact]
        public void The_heirloom_needs_excellent_work_in_the_favorite_material()
        {
            Assert.Equal(new[] { 4, 5, 6 }, Enumerable.Range(0, 7).Where(q => SculptureRules.PaymentFor(q, 160f, isFavorite: true, Stay.Fine).Heirloom));
            Assert.DoesNotContain(Enumerable.Range(0, 7), q => SculptureRules.PaymentFor(q, 160f, isFavorite: false, Stay.Fine).Heirloom);
        }

        [Theory]
        [InlineData(0f, Stay.Unhappy)]
        [InlineData(0.34f, Stay.Unhappy)]
        [InlineData(0.35f, Stay.Fine)]
        [InlineData(0.69f, Stay.Fine)]
        [InlineData(0.7f, Stay.Happy)]
        [InlineData(1f, Stay.Happy)]
        public void The_stay_depends_on_mood(float mood, Stay expected)
        {
            Assert.Equal(expected, SculptureRules.StayFor(mood));
        }

        [Fact]
        public void A_happy_guest_pays_more_and_an_unhappy_one_pays_less()
        {
            Assert.Equal(new SculptureRules.Payment(true, 560, 15, false), SculptureRules.PaymentFor(3, 200f, isFavorite: true, Stay.Happy));
            Assert.Equal(new SculptureRules.Payment(true, 500, 10, false), SculptureRules.PaymentFor(3, 200f, isFavorite: true, Stay.Fine));
            Assert.Equal(new SculptureRules.Payment(true, 440, 5, false), SculptureRules.PaymentFor(3, 200f, isFavorite: true, Stay.Unhappy));
        }

        /// <summary>The text has the numbers written out.</summary>
        [Theory]
        [InlineData("FQ_SculptureHappy", Stay.Happy)]
        [InlineData("FQ_SculptureUnhappy", Stay.Unhappy)]
        public void The_visitor_says_how_much_the_stay_changes(string key, Stay stay)
        {
            var usual = SculptureRules.PaymentFor(3, 0f, isFavorite: true, Stay.Fine);
            var changed = SculptureRules.PaymentFor(3, 0f, isFavorite: true, stay);
            string text = XDocument.Load(Path.Combine(ModContentTests.Root, "Languages", "English", "Keyed", "Sculpture.xml")).Root.Element(key).Value;

            Assert.Contains($" {Math.Abs(changed.Silver - usual.Silver) * 100 / usual.Silver}% ", text);
            Assert.Contains($" {Math.Abs(changed.Goodwill - usual.Goodwill)} ", text);
        }

        [Theory]
        [InlineData(160f)]
        [InlineData(5058f)] // Made of gold.
        public void Mood_changes_the_pay_by_the_same_amount_for_any_material(float marketValue)
        {
            Assert.Equal((int)marketValue + 180, SculptureRules.PaymentFor(2, marketValue, isFavorite: false, Stay.Happy).Silver);
            Assert.Equal((int)marketValue + 120, SculptureRules.PaymentFor(2, marketValue, isFavorite: false, Stay.Unhappy).Silver);
        }

        [Fact]
        public void A_good_stay_cannot_make_up_for_awful_work()
        {
            Assert.Equal(new SculptureRules.Payment(false, 0, -15, false), SculptureRules.PaymentFor(0, 80f, isFavorite: true, Stay.Happy));
        }

        [Theory]
        [InlineData(5, null, null, false)] // Still settling in.
        [InlineData(6, null, null, true)]
        [InlineData(20, 4, 4, false)] // This artist was just here.
        [InlineData(20, 5, 5, true)]
        [InlineData(20, null, 1, false)] // Another artist was just here.
        [InlineData(20, null, 2, true)]
        [InlineData(20, 8, 1, false)]
        public void Artists_let_the_visitor_settle_in_and_leave_gaps_between_chats(int sinceArrival, int? sinceThisArtist, int? sinceAnyArtist, bool expected)
        {
            const int hour = 2500;
            Assert.Equal(expected, SculptureRules.IsReadyToStudy(sinceArrival * hour, sinceThisArtist * hour, sinceAnyArtist * hour));
        }

        [Theory]
        [InlineData(0, null, true)]
        [InlineData(1, 23, false)]
        [InlineData(1, 24, true)]
        [InlineData(2, 100, false)] // They've told all of it.
        public void The_visitor_spreads_their_story_over_the_stay(int told, int? sinceLast, bool expected)
        {
            const int hour = 2500;
            Assert.Equal(expected, SculptureRules.IsReadyToConfess(told, sinceLast * hour));
        }
    }
}
