using System;
using System.Collections.Generic;

namespace NamozMonitor
{
    public struct PrayerEvent
    {
        public int Prayer;
        public DateTime Time;   // namoz vaqti
        public bool Reminder;   // true: oldindan eslatma, false: vaqt kirdi
        public bool Sahar;      // true: wake-up reminder for sahar
        public bool Fasting;    // fasting day: texts refer to sahar and iftar

        public string Name { get { return PrayerCalculator.Names[Prayer]; } }

        bool SaharEdge { get { return Fasting && Prayer == PrayerCalculator.Fajr; } }
        bool IftarEdge { get { return Fasting && Prayer == PrayerCalculator.Maghrib; } }

        public string Title(int minutesLeft)
        {
            if (Sahar) return "Saharlik vaqti";
            if (Reminder)
            {
                if (SaharEdge) return "Saharlik tugashiga " + minutesLeft + " daqiqa qoldi";
                if (IftarEdge) return "Iftorga " + minutesLeft + " daqiqa qoldi";
                return Name + " namoziga " + minutesLeft + " daqiqa qoldi";
            }
            if (SaharEdge) return "Saharlik tugadi — " + Name + " vaqti kirdi";
            if (IftarEdge) return "Iftor vaqti — " + Name + " kirdi";
            return Name + " vaqti kirdi";
        }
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
            bool fasting = Fast.IsFastingDay(settings, now);
            // No second reminder if the regular one fires in the same minute
            if (fasting && settings.SaharRemind > 0 && settings.SaharRemind != settings.RemindBefore)
            {
                var fajr = Today[PrayerCalculator.Fajr];
                if (Take(now, fajr.AddMinutes(-settings.SaharRemind), "sahar"))
                    due.Add(new PrayerEvent { Prayer = PrayerCalculator.Fajr, Time = fajr, Reminder = true, Sahar = true, Fasting = true });
            }
            for (int i = 0; i < Today.Length; i++)
            {
                if (i == PrayerCalculator.Sunrise) continue;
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
