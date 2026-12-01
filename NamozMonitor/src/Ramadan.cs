using System;
using System.Globalization;

namespace NamozMonitor
{
    /// <summary>
    /// Hijri date based on the Umm al-Qura calendar. The start of a month in Uzbekistan
    /// may differ from it, so the user can adjust the date by whole days.
    /// </summary>
    public static class Hijri
    {
        public const int MaxOffset = 2;
        public const int RamadanMonth = 9;

        static readonly UmAlQuraCalendar Calendar = new UmAlQuraCalendar();

        static readonly string[] Months =
        {
            "Muharram", "Safar", "Rabiul avval", "Rabiul oxir", "Jumadul avval", "Jumadul oxir",
            "Rajab", "Sha'bon", "Ramazon", "Shavvol", "Zulqa'da", "Zulhijja"
        };

        public static int Month(DateTime date, int offset)
        {
            return Calendar.GetMonth(date.Date.AddDays(offset));
        }

        public static int Day(DateTime date, int offset)
        {
            return Calendar.GetDayOfMonth(date.Date.AddDays(offset));
        }

        public static string Format(DateTime date, int offset)
        {
            var shifted = date.Date.AddDays(offset);
            return Calendar.GetDayOfMonth(shifted) + "-" + Months[Calendar.GetMonth(shifted) - 1] + " " +
                   Calendar.GetYear(shifted);
        }

        /// <summary>The nearest 1 Ramadan on or after this date (Gregorian).</summary>
        public static DateTime NextRamadanStart(DateTime from, int offset)
        {
            var date = from.Date;
            while (Month(date, offset) != RamadanMonth || Day(date, offset) != 1) date = date.AddDays(1);
            return date;
        }
    }

    /// <summary>The next boundary of the fast: end of sahar or iftar.</summary>
    public sealed class Fast
    {
        public bool Iftar;       // false: waiting for sahar to end
        public DateTime Target;
        public DateTime SaharEnd, IftarTime;   // for the fasting day being shown
        public int Day;          // day of Ramadan

        public string Label { get { return Iftar ? "Iftorgacha" : "Saharlik tugashiga"; } }

        public static bool IsFastingDay(Settings settings, DateTime date)
        {
            return settings.RamadanMode && Hijri.Month(date, settings.HijriOffset) == Hijri.RamadanMonth;
        }

        /// <summary>Null when there is nothing to show.</summary>
        public static Fast Next(Settings settings, DateTime now, DateTime[] today, DateTime[] tomorrow)
        {
            if (IsFastingDay(settings, now) && now < today[PrayerCalculator.Maghrib])
                return For(settings, today, now >= today[PrayerCalculator.Fajr]);
            // After Maghrib: show sahar if tomorrow is a fasting day (including the eve of 1 Ramadan)
            if (now >= today[PrayerCalculator.Maghrib] && IsFastingDay(settings, now.AddDays(1)))
                return For(settings, tomorrow, false);
            return null;
        }

        static Fast For(Settings settings, DateTime[] times, bool iftar)
        {
            DateTime sahar = times[PrayerCalculator.Fajr], maghrib = times[PrayerCalculator.Maghrib];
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
