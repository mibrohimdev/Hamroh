using System;

namespace NamozMonitor.Tests
{
    static class PrayerTests
    {
        // Manba: https://islom.uz/taqvim/oylik — Toshkent, 2026-yil noyabr
        static readonly string[][] IslomUz =
        {
            new[] { "2026-11-01", "05:34", "06:54", "12:07", "15:37", "17:23", "18:39" },
            new[] { "2026-11-08", "05:41", "07:02", "12:07", "15:29", "17:15", "18:32" },
            new[] { "2026-11-15", "05:49", "07:11", "12:08", "15:22", "17:08", "18:26" },
            new[] { "2026-11-22", "05:56", "07:19", "12:09", "15:17", "17:03", "18:22" },
            new[] { "2026-11-30", "06:04", "07:28", "12:12", "15:14", "16:59", "18:19" }
        };

        static readonly DateTime Date = new DateTime(2026, 11, 30);

        static PrayerScheduler Scheduler(Settings settings)
        {
            return new PrayerScheduler(settings, d => 5.0);
        }

        static DateTime At(int hour, int minute, int second = 0)
        {
            return Date.AddHours(hour).AddMinutes(minute).AddSeconds(second);
        }

        [Test]
        static void MatchesIslomUzWithinOneMinute()
        {
            var city = City.Find("Toshkent");
            foreach (var row in IslomUz)
            {
                var date = DateTime.Parse(row[0]);
                var times = PrayerCalculator.Calculate(date, city.Lat, city.Lon, 5, null);
                for (int i = 0; i < 6; i++)
                {
                    double diff = Math.Abs((times[i].TimeOfDay - TimeSpan.Parse(row[i + 1])).TotalMinutes);
                    Assert.True(diff <= 1, row[0] + " " + PrayerCalculator.Names[i] + ": " + diff + " daqiqa farq");
                }
            }
        }

        [Test]
        static void UserOffsetShiftsOnlyThatPrayer()
        {
            var plain = PrayerCalculator.Calculate(Date, 41.3, 69.24, 5, null);
            var shifted = PrayerCalculator.Calculate(Date, 41.3, 69.24, 5, new[] { 0, 0, 0, 3, 0, 0 });
            Assert.Equal(plain[3].AddMinutes(3), shifted[3], "Asr");
            Assert.Equal(plain[2], shifted[2], "Peshin");
        }

        [Test]
        static void AllCitiesGiveOrderedTimesAllYear()
        {
            foreach (var city in City.All)
                for (var day = new DateTime(2027, 1, 1); day.Year == 2027; day = day.AddDays(1))
                {
                    var times = PrayerCalculator.Calculate(day, city.Lat, city.Lon, 5, null);
                    for (int i = 1; i < 6; i++)
                        Assert.True(times[i] > times[i - 1], city.Name + " " + day.ToString("yyyy-MM-dd") + " tartib buzilgan");
                }
        }

        [Test]
        static void StatusBeforeFajrIsYesterdaysIsha()
        {
            var status = Scheduler(new Settings()).Status(At(3, 0));
            Assert.Equal(5, status.Current);
            Assert.Equal(0, status.Next);
        }

        [Test]
        static void StatusBetweenSunriseAndDhuhrHasNoCurrentPrayer()
        {
            var status = Scheduler(new Settings()).Status(At(9, 0));
            Assert.Equal(-1, status.Current);
            Assert.Equal(2, status.Next);
        }

        [Test]
        static void StatusAfterIshaPointsToTomorrow()
        {
            var status = Scheduler(new Settings()).Status(At(23, 0));
            Assert.Equal(5, status.Current);
            Assert.Equal(Date.AddDays(1), status.NextTime.Date);
            Assert.True(status.Progress >= 0 && status.Progress <= 1, "progress chegaradan chiqdi");
        }

        [Test]
        static void PrayerIsAnnouncedExactlyOnce()
        {
            var scheduler = Scheduler(new Settings { RemindBefore = 0 });
            scheduler.Update(Date);
            var asr = scheduler.Today[3];
            Assert.Equal(0, scheduler.TakeDue(asr.AddSeconds(-1)).Count, "erta");
            var due = scheduler.TakeDue(asr);
            Assert.Equal(1, due.Count, "vaqtida");
            Assert.Equal(3, due[0].Prayer);
            Assert.True(!due[0].Reminder, "eslatma bo'lmasligi kerak");
            Assert.Equal(0, scheduler.TakeDue(asr.AddSeconds(1)).Count, "takrorlandi");
        }

        [Test]
        static void ReminderComesBeforePrayer()
        {
            var scheduler = Scheduler(new Settings { RemindBefore = 10 });
            scheduler.Update(Date);
            var due = scheduler.TakeDue(scheduler.Today[3].AddMinutes(-10));
            Assert.Equal(1, due.Count);
            Assert.True(due[0].Reminder, "eslatma kutilgan");
        }

        [Test]
        static void OldEventsAreSkippedAfterSleep()
        {
            var scheduler = Scheduler(new Settings());
            scheduler.Update(Date);
            Assert.Equal(0, scheduler.TakeDue(scheduler.Today[3].AddMinutes(3)).Count);
        }

        [Test]
        static void SunriseIsNeverAnnounced()
        {
            var scheduler = Scheduler(new Settings { RemindBefore = 0 });
            scheduler.Update(Date);
            Assert.Equal(0, scheduler.TakeDue(scheduler.Today[PrayerCalculator.Sunrise]).Count);
        }

        [Test]
        static void SettingsChangeRecalculatesAfterInvalidate()
        {
            var settings = new Settings();
            var scheduler = Scheduler(settings);
            scheduler.Update(Date);
            var tashkent = scheduler.Today[2];
            settings.City = "Nukus";
            scheduler.Invalidate();
            scheduler.Update(Date);
            Assert.True(scheduler.Today[2] > tashkent, "g'arbdagi shaharda Peshin kechroq bo'ladi");
        }

        [Test]
        static void CountdownRoundsMinutesUp()
        {
            Assert.Equal("0:01", PrayerScheduler.Countdown(TimeSpan.FromSeconds(1), false));
            Assert.Equal("1:05", PrayerScheduler.Countdown(TimeSpan.FromMinutes(64.2), false));
            Assert.Equal("1:04:12", PrayerScheduler.Countdown(TimeSpan.FromSeconds(3852), true));
        }
    }
}
