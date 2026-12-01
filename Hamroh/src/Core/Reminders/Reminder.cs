using System;

namespace Hamroh.Core.Reminders
{
    /// <summary>
    /// A reminder at a clock time, or a number of minutes before or after a prayer.
    /// Each time it comes due is identified by the date it belongs to: a prayer's clock time
    /// moves with the city and the adjustments, but the date stays.
    /// </summary>
    public sealed class Reminder
    {
        public const int NoPrayer = -1;

        public string Id = Guid.NewGuid().ToString("N");
        public string Title = "";
        public string Note = "";
        /// <summary>The only date, or the first one of a repeating reminder.</summary>
        public DateTime Date;
        /// <summary>The time of day; unused when tied to a prayer.</summary>
        public TimeSpan Time;
        /// <summary>A PrayerSlot position, or NoPrayer.</summary>
        public int Prayer = NoPrayer;
        /// <summary>Minutes after the prayer; negative is before it.</summary>
        public int OffsetMinutes;
        public Repeat Repeat;
        /// <summary>For Weekly: bit 0 is Monday, bit 6 is Sunday.</summary>
        public int Days;
        public bool Sound = true;
        public bool Enabled = true;

        /// <summary>Times that came due before this moment are never reported.</summary>
        public DateTime Since;
        /// <summary>The last date marked as done; DateTime.MinValue if none.</summary>
        public DateTime DoneDate;
        /// <summary>The last date a notification was shown for.</summary>
        public DateTime NotifiedDate;
        /// <summary>When to show it again, and for which date; DateTime.MinValue if not postponed.</summary>
        public DateTime SnoozedUntil, SnoozedDate;

        public static int DayBit(DayOfWeek day)
        {
            return 1 << (((int)day + 6) % 7);
        }
    }
}
