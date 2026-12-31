using System;
using System.Collections.Generic;
using System.Linq;

namespace FreshQuests.Loan
{
    /// <summary>
    /// The terms of a loan: how much can be lent, what it earns, how long it takes, and how risky each choice
    /// is. Free of RimWorld code, so that the unit tests can run it. A "roll" is always a random number from 0 to 1.
    /// </summary>
    public static class LoanRules
    {
        /// <summary>The colony needs this much silver in storage, or nobody asks for a loan.</summary>
        public const int MinSilver = 500;

        /// <summary>What a loan earns each day, as a share of what was lent. It doesn't compound.</summary>
        public const float DailyRate = 0.03f;

        /// <summary>The better rate for letting it ride.</summary>
        public const float RideRate = 0.04f;

        /// <summary>The chance that the borrower is ruined each time the player lets it ride.</summary>
        public static readonly float[] RideRisks = { 0.1f, 0.25f };

        /// <summary>The chance that the borrower's plans work out after asking for more, with and without the extra silver.</summary>
        public const float RescuedChance = 0.75f;
        public const float NotRescuedChance = 0.5f;

        /// <summary>What the owner's faction thinks of getting a stolen case back, or not.</summary>
        public const int ReturnedGoodwill = 15;
        public const int RefusedGoodwill = -10;

        private const int TicksPerDay = 60000;

        /// <summary>Amounts are rounded down to a multiple of this.</summary>
        private const int RoundTo = 5;

        private static readonly float[] Shares = { 0.15f, 0.3f, 0.5f };
        private static readonly int[] MostToLend = { 1500, 3000, 5000 };

        /// <summary>What can happen between the loan and the end of it. Each loan has at most one.</summary>
        public enum Complication
        {
            None,
            LetItRide,
            Buyer,
            Claimant,
            SecondLoan,
        }

        /// <summary>What's in the case.</summary>
        public enum Contents
        {
            Valuables,
            Junk,
        }

        /// <summary>What someone says about the case when they claim it's theirs. Only an honest claim gets its mark right.</summary>
        public enum Claim
        {
            Honest,
            WrongMark,
            Vague,
        }

        /// <summary>What the end of a loan can lead to.</summary>
        public enum Aftermath
        {
            None,

            /// <summary>A hostile faction comes after the colony.</summary>
            Raid,

            /// <summary>Two groups fight over the case, and the player loses it.</summary>
            Feud,

            /// <summary>Two groups who both want the case raid the colony at once. The player keeps it if they can.</summary>
            RivalRaids,
        }

        /// <summary>What the borrower owes. It grows by the same amount each day.</summary>
        /// <param name="Settled">What was already owed on the day it was last agreed.</param>
        /// <param name="Principal">What earns interest.</param>
        /// <param name="Rate">The share of the principal that's added each day.</param>
        /// <param name="Since">The tick it was last agreed.</param>
        public readonly record struct Debt(float Settled, float Principal, float Rate, int Since)
        {
            public static Debt New(int amount, int now) => new(amount, amount, DailyRate, now);

            public int Owed(int now) => (int)Math.Round(Settled + (Principal * Rate * Math.Max(0, now - Since) / TicksPerDay));

            /// <summary>Lends more on the same terms. The extra only earns from now on.</summary>
            public Debt Add(int amount, int now) => this with { Settled = Owed(now) + amount, Principal = Principal + amount, Since = now };

            /// <summary>Lends everything that's owed again, at a better rate.</summary>
            public Debt Ride(int now) => new(Owed(now), Owed(now), RideRate, now);
        }

        /// <summary>The amounts the player can lend, smallest first.</summary>
        /// <param name="silver">How much silver the colony has in storage.</param>
        public static List<int> Amounts(int silver) => Shares.Select((share, i) => Round(Math.Min(silver * share, MostToLend[i]))).ToList();

        /// <summary>How long until the borrower comes back: 10 to 30 days.</summary>
        public static int TermTicks(float roll) => (int)((10f + (20f * roll)) * TicksPerDay);

        /// <summary>How long until the borrower comes back after the player lets it ride: 8 to 20 days.</summary>
        public static int RideTicks(float roll) => (int)((8f + (12f * roll)) * TicksPerDay);

        /// <summary>When the complication comes, if it's one that comes before the borrower does. It's around halfway.</summary>
        public static int EventTicks(int termTicks, float roll) => (int)(termTicks * (0.4f + (0.2f * roll)));

        /// <summary>What the buyer pays for the case: a sure profit, but always less than waiting would earn.</summary>
        public static int BuyerOffer(int lent, float roll) => (int)(lent * (1.1f + (0.15f * roll)));

        /// <summary>How much more the borrower asks for.</summary>
        public static int SecondLoan(int lent) => Round(lent / 2f);

        /// <summary>What the case's contents are worth. It's never more than the loan.</summary>
        public static float CaseValue(int lent, Contents contents, float roll)
        {
            return lent * contents switch
            {
                Contents.Valuables => 0.6f + (0.4f * roll),
                _ => 0.05f + (0.15f * roll),
            };
        }

        /// <summary>A case that's really stolen always holds valuables, or nobody would come after it.</summary>
        public static Contents ContentsFor(bool stolen, float roll)
        {
            return stolen || roll < 0.5f ? Contents.Valuables : Contents.Junk;
        }

        /// <summary>Half of the claims are honest.</summary>
        public static Claim ClaimFor(float roll) => roll < 0.5f ? Claim.Honest : roll < 0.75f ? Claim.WrongMark : Claim.Vague;

        /// <summary>Whether the borrower is ruined after the player lets it ride.</summary>
        /// <param name="timesBefore">How many times they already did.</param>
        /// <param name="roll">Decided when the loan is made.</param>
        public static bool RideFails(int timesBefore, float roll) => roll < RideRisks[timesBefore];

        /// <summary>Whether the borrower is ruined after asking for more. Helping can't make it worse.</summary>
        public static bool RescueFails(bool helped, float roll) => roll >= (helped ? RescuedChance : NotRescuedChance);

        /// <summary>How strong each side of a feud is. It's always enough for a few fighters, even at a poor colony.</summary>
        public static float FeudPoints(float threatPoints) => Math.Clamp(threatPoints * 0.75f, 400f, 2500f);

        /// <summary>
        /// How strong each of two rival raids is. Unlike a feud, there's no minimum here, because both of them attack the
        /// player, and that would be too much for a poor colony.
        /// </summary>
        public static float RivalRaidPoints(float threatPoints) => threatPoints * 0.75f;

        private static int Round(float amount) => (int)amount / RoundTo * RoundTo;
    }
}
