using System;

namespace NamozMonitor.Core.Prayers
{
    /// <summary>Which prayer time it is now and when the next one begins.</summary>
    public sealed class PrayerStatus
    {
        public int Current;      // -1: not an obligatory prayer time now (between Sunrise and Dhuhr)
        public int Next;
        public DateTime NextTime;
        public double Progress;  // elapsed share of the current interval, 0..1

        public static PrayerStatus Get(DateTime now, DateTime[] yesterday, DateTime[] today, DateTime[] tomorrow)
        {
            var s = new PrayerStatus();
            DateTime start;
            int next = -1;
            for (int i = 0; i < today.Length; i++)
                if (now < today[i]) { next = i; break; }

            if (next == PrayerSlot.Fajr)
            {
                s.Current = PrayerSlot.Isha;
                s.Next = PrayerSlot.Fajr;
                s.NextTime = today[PrayerSlot.Fajr];
                start = yesterday[PrayerSlot.Isha];
            }
            else if (next < 0)
            {
                s.Current = PrayerSlot.Isha;
                s.Next = PrayerSlot.Fajr;
                s.NextTime = tomorrow[PrayerSlot.Fajr];
                start = today[PrayerSlot.Isha];
            }
            else
            {
                s.Current = next - 1 == PrayerSlot.Sunrise ? -1 : next - 1;
                s.Next = next;
                s.NextTime = today[next];
                start = today[next - 1];
            }
            double total = (s.NextTime - start).TotalSeconds;
            s.Progress = total > 0 ? Math.Max(0, Math.Min(1, (now - start).TotalSeconds / total)) : 0;
            return s;
        }
    }
}
