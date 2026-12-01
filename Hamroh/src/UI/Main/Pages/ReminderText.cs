using System;
using System.Collections.Generic;
using System.Globalization;
using Hamroh.Core.Reminders;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>A reminder's schedule in words.</summary>
    static class ReminderText
    {
        public static string Schedule(Reminder r)
        {
            string when = r.Prayer == Reminder.NoPrayer
                ? Time(DateTime.Today + r.Time)
                : L.Prayer(r.Prayer) + ", " + Offset(r.OffsetMinutes);
            return RepeatText(r) + " · " + when;
        }

        public static string Offset(int minutes)
        {
            if (minutes == 0) return L.T("OffsetAt");
            return L.F(minutes < 0 ? "OffsetBefore" : "OffsetAfter", Math.Abs(minutes));
        }

        public static string Weekday(int fromMonday)
        {
            return L.T("Weekday" + (fromMonday + 1));
        }

        static string RepeatText(Reminder r)
        {
            switch (r.Repeat)
            {
                case Repeat.Once: return Date(r.Date);
                case Repeat.Weekly:
                    var days = new List<string>();
                    for (int i = 0; i < 7; i++)
                        if ((r.Days & (1 << i)) != 0) days.Add(Weekday(i));
                    return string.Join(", ", days);
                case Repeat.Monthly: return L.F("EveryMonthOn", r.Date.Day);
                case Repeat.Yearly:
                    return L.F("EveryYearOn", r.Date.ToString("dd.MM", CultureInfo.InvariantCulture));
                default: return L.T("RepeatDaily");
            }
        }

        public static string Date(DateTime date)
        {
            return date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
        }

        public static string Time(DateTime time)
        {
            return time.ToString("HH:mm", CultureInfo.InvariantCulture);
        }

        public static string DayAndTime(DateTime time)
        {
            return time.ToString("dd.MM HH:mm", CultureInfo.InvariantCulture);
        }
    }
}
