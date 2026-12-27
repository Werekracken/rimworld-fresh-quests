using System;
using System.Linq;

namespace FreshQuests.Sleep
{
    /// <summary>
    /// How long the study takes, what it pays, and how likely it is to find something. Free of RimWorld code, so
    /// that the unit tests can run it.
    /// </summary>
    public static class SleepRules
    {
        public const int Nights = 3;

        /// <summary>The fewest colonists with something left to find that make a visit worthwhile.</summary>
        public const int MinSubjects = 3;

        public const int SilverEach = 40;

        /// <summary>For seeing the study through to the end.</summary>
        public const int FinishedGoodwill = 10;

        /// <summary>When the researcher goes to bed in most colonies: after going over their notes, and when a night owl would rather be asleep.</summary>
        private const int UsualBedHour = 11;

        private const int HoursInBed = 8;

        private const int TicksPerHour = 2500;
        private const int HoursPerDay = 24;

        /// <summary>When the researcher goes over their notes: most people are up, and the notes cover a whole night.</summary>
        private const int MorningHour = 8;

        /// <summary>The shortest time that has a night's sleep in it. A morning any sooner than this is skipped.</summary>
        private const int MinHoursBefore = 12;

        /// <summary>The chance that a night reveals anyone's trait. Over a whole study, it's about 7 in 8.</summary>
        private const double ChancePerNight = 0.5;

        /// <summary>When the researcher should go to bed, to be up while as many colonists as possible are asleep, even if they're all night owls.</summary>
        /// <param name="sleepersAt">How many colonists plan to be asleep at an hour of the day, from 0 to 23.</param>
        public static int BedHour(Func<int, int> sleepersAt)
        {
            var hours = Enumerable.Range(0, HoursPerDay).ToList();
            return hours.OrderBy(bed => hours.Where(hour => IsInBed(hour, bed)).Sum(sleepersAt))
                .ThenBy(bed => Math.Min(HoursSince(UsualBedHour, bed), HoursSince(bed, UsualBedHour)))
                .First();
        }

        public static bool IsInBed(int hour, int bedHour) => HoursSince(bedHour, hour) < HoursInBed;

        private static int HoursSince(int earlier, int hour) => (hour - earlier + HoursPerDay) % HoursPerDay;

        /// <summary>How long until the next morning with a night's sleep before it.</summary>
        /// <param name="hour">The time of day now, from 0 to 24.</param>
        public static int TicksToMorning(float hour)
        {
            float hours = (MorningHour - hour + HoursPerDay) % HoursPerDay;
            return (int)((hours < MinHoursBefore ? hours + HoursPerDay : hours) * TicksPerHour);
        }

        /// <summary>
        /// The chance that one dreamer's trait is revealed tonight. It's lower when there are more of them, so that
        /// something is just as likely to turn up in a colony of any size.
        /// </summary>
        /// <param name="dreamers">How many were studied, and have something left to find.</param>
        public static float RevealChance(int dreamers) => dreamers <= 0 ? 0f : (float)(1.0 - Math.Pow(1.0 - ChancePerNight, 1.0 / dreamers));

        /// <summary>What the researcher pays for one night. There are only so many beds they can visit in it, which keeps this reasonable.</summary>
        public static int PayFor(int studied) => SilverEach * studied;
    }
}
