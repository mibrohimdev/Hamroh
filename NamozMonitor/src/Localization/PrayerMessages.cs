using System;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Core.Ramadan;

namespace NamozMonitor.Localization
{
    /// <summary>Turns prayer and Ramadan data into texts in the current language.</summary>
    public static class PrayerMessages
    {
        /// <summary>Notification title.</summary>
        public static string Title(PrayerEvent due, int minutesLeft)
        {
            if (due.Sahar) return L.T("SaharTitle");
            string name = L.Prayer(due.Prayer);
            bool saharEdge = due.Fasting && due.Prayer == PrayerSlot.Fajr;
            bool iftarEdge = due.Fasting && due.Prayer == PrayerSlot.Maghrib;
            if (due.Reminder)
            {
                if (saharEdge) return L.F("SaharEndsTitle", minutesLeft);
                if (iftarEdge) return L.F("IftarSoonTitle", minutesLeft);
                return L.F("ReminderTitle", name, minutesLeft);
            }
            if (saharEdge) return L.F("SaharOverTitle", name);
            if (iftarEdge) return L.F("IftarTitle", name);
            return L.F("PrayerTitle", name);
        }

        /// <summary>When the next time is a fasting boundary, it is named sahar or iftar.</summary>
        public static string NextName(PrayerStatus status, Fast fast)
        {
            return fast != null && fast.Target == status.NextTime
                ? L.T(fast.Iftar ? "Iftar" : "Sahar")
                : L.Prayer(status.Next);
        }

        public static string FastLabel(Fast fast)
        {
            return L.T(fast.Iftar ? "UntilIftar" : "UntilSaharEnd");
        }

        public static string HijriDate(DateTime date, int offset)
        {
            var hijri = Hijri.From(date, offset);
            return L.F("HijriDate", hijri.Day, L.HijriMonth(hijri.Month), hijri.Year);
        }
    }
}
