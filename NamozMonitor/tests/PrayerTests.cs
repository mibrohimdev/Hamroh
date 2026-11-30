using System;

namespace NamozMonitor.Tests
{
    static class PrayerTests
    {
        // Source: https://islom.uz/taqvim/oylik — Tashkent, November 2026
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
        static void MatchesIslomUzMonthlyPage()
        {
            var city = City.Find("Toshkent");
            foreach (var row in IslomUz)
            {
                var date = DateTime.Parse(row[0]);
                var times = PrayerCalculator.Calculate(date, city.Lat, city.Lon, 5, null);
                for (int i = 0; i < 6; i++)
                {
                    double diff = Math.Abs((times[i].TimeOfDay - TimeSpan.Parse(row[i + 1])).TotalMinutes);
                    Assert.True(diff == 0,row[0] + " " + PrayerCalculator.Names[i] + ": " + diff + " daqiqa farq");
                }
            }
        }

        // Obtained by running the islom.uz site's own calculation code (2026-11-30).
        // The last column is that library's Shafi'i Asr time; the site itself does not show it.
        static readonly string[] SiteReference =
        {
            "Toshkent 2026-01-15 06:23 07:47 12:32 15:37 17:22 18:42 14:59",
            "Toshkent 2026-03-21 05:06 06:25 12:30 16:48 18:40 19:55 15:57",
            "Toshkent 2026-06-21 03:04 04:50 12:25 17:40 20:04 21:46 16:26",
            "Toshkent 2026-09-23 04:52 06:11 12:15 16:31 18:23 19:38 15:40",
            "Toshkent 2026-11-30 06:04 07:28 12:12 15:14 16:59 18:19 14:36",
            "Toshkent 2027-12-22 06:20 07:46 12:21 15:16 17:01 18:23 14:40",
            "Toshkent 2028-02-29 05:40 06:59 12:35 16:29 18:17 19:31 15:43",
            "Andijon 2026-01-15 06:10 07:33 12:20 15:27 17:11 18:31 14:49",
            "Andijon 2026-03-21 04:55 06:13 12:18 16:36 18:28 19:42 15:44",
            "Andijon 2026-06-21 02:55 04:39 12:12 17:27 19:50 21:30 16:13",
            "Andijon 2026-09-23 04:41 05:59 12:03 16:19 18:11 19:25 15:28",
            "Andijon 2026-11-30 05:50 07:14 11:59 15:03 16:48 18:08 14:25",
            "Andijon 2027-12-22 06:06 07:32 12:09 15:06 16:50 18:12 14:29",
            "Andijon 2028-02-29 05:28 06:46 12:23 16:18 18:05 19:19 15:31",
            "Nukus 2026-01-15 07:03 08:29 13:11 16:12 17:58 19:19 15:35",
            "Nukus 2026-03-21 05:43 07:04 13:09 17:26 19:19 20:35 16:35",
            "Nukus 2026-06-21 03:34 05:24 13:03 18:21 20:46 22:33 17:07",
            "Nukus 2026-09-23 05:29 06:50 12:54 17:09 19:02 20:18 16:17",
            "Nukus 2026-11-30 06:44 08:10 12:50 15:48 17:34 18:56 15:11",
            "Nukus 2027-12-22 07:00 08:28 13:00 15:50 17:36 19:00 15:14",
            "Nukus 2028-02-29 06:18 07:38 13:14 17:06 18:54 20:10 16:20",
            "Termiz 2026-01-15 06:25 07:44 12:40 15:58 17:41 18:56 15:18",
            "Termiz 2026-03-21 05:19 06:33 12:38 16:58 18:47 19:58 16:06",
            "Termiz 2026-06-21 03:36 05:11 12:33 17:40 19:58 21:29 16:25",
            "Termiz 2026-09-23 05:05 06:19 12:23 16:41 18:31 19:41 15:49",
            "Termiz 2026-11-30 06:06 07:25 12:19 15:34 17:18 18:33 14:55",
            "Termiz 2027-12-22 06:21 07:41 12:29 15:38 17:21 18:38 14:59",
            "Termiz 2028-02-29 05:49 07:03 12:43 16:42 18:28 19:38 15:55"
        };

        [Test]
        static void MatchesIslomUzCodeExactly()
        {
            foreach (var line in SiteReference)
            {
                var row = line.Split(' ');
                var city = City.Find(row[0]);
                var date = DateTime.Parse(row[1]);
                var hanafi = PrayerCalculator.Calculate(date, city.Lat, city.Lon, 5, null);
                var shafi = PrayerCalculator.Calculate(date, city.Lat, city.Lon, 5, null, true);
                for (int i = 0; i < 6; i++)
                {
                    string what = row[0] + " " + row[1] + " " + PrayerCalculator.Names[i];
                    Assert.Equal(row[i + 2], hanafi[i].ToString("HH:mm"), what);
                    Assert.Equal(i == 3 ? row[8] : row[i + 2], shafi[i].ToString("HH:mm"), what + " (Shofeiy)");
                }
            }
        }

        [Test]
        static void MadhabSettingChangesScheduledAsr()
        {
            var settings = new Settings();
            var scheduler = Scheduler(settings);
            scheduler.Update(Date);
            var hanafi = scheduler.Today[3];
            settings.Shafi = true;
            scheduler.Invalidate();
            scheduler.Update(Date);
            Assert.True(scheduler.Today[3] < hanafi, "Shofeiyda Asr ertaroq kiradi");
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
        static void LateReminderShowsRealMinutesLeft()
        {
            Assert.Equal(10, PrayerScheduler.MinutesLeft(At(15, 0), At(14, 50)), "vaqtida");
            Assert.Equal(10, PrayerScheduler.MinutesLeft(At(15, 0), At(14, 50, 1)), "bir soniya keyin");
            Assert.Equal(9, PrayerScheduler.MinutesLeft(At(15, 0), At(14, 51, 30)), "kechikkan");
        }

        [Test]
        static void ToastXmlIsValidAndKeepsText()
        {
            var xml = new System.Xml.XmlDocument();
            xml.LoadXml(Notifier.BuildXml("Bo'sh <&>", "\"Shom\" · 17:00"));
            var texts = xml.GetElementsByTagName("text");
            Assert.Equal("Bo'sh <&>", texts[0].InnerText);
            Assert.Equal("\"Shom\" · 17:00", texts[1].InnerText);
        }

        [Test]
        static void ToastIsSilentBecauseTheAppPlaysItsOwnSound()
        {
            var xml = new System.Xml.XmlDocument();
            xml.LoadXml(Notifier.BuildXml("a", "b"));
            var audio = (System.Xml.XmlElement)xml.GetElementsByTagName("audio")[0];
            Assert.Equal("true", audio.GetAttribute("silent"));
        }

        [Test]
        static void ChimeIsAPlayableWav()
        {
            using (var player = new System.Media.SoundPlayer(new System.IO.MemoryStream(Chime.BuildWav())))
                player.Load();  // throws if the WAV is malformed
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
