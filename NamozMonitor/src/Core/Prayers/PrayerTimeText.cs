using System;

namespace NamozMonitor.Core.Prayers
{
    /// <summary>Remaining time, independent of the language.</summary>
    public static class PrayerTimeText
    {
        /// <summary>Actual minutes left (rounded up), even if the reminder is late.</summary>
        public static int MinutesLeft(DateTime at, DateTime now)
        {
            return (int)Math.Ceiling((at - now).TotalMinutes);
        }

        public static string Countdown(TimeSpan span, bool seconds)
        {
            // The minute display is rounded up, otherwise "0:00" appears too early
            if (!seconds)
            {
                int total = (int)Math.Ceiling(span.TotalMinutes);
                return (total / 60) + ":" + (total % 60).ToString("00");
            }
            return (int)span.TotalHours + ":" + span.Minutes.ToString("00") + ":" + span.Seconds.ToString("00");
        }
    }
}
