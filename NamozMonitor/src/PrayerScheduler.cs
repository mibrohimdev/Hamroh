using System;
using System.Collections.Generic;

namespace NamozMonitor
{
    public struct PrayerEvent
    {
        public int Prayer;
        public DateTime Time;   // namoz vaqti
        public bool Reminder;   // true: oldindan eslatma, false: vaqt kirdi
    }

    /// <summary>
    /// Kunlik vaqtlarni saqlaydi va qaysi eslatma vaqti kelganini aytadi.
    /// UI'ga bog'liq emas, shuning uchun testlanadi.
    /// </summary>
    public sealed class PrayerScheduler
    {
        // Kompyuter uyqudan uyg'onsa eski eslatmalar yog'ilib ketmasligi uchun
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

        /// <summary>Sozlama yoki tizim vaqti o'zgarganda chaqiriladi.</summary>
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

        DateTime[] Day(DateTime date, City city)
        {
            return PrayerCalculator.Calculate(date, city.Lat, city.Lon, utcOffset(date.AddHours(12)), settings.Offsets);
        }

        public PrayerStatus Status(DateTime now)
        {
            Update(now);
            return PrayerStatus.Get(now, Yesterday, Today, Tomorrow);
        }

        /// <summary>Har bir hodisa faqat bir marta qaytariladi.</summary>
        public List<PrayerEvent> TakeDue(DateTime now)
        {
            Update(now);
            var due = new List<PrayerEvent>();
            for (int i = 0; i < Today.Length; i++)
            {
                if (i == PrayerCalculator.Sunrise) continue;
                if (Take(now, Today[i], "at" + i))
                    due.Add(new PrayerEvent { Prayer = i, Time = Today[i] });
                if (settings.RemindBefore > 0 && Take(now, Today[i].AddMinutes(-settings.RemindBefore), "pre" + i))
                    due.Add(new PrayerEvent { Prayer = i, Time = Today[i], Reminder = true });
            }
            return due;
        }

        bool Take(DateTime now, DateTime at, string key)
        {
            if (now < at || now >= at + Window) return false;
            return fired.Add(at.ToString("yyyyMMddHHmm") + key);
        }

        public static string Countdown(TimeSpan span, bool seconds)
        {
            // Daqiqali ko'rinishda yuqoriga yaxlitlanadi, aks holda "0:00" erta chiqadi
            if (!seconds)
            {
                int total = (int)Math.Ceiling(span.TotalMinutes);
                return (total / 60) + ":" + (total % 60).ToString("00");
            }
            return (int)span.TotalHours + ":" + span.Minutes.ToString("00") + ":" + span.Seconds.ToString("00");
        }
    }
}
