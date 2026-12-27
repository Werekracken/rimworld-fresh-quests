using FreshQuests.Gambler;

namespace FreshQuests.Sculpture
{
    /// <summary>
    /// Which materials the visitor can ask for, and what they pay for a sculpture. Free of RimWorld code, so that
    /// the unit tests can run it.
    /// </summary>
    public static class SculptureRules
    {
        /// <summary>One sculpture uses at most this share of the colony's stock, unless it can get more of the material.</summary>
        private const float SpareShare = 0.25f;

        private const int TicksPerHour = 2500;

        /// <summary>How long the visitor has to settle in before artists come to study them.</summary>
        private const int SettleInTicks = 6 * TicksPerHour;

        /// <summary>How long an artist waits before studying the visitor again.</summary>
        private const int SameArtistTicks = 5 * TicksPerHour;

        /// <summary>How long the visitor is left alone by every artist, so that a colony full of them takes turns.</summary>
        private const int AnyArtistTicks = 2 * TicksPerHour;

        /// <summary>How many parts of their story a visitor tells the artists.</summary>
        public const int Confessions = 2;

        /// <summary>How long a visitor waits before telling more of it, so that it's spread over the stay.</summary>
        private const int ConfessionTicks = 24 * TicksPerHour;

        private const int Awful = 0;
        private const int Excellent = 4;

        /// <summary>The mood a visitor needs to be happy with their stay.</summary>
        private const float HappyMood = 0.7f;

        /// <summary>Below this, they're unhappy. It's also where most people are at risk of a mental break.</summary>
        private const float UnhappyMood = 0.35f;

        /// <summary>How much of the bonus for quality mood adds or takes away. It leaves the market value alone, or else an expensive material would earn far more.</summary>
        private const int MoodBonusPercent = 20;

        private const int MoodGoodwill = 5;

        private static readonly int[] Bonus = { 0, 0, 150, 300, 500, 750, 1100 };
        private static readonly int[] Goodwill = { -15, -5, 5, 10, 15, 20, 25 };

        /// <summary>How the visitor feels about their stay.</summary>
        public enum Stay
        {
            Unhappy = -1,
            Fine = 0,
            Happy = 1,
        }

        /// <summary>A material a sculpture can be made of, and how much of it the colony has.</summary>
        /// <param name="Needed">How many units one sculpture uses.</param>
        /// <param name="UnitValue">What one unit is worth.</param>
        /// <param name="InStock">How many units the colony has in storage.</param>
        /// <param name="CanGetMore">Whether enough for a sculpture can be mined, harvested, or made on the map.</param>
        /// <param name="IsPrecious">Whether it's silver or gold, or counted in the same small units.</param>
        public readonly record struct Material(int Needed, float UnitValue, int InStock, bool CanGetMore, bool IsPrecious);

        /// <summary>What the visitor gives in return for a sculpture.</summary>
        /// <param name="Accepted">Whether they take the sculpture with them.</param>
        /// <param name="Silver">How much silver they pay.</param>
        /// <param name="Goodwill">The change in their faction's goodwill.</param>
        /// <param name="Heirloom">Whether they also give their heirloom.</param>
        public readonly record struct Payment(bool Accepted, int Silver, int Goodwill, bool Heirloom);

        /// <summary>Whether a visitor can have this as their favorite, so that nobody is asked for something ruinous.</summary>
        public static bool IsSuitable(Material material, float colonyWealth)
        {
            bool canSpare = material.Needed <= material.InStock * SpareShare;
            bool canGet = canSpare || (material.CanGetMore && !material.IsPrecious);
            // The most the gambler would bet is also the most a favorite material should cost.
            return canGet && material.Needed * material.UnitValue <= StakeLadder.CapFor(colonyWealth);
        }

        /// <summary>Whether an artist can go and study the visitor, without pestering them.</summary>
        /// <param name="sinceArrival">Ticks since the visitor came.</param>
        /// <param name="sinceThisArtist">Ticks since this artist last studied them, or null if they never have.</param>
        /// <param name="sinceAnyArtist">Ticks since any artist did, or null if nobody has.</param>
        public static bool IsReadyToStudy(int sinceArrival, int? sinceThisArtist, int? sinceAnyArtist)
        {
            return sinceArrival >= SettleInTicks && (sinceThisArtist ?? SameArtistTicks) >= SameArtistTicks && (sinceAnyArtist ?? AnyArtistTicks) >= AnyArtistTicks;
        }

        /// <summary>Whether the visitor tells the artist who's studying them another part of their story.</summary>
        /// <param name="told">How many parts they've told so far.</param>
        /// <param name="sinceLast">Ticks since they told the last one, or null if they haven't told any.</param>
        public static bool IsReadyToConfess(int told, int? sinceLast) => told < Confessions && (sinceLast ?? ConfessionTicks) >= ConfessionTicks;

        /// <summary>How a visitor in this mood feels about their stay.</summary>
        /// <param name="mood">The visitor's mood, from 0 to 1.</param>
        public static Stay StayFor(float mood) => mood >= HappyMood ? Stay.Happy : mood < UnhappyMood ? Stay.Unhappy : Stay.Fine;

        /// <summary>What the visitor gives for a sculpture. Better work never earns less.</summary>
        /// <param name="quality">From 0 (awful) to 6 (legendary), as RimWorld numbers them.</param>
        /// <param name="marketValue">What the sculpture is worth, which already depends on its quality and material.</param>
        /// <param name="isFavorite">Whether it's made of the visitor's favorite material.</param>
        /// <param name="stay">Changes what they pay, but can't make up for awful work.</param>
        public static Payment PaymentFor(int quality, float marketValue, bool isFavorite, Stay stay)
        {
            if (quality <= Awful)
            {
                return new Payment(false, 0, Goodwill[Awful], false);
            }
            int silver = (int)marketValue + (Bonus[quality] * (100 + ((int)stay * MoodBonusPercent)) / 100);
            return new Payment(true, silver, Goodwill[quality] + ((int)stay * MoodGoodwill), isFavorite && quality >= Excellent);
        }
    }
}
