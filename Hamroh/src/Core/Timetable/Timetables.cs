using System;
using System.Collections.Generic;
using Hamroh.Core.Ramadan;

namespace Hamroh.Core.Timetable
{
    /// <summary>
    /// The days of a month, of Ramadan and the coming important days. Hijri dates follow the
    /// Umm al-Qura calendar with the user's adjustment, so announced dates may differ.
    /// "times" gives the prayer times of a date.
    /// </summary>
    public static class Timetables
    {
        public static ImportantDay Important(HijriDay day)
        {
            if (day.Month == 1 && day.Day == 1) return ImportantDay.HijriNewYear;
            if (day.Month == 1 && day.Day == 10) return ImportantDay.Ashura;
            if (day.Month == Hijri.RamadanMonth && day.Day == 1) return ImportantDay.RamadanStart;
            if (day.Month == 10 && day.Day == 1) return ImportantDay.EidAlFitr;
            if (day.Month == 12 && day.Day == 9) return ImportantDay.Arafah;
            if (day.Month == 12 && day.Day == 10) return ImportantDay.EidAlAdha;
            return ImportantDay.None;
        }

        public static List<TimetableDay> Month(int year, int month, int hijriOffset, Func<DateTime, DateTime[]> times)
        {
            var days = new List<TimetableDay>();
            for (int day = 1; day <= DateTime.DaysInMonth(year, month); day++)
                days.Add(Day(new DateTime(year, month, day), hijriOffset, times));
            return days;
        }

        /// <summary>The Ramadan that is under way on this date, or else the next one.</summary>
        public static List<TimetableDay> Ramadan(DateTime today, int hijriOffset, Func<DateTime, DateTime[]> times)
        {
            DateTime first = today.Date;
            if (Hijri.Month(first, hijriOffset) == Hijri.RamadanMonth)
                first = first.AddDays(1 - Hijri.Day(first, hijriOffset));
            else
                first = Hijri.NextRamadanStart(first, hijriOffset);

            var days = new List<TimetableDay>();
            for (var date = first; Hijri.Month(date, hijriOffset) == Hijri.RamadanMonth; date = date.AddDays(1))
                days.Add(Day(date, hijriOffset, times));
            return days;
        }

        /// <summary>The next important days from today on, without prayer times.</summary>
        public static List<TimetableDay> Upcoming(DateTime today, int hijriOffset, int count)
        {
            var days = new List<TimetableDay>();
            for (var date = today.Date; days.Count < count; date = date.AddDays(1))
            {
                var day = Day(date, hijriOffset, null);
                if (day.Important != ImportantDay.None) days.Add(day);
            }
            return days;
        }

        static TimetableDay Day(DateTime date, int hijriOffset, Func<DateTime, DateTime[]> times)
        {
            var hijri = Hijri.From(date, hijriOffset);
            return new TimetableDay
            {
                Date = date,
                Hijri = hijri,
                Important = Important(hijri),
                Times = times == null ? null : times(date)
            };
        }
    }
}
