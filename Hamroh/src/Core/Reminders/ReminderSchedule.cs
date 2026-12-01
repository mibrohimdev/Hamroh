using System;

namespace Hamroh.Core.Reminders
{
    /// <summary>
    /// When reminders come due. "times" gives the prayer times of a date, indexed by PrayerSlot.
    /// </summary>
    public static class ReminderSchedule
    {
        // A yearly reminder comes back within this many days
        const int SearchDays = 400;

        public static bool OccursOn(Reminder r, DateTime date)
        {
            date = date.Date;
            DateTime start = r.Date.Date;
            if (date < start) return false;
            switch (r.Repeat)
            {
                case Repeat.Daily: return true;
                case Repeat.Weekly: return (r.Days & Reminder.DayBit(date.DayOfWeek)) != 0;
                case Repeat.Monthly: return date.Day == DayIn(date.Year, date.Month, start.Day);
                case Repeat.Yearly:
                    return date.Month == start.Month && date.Day == DayIn(date.Year, date.Month, start.Day);
                default: return date == start;
            }
        }

        /// <summary>The 31st becomes the last day of a shorter month, and 29 February the 28th.</summary>
        static int DayIn(int year, int month, int day)
        {
            return Math.Min(day, DateTime.DaysInMonth(year, month));
        }

        public static Occurrence On(Reminder r, DateTime date, Func<DateTime, DateTime[]> times)
        {
            date = date.Date;
            DateTime due = r.Prayer == Reminder.NoPrayer
                ? date + r.Time
                : times(date)[r.Prayer].AddMinutes(r.OffsetMinutes);
            return new Occurrence { Date = date, Due = due };
        }

        /// <summary>The latest time that has come due since the reminder was set up, or null.</summary>
        public static Occurrence? LatestDue(Reminder r, DateTime now, Func<DateTime, DateTime[]> times)
        {
            // An offset before a prayer can make tomorrow's reminder due today
            for (int back = -1; back <= SearchDays; back++)
            {
                DateTime date = now.Date.AddDays(-back);
                if (date < r.Date.Date || date < r.Since.Date.AddDays(-1)) break;
                if (!OccursOn(r, date)) continue;
                Occurrence found = On(r, date, times);
                if (found.Due > now) continue;
                return found.Due >= r.Since ? found : (Occurrence?)null;
            }
            return null;
        }

        /// <summary>The next time after now that isn't marked as done, or null.</summary>
        public static Occurrence? Next(Reminder r, DateTime now, Func<DateTime, DateTime[]> times)
        {
            DateTime date = now.Date.AddDays(-1);
            if (date < r.Date.Date) date = r.Date.Date;
            for (int i = 0; i <= SearchDays; i++, date = date.AddDays(1))
            {
                if (!OccursOn(r, date) || date <= r.DoneDate) continue;
                Occurrence found = On(r, date, times);
                if (found.Due > now) return found;
            }
            return null;
        }

        /// <summary>The latest due time if it is not marked as done yet, or null.</summary>
        public static Occurrence? Unfinished(Reminder r, DateTime now, Func<DateTime, DateTime[]> times)
        {
            if (!r.Enabled) return null;
            Occurrence? latest = LatestDue(r, now, times);
            return latest != null && latest.Value.Date > r.DoneDate ? latest : null;
        }
    }
}
