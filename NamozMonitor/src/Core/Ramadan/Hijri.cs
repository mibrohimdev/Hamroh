using System;
using System.Globalization;

namespace NamozMonitor.Core.Ramadan
{
    public struct HijriDay
    {
        public int Year, Month, Day;
    }

    /// <summary>
    /// Hijri date based on the Umm al-Qura calendar. The start of a month in Uzbekistan
    /// may differ from it, so the user can adjust the date by whole days.
    /// </summary>
    public static class Hijri
    {
        public const int MaxOffset = 2;
        public const int RamadanMonth = 9;

        static readonly UmAlQuraCalendar Calendar = new UmAlQuraCalendar();

        public static HijriDay From(DateTime date, int offset)
        {
            var shifted = date.Date.AddDays(offset);
            return new HijriDay
            {
                Year = Calendar.GetYear(shifted),
                Month = Calendar.GetMonth(shifted),
                Day = Calendar.GetDayOfMonth(shifted)
            };
        }

        public static int Month(DateTime date, int offset)
        {
            return From(date, offset).Month;
        }

        public static int Day(DateTime date, int offset)
        {
            return From(date, offset).Day;
        }

        /// <summary>The nearest 1 Ramadan on or after this date (Gregorian).</summary>
        public static DateTime NextRamadanStart(DateTime from, int offset)
        {
            var date = from.Date;
            while (Month(date, offset) != RamadanMonth || Day(date, offset) != 1) date = date.AddDays(1);
            return date;
        }
    }
}
