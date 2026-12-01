using System;
using Hamroh.Core.Configuration;
using Hamroh.Core.Prayers;
using Hamroh.Core.Timetable;

namespace Hamroh.Tests
{
    static class TimetableTests
    {
        static Func<DateTime, DateTime[]> Times(Settings settings)
        {
            return new PrayerScheduler(settings, d => 5.0).TimesFor;
        }

        [Test]
        static void MonthHasEveryDayWithItsTimes()
        {
            var days = Timetables.Month(2028, 2, 0, Times(new Settings()));
            Assert.Equal(29, days.Count);
            Assert.Equal(new DateTime(2028, 2, 29), days[28].Date);
            foreach (var day in days)
                Assert.True(day.Times.Length == PrayerSlot.Count && day.Times[0].Date == day.Date, day.Date.ToString("dd.MM"));
        }

        /// <summary>The same dates and Tashkent times that islom.uz lists for Ramadan 1448.</summary>
        [Test]
        static void RamadanTableCoversTheWholeMonth()
        {
            var times = Times(new Settings());
            var before = Timetables.Ramadan(new DateTime(2026, 12, 1), 0, times);
            Assert.Equal(new DateTime(2027, 2, 8), before[0].Date);
            Assert.Equal(29, before.Count);
            Assert.Equal("06:07", before[0].Times[PrayerSlot.Fajr].ToString("HH:mm"));
            Assert.Equal("17:52", before[0].Times[PrayerSlot.Maghrib].ToString("HH:mm"));

            // During Ramadan the table still starts on its first day
            var during = Timetables.Ramadan(new DateTime(2027, 2, 20), 0, times);
            Assert.Equal(before[0].Date, during[0].Date);
            Assert.Equal(before.Count, during.Count);

            // A one day adjustment moves the start
            Assert.Equal(new DateTime(2027, 2, 7), Timetables.Ramadan(new DateTime(2026, 12, 1), 1, times)[0].Date);

            // The day after it ends, the next year's is shown
            Assert.Equal(1449, Timetables.Ramadan(during[during.Count - 1].Date.AddDays(1), 0, times)[0].Hijri.Year);
        }

        [Test]
        static void ImportantDaysComeInOrder()
        {
            var days = Timetables.Upcoming(new DateTime(2027, 2, 8), 0, 4);
            Assert.Equal(ImportantDay.RamadanStart, days[0].Important);
            Assert.Equal(new DateTime(2027, 2, 8), days[0].Date);
            Assert.Equal(ImportantDay.EidAlFitr, days[1].Important);
            Assert.Equal(ImportantDay.Arafah, days[2].Important);
            Assert.Equal(ImportantDay.EidAlAdha, days[3].Important);
            Assert.Equal(days[2].Date.AddDays(1), days[3].Date);
        }
    }
}
