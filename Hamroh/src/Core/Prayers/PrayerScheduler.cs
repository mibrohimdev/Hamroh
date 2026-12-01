using System;
using System.Collections.Generic;
using Hamroh.Core.Configuration;
using Hamroh.Core.Ramadan;

namespace Hamroh.Core.Prayers
{
    /// <summary>
    /// Holds the daily times and reports which reminder is due.
    /// Does not depend on the UI, so it can be tested.
    /// </summary>
    public sealed class PrayerScheduler
    {
        // Prevents a flood of old reminders after the computer wakes from sleep
        static readonly TimeSpan Window = TimeSpan.FromMinutes(2);

        readonly Settings settings;
        readonly Func<DateTime, double> utcOffset;
        readonly HashSet<string> fired = new HashSet<string>();
        DateTime calculatedFor = DateTime.MinValue;

        public DateTime[] Yesterday { get; private set; }
        public DateTime[] Today { get; private set; }
        public DateTime[] Tomorrow { get; private set; }

        public PrayerScheduler(Settings settings)
            : this(settings, date => TimeZoneInfo.Local.GetUtcOffset(date).TotalHours)
        {
        }

        public PrayerScheduler(Settings settings, Func<DateTime, double> utcOffset)
        {
            this.settings = settings;
            this.utcOffset = utcOffset;
        }

        /// <summary>Called when a setting or the system time changes.</summary>
        public void Invalidate()
        {
            calculatedFor = DateTime.MinValue;
        }

        public void Update(DateTime now)
        {
            if (calculatedFor == now.Date) return;
            var city = City.Find(settings.City);
            Yesterday = Day(now.Date.AddDays(-1), city);
            Today = Day(now.Date, city);
            Tomorrow = Day(now.Date.AddDays(1), city);
            calculatedFor = now.Date;
        }

        /// <summary>The times of any date, with the current settings.</summary>
        public DateTime[] TimesFor(DateTime date)
        {
            return Day(date.Date, City.Find(settings.City));
        }

        DateTime[] Day(DateTime date, City city)
        {
            return PrayerCalculator.Calculate(date, city.Lat, city.Lon, utcOffset(date.AddHours(12)), settings.Offsets,
                settings.Shafi);
        }

        public PrayerStatus Status(DateTime now)
        {
            Update(now);
            return PrayerStatus.Get(now, Yesterday, Today, Tomorrow);
        }

        /// <summary>Each event is returned only once.</summary>
        public List<PrayerEvent> TakeDue(DateTime now)
        {
            Update(now);
            var due = new List<PrayerEvent>();
            bool fasting = Fast.IsFastingDay(settings, now);
            // No second reminder if the regular one fires in the same minute
            if (fasting && settings.SaharRemind > 0 && settings.SaharRemind != settings.RemindBefore)
            {
                var fajr = Today[PrayerSlot.Fajr];
                if (Take(now, fajr.AddMinutes(-settings.SaharRemind), "sahar"))
                    due.Add(new PrayerEvent { Prayer = PrayerSlot.Fajr, Time = fajr, Reminder = true, Sahar = true, Fasting = true });
            }
            for (int i = 0; i < Today.Length; i++)
            {
                if (i == PrayerSlot.Sunrise) continue;
                if (Take(now, Today[i], "at" + i))
                    due.Add(new PrayerEvent { Prayer = i, Time = Today[i], Fasting = fasting });
                if (settings.RemindBefore > 0 && Take(now, Today[i].AddMinutes(-settings.RemindBefore), "pre" + i))
                    due.Add(new PrayerEvent { Prayer = i, Time = Today[i], Reminder = true, Fasting = fasting });
            }
            return due;
        }

        bool Take(DateTime now, DateTime at, string key)
        {
            if (now < at || now >= at + Window) return false;
            return fired.Add(at.ToString("yyyyMMddHHmm") + key);
        }
    }
}
