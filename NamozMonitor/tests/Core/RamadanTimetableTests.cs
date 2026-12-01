using System;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Localization;

namespace NamozMonitor.Tests
{
    static class RamadanTimetableTests
    {
        // Source: https://islom.uz/taqvim/hijriy/9 — Tashkent, Ramadan 1448 (retrieved 2026-11-30).
        // Order: Fajr, Sunrise, Dhuhr, Asr, Maghrib, Isha. Day 1 is 2027-02-08.
        static readonly string[] IslomUz =
        {
            "06:07 07:27 12:37 16:06 17:52 19:08",
            "06:06 07:26 12:37 16:07 17:53 19:09",
            "06:05 07:25 12:37 16:08 17:54 19:10",
            "06:04 07:24 12:37 16:10 17:55 19:11",
            "06:03 07:22 12:37 16:11 17:57 19:12",
            "06:02 07:21 12:37 16:12 17:58 19:14",
            "06:00 07:20 12:37 16:13 17:59 19:15",
            "05:59 07:19 12:37 16:14 18:00 19:16",
            "05:58 07:17 12:37 16:15 18:02 19:17",
            "05:57 07:16 12:37 16:16 18:03 19:18",
            "05:55 07:15 12:37 16:18 18:04 19:19",
            "05:54 07:13 12:37 16:19 18:05 19:20",
            "05:53 07:12 12:37 16:20 18:06 19:21",
            "05:51 07:10 12:37 16:21 18:08 19:23",
            "05:50 07:09 12:37 16:22 18:09 19:24",
            "05:49 07:07 12:36 16:23 18:10 19:25",
            "05:47 07:06 12:36 16:24 18:11 19:26",
            "05:46 07:04 12:36 16:25 18:12 19:27",
            "05:44 07:03 12:36 16:26 18:14 19:28",
            "05:43 07:01 12:36 16:27 18:15 19:29",
            "05:42 07:00 12:36 16:28 18:16 19:30",
            "05:40 06:58 12:35 16:29 18:17 19:32",
            "05:39 06:57 12:35 16:30 18:18 19:33",
            "05:37 06:55 12:35 16:31 18:19 19:34",
            "05:35 06:54 12:35 16:32 18:21 19:35",
            "05:34 06:52 12:35 16:33 18:22 19:36",
            "05:32 06:50 12:34 16:34 18:23 19:37",
            "05:31 06:49 12:34 16:35 18:24 19:38",
            "05:29 06:47 12:34 16:36 18:25 19:40"
        };

        [Test]
        static void RamadanTimesMatchIslomUzWithinOneMinute()
        {
            var city = City.Find("Toshkent");
            int saharLater = 0, iftarEarlier = 0, differing = 0;
            for (int day = 0; day < IslomUz.Length; day++)
            {
                var date = new DateTime(2027, 2, 8).AddDays(day);
                var times = PrayerCalculator.Calculate(date, city.Lat, city.Lon, 5, null);
                var official = IslomUz[day].Split(' ');
                for (int i = 0; i < 6; i++)
                {
                    double diff = (times[i].TimeOfDay - TimeSpan.Parse(official[i])).TotalMinutes;
                    Assert.True(Math.Abs(diff) <= 1, date.ToString("yyyy-MM-dd") + " " + L.Prayer(i) +
                                ": " + diff + " daqiqa farq");
                    if (diff != 0) differing++;
                    if (i == PrayerSlot.Fajr && diff > 0) saharLater++;
                    if (i == PrayerSlot.Maghrib && diff < 0) iftarEarlier++;
                }
            }
            Console.WriteLine("        farqli qiymatlar: " + differing + "/174, saharlik kechroq: " + saharLater +
                              " kun, iftor ertaroq: " + iftarEarlier + " kun");
        }
    }
}
