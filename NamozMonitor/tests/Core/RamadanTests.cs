using System;
using NamozMonitor.Core.Configuration;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Core.Ramadan;
using NamozMonitor.Infrastructure.Storage;
using NamozMonitor.Localization;

namespace NamozMonitor.Tests
{
    static class RamadanTests
    {
        // 1 Ramadan 1448 according to Umm al-Qura
        static readonly DateTime First = new DateTime(2027, 2, 8);

        static PrayerScheduler Scheduler(Settings settings, DateTime date)
        {
            var scheduler = new PrayerScheduler(settings, d => 5.0);
            scheduler.Update(date);
            return scheduler;
        }

        static Fast NextAt(Settings settings, DateTime date, Func<DateTime[], DateTime> time)
        {
            var s = Scheduler(settings, date);
            return Fast.Next(settings, time(s.Today), s.Today, s.Tomorrow);
        }

        static DateTime LastDay()
        {
            var day = First;
            while (Hijri.Month(day.AddDays(1), 0) == Hijri.RamadanMonth) day = day.AddDays(1);
            return day;
        }

        [Test]
        static void HijriDateFollowsUmmAlQuraAndOffset()
        {
            Assert.Equal("1-Ramazon 1448", PrayerMessages.HijriDate(First, 0));
            // the islom.uz timetable also has 29 days: 8 February to 8 March
            Assert.Equal(new DateTime(2027, 3, 8), LastDay(), "oxirgi kun");
            Assert.Equal(First, Hijri.NextRamadanStart(new DateTime(2026, 11, 30), 0));
            Assert.Equal(First.AddDays(1), Hijri.NextRamadanStart(new DateTime(2026, 11, 30), -1), "bir kun kech");
            Assert.Equal(First.AddDays(-1), Hijri.NextRamadanStart(new DateTime(2026, 11, 30), 1), "bir kun erta");
        }

        [Test]
        static void BeforeFajrCountsDownToEndOfSahar()
        {
            var fast = NextAt(new Settings(), First, t => t[0].AddMinutes(-30));
            Assert.True(fast != null && !fast.Iftar, "saharlik kutilgan");
            Assert.Equal(fast.SaharEnd, fast.Target);
            Assert.Equal(1, fast.Day);
        }

        [Test]
        static void DuringTheDayCountsDownToIftar()
        {
            var fast = NextAt(new Settings(), First, t => t[0]);
            Assert.True(fast != null && fast.Iftar, "iftor kutilgan");
            Assert.Equal(fast.IftarTime, fast.Target);
        }

        [Test]
        static void EveningBeforeRamadanShowsFirstSahar()
        {
            var fast = NextAt(new Settings(), First.AddDays(-1), t => t[PrayerSlot.Maghrib]);
            Assert.True(fast != null && !fast.Iftar, "saharlik kutilgan");
            Assert.Equal(First, fast.Target.Date);
            Assert.Equal(1, fast.Day);
            Assert.True(NextAt(new Settings(), First.AddDays(-1), t => t[2]) == null, "arafada kunduzi ko'rinmaydi");
        }

        [Test]
        static void LastIftarEndsRamadan()
        {
            Assert.True(NextAt(new Settings(), LastDay(), t => t[2]) != null, "oxirgi kuni kunduzi");
            Assert.True(NextAt(new Settings(), LastDay(), t => t[PrayerSlot.Maghrib]) == null, "oxirgi iftordan keyin");
        }

        [Test]
        static void NothingIsShownWhenModeIsOffOrOutsideRamadan()
        {
            Assert.True(NextAt(new Settings { RamadanMode = false }, First, t => t[2]) == null, "o'chirilgan");
            Assert.True(NextAt(new Settings(), new DateTime(2026, 11, 30), t => t[2]) == null, "oddiy kun");
        }

        [Test]
        static void SaharReminderComesOnceBeforeFajr()
        {
            var s = Scheduler(new Settings { SaharRemind = 45 }, First);
            var at = s.Today[0].AddMinutes(-45);
            var due = s.TakeDue(at);
            Assert.Equal(1, due.Count);
            Assert.True(due[0].Sahar, "saharlik eslatmasi kutilgan");
            Assert.Equal("Saharlik vaqti", PrayerMessages.Title(due[0], 10));
            Assert.Equal(0, s.TakeDue(at.AddSeconds(1)).Count, "takrorlandi");
        }

        [Test]
        static void SaharReminderIsNotDuplicatedOrShownOutsideRamadan()
        {
            var same = Scheduler(new Settings { SaharRemind = 30, RemindBefore = 30 }, First);
            Assert.Equal(1, same.TakeDue(same.Today[0].AddMinutes(-30)).Count, "ikki marta");

            var ordinary = Scheduler(new Settings { SaharRemind = 45 }, new DateTime(2026, 11, 30));
            Assert.Equal(0, ordinary.TakeDue(ordinary.Today[0].AddMinutes(-45)).Count, "oddiy kun");

            var off = Scheduler(new Settings { SaharRemind = 0 }, First);
            Assert.Equal(0, off.TakeDue(off.Today[0].AddMinutes(-45)).Count, "o'chirilgan");
        }

        [Test]
        static void RamadanTitlesNameSaharAndIftar()
        {
            var s = Scheduler(new Settings { RemindBefore = 10 }, First);
            Assert.Equal("Saharlik tugashiga 10 daqiqa qoldi", PrayerMessages.Title(s.TakeDue(s.Today[0].AddMinutes(-10))[0], 10));
            Assert.Equal("Saharlik tugadi — Bomdod vaqti kirdi", PrayerMessages.Title(s.TakeDue(s.Today[0])[0], 0));
            Assert.Equal("Peshin vaqti kirdi", PrayerMessages.Title(s.TakeDue(s.Today[2])[0], 0));
            Assert.Equal("Iftorga 10 daqiqa qoldi", PrayerMessages.Title(s.TakeDue(s.Today[4].AddMinutes(-10))[0], 10));
            Assert.Equal("Iftor vaqti — Shom kirdi", PrayerMessages.Title(s.TakeDue(s.Today[4])[0], 0));

            var ordinary = Scheduler(new Settings(), new DateTime(2026, 11, 30));
            Assert.Equal("Shom vaqti kirdi", PrayerMessages.Title(ordinary.TakeDue(ordinary.Today[4])[0], 0));
        }

        [Test]
        static void RamadanTextsFollowTheLanguage()
        {
            try
            {
                L.Language = "uz-Cyrl";
                Assert.Equal("1-Рамазон 1448", PrayerMessages.HijriDate(First, 0));
                L.Language = "ru";
                Assert.Equal("1 Рамадан 1448", PrayerMessages.HijriDate(First, 0));
                var iftar = new PrayerEvent { Prayer = PrayerSlot.Maghrib, Fasting = true };
                Assert.Equal("Время ифтара — Магриб", PrayerMessages.Title(iftar, 0));
            }
            finally { L.Language = "uz"; }
        }

        [Test]
        static void RamadanSettingsSurviveSaveAndLoad()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("settings.txt");
                var store = new SettingsStore(path);
                var s = store.Settings;
                s.RamadanMode = false;
                s.SaharRemind = 90;
                s.HijriOffset = -1;
                store.Save();
                var loaded = new SettingsStore(path).Settings;
                Assert.Equal(false, loaded.RamadanMode);
                Assert.Equal(90, loaded.SaharRemind);
                Assert.Equal(-1, loaded.HijriOffset);

                System.IO.File.WriteAllText(path, "HijriOffset=500");
                Assert.Equal(Hijri.MaxOffset, new SettingsStore(path).Settings.HijriOffset, "chegara");
            }
        }
    }
}
