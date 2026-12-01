using System;
using NamozMonitor.Core.Configuration;
using NamozMonitor.Core.Prayers;

namespace NamozMonitor.Core.Ramadan
{
    /// <summary>The next boundary of the fast: end of sahar or iftar.</summary>
    public sealed class Fast
    {
        public bool Iftar;       // false: waiting for sahar to end
        public DateTime Target;
        public DateTime SaharEnd, IftarTime;   // for the fasting day being shown
        public int Day;          // day of Ramadan

        public static bool IsFastingDay(Settings settings, DateTime date)
        {
            return settings.RamadanMode && Hijri.Month(date, settings.HijriOffset) == Hijri.RamadanMonth;
        }

        /// <summary>Null when there is nothing to show.</summary>
        public static Fast Next(Settings settings, DateTime now, DateTime[] today, DateTime[] tomorrow)
        {
            if (IsFastingDay(settings, now) && now < today[PrayerSlot.Maghrib])
                return For(settings, today, now >= today[PrayerSlot.Fajr]);
            // After Maghrib: show sahar if tomorrow is a fasting day (including the eve of 1 Ramadan)
            if (now >= today[PrayerSlot.Maghrib] && IsFastingDay(settings, now.AddDays(1)))
                return For(settings, tomorrow, false);
            return null;
        }

        static Fast For(Settings settings, DateTime[] times, bool iftar)
        {
            DateTime sahar = times[PrayerSlot.Fajr], maghrib = times[PrayerSlot.Maghrib];
            return new Fast
            {
                Iftar = iftar,
                Target = iftar ? maghrib : sahar,
                SaharEnd = sahar,
                IftarTime = maghrib,
                Day = Hijri.Day(sahar, settings.HijriOffset)
            };
        }
    }
}
