using System;
using System.IO;
using Hamroh.Core.Configuration;
using Hamroh.Core.Prayers;
using Hamroh.Infrastructure.Audio;
using Hamroh.Infrastructure.Storage;

namespace Hamroh.Tests
{
    static class StorageTests
    {
        [Test]
        static void DataLimitSettingsSurviveSaveAndLoad()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("settings.txt");
                var store = new SettingsStore(path);
                store.Settings.LimitGb = 37.5;
                store.Settings.LimitStartDay = 15;
                store.Settings.LimitAlerts = false;
                store.Settings.LimitAlertCycle = "2026-11-15";
                store.Settings.LimitAlertLevel = 80;
                store.Save();

                var loaded = new SettingsStore(path).Settings;
                Assert.Equal(37.5, loaded.LimitGb);
                Assert.Equal(15, loaded.LimitStartDay);
                Assert.Equal(false, loaded.LimitAlerts);
                Assert.Equal("2026-11-15", loaded.LimitAlertCycle);
                Assert.Equal(80, loaded.LimitAlertLevel);

                File.WriteAllText(path, "LimitGb=abc\nLimitStartDay=99");
                var broken = new SettingsStore(path).Settings;
                Assert.Equal(0.0, broken.LimitGb);
                Assert.Equal(31, broken.LimitStartDay);
            }
        }

        [Test]
        static void FormerAppFilesAreCopiedOnceAndKept()
        {
            using (var temp = new TempFolder())
            {
                string old = temp.File("old"), current = temp.File("new");
                Directory.CreateDirectory(old);
                File.WriteAllText(Path.Combine(old, "settings.txt"), "old settings");
                File.WriteAllText(Path.Combine(old, "traffic.txt"), "old traffic");
                Directory.CreateDirectory(current);
                File.WriteAllText(Path.Combine(current, "traffic.txt"), "new traffic");

                LegacyData.Import(old, current);

                Assert.Equal("old settings", File.ReadAllText(Path.Combine(current, "settings.txt")));
                Assert.Equal("new traffic", File.ReadAllText(Path.Combine(current, "traffic.txt")));
                Assert.Equal("old settings", File.ReadAllText(Path.Combine(old, "settings.txt")));

                // Without an old folder nothing is created and nothing fails
                LegacyData.Import(temp.File("missing"), temp.File("empty"));
                Assert.True(!Directory.Exists(temp.File("empty")), "bo'sh papka yaratildi");
            }
        }

        [Test]
        static void SettingsSurviveSaveAndLoad()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("settings.txt");
                var store = new SettingsStore(path);
                var s = store.Settings;
                s.City = "Farg'ona";
                s.Shafi = true;
                s.RemindBefore = 15;
                s.Sound = false;
                s.AzanFile = @"C:\Azon\a=b.mp3";
                s.FajrSilent = true;
                s.AzanVolume = 85;
                s.Offsets[3] = -2;
                store.Save();

                var loaded = new SettingsStore(path).Settings;
                Assert.Equal("Farg'ona", loaded.City);
                Assert.Equal(true, loaded.Shafi);
                Assert.Equal(15, loaded.RemindBefore);
                Assert.Equal(false, loaded.Sound);
                Assert.Equal(@"C:\Azon\a=b.mp3", loaded.AzanFile);
                Assert.Equal(true, loaded.FajrSilent);
                Assert.Equal(85, loaded.AzanVolume);
                Assert.Equal(-2, loaded.Offsets[3]);
                Assert.True(!File.Exists(path + ".tmp"), "vaqtinchalik fayl qolib ketdi");
            }
        }

        [Test]
        static void MissingAndBrokenSettingsGiveDefaults()
        {
            using (var temp = new TempFolder())
            {
                Assert.Equal("Toshkent", new SettingsStore(temp.File("yoq.txt")).Settings.City);
                File.WriteAllText(temp.File("broken.txt"), "buzuq qator\n\0\0\0\nOffsets=a,b");
                var s = new SettingsStore(temp.File("broken.txt")).Settings;
                Assert.Equal("Toshkent", s.City);
                Assert.Equal(10, s.RemindBefore);

                File.WriteAllText(temp.File("volume.txt"), "AzanVolume=abc");
                Assert.Equal(50, new SettingsStore(temp.File("volume.txt")).Settings.AzanVolume);
                File.WriteAllText(temp.File("volume.txt"), "AzanVolume=250");
                Assert.Equal(100, new SettingsStore(temp.File("volume.txt")).Settings.AzanVolume);
            }
        }

        [Test]
        static void SafeFileReplacesExistingContent()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File(@"ichki\fayl.txt");
                SafeFile.WriteAllText(path, "birinchi uzun matn");
                SafeFile.WriteAllText(path, "ikkinchi");
                Assert.Equal("ikkinchi", File.ReadAllText(path));
            }
        }

        [Test]
        static void FailedWriteKeepsOldFile()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("fayl.txt");
                SafeFile.WriteAllText(path, "eski");
                // The temporary file is locked: it stops before writing starts
                using (new FileStream(path + ".tmp", FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    bool failed = false;
                    try { SafeFile.WriteAllText(path, "yangi"); }
                    catch (IOException) { failed = true; }
                    Assert.True(failed, "xato kutilgan edi");
                }
                Assert.Equal("eski", File.ReadAllText(path));
            }
        }

        [Test]
        static void TrafficIsSummedByDayAndMonthAndPersisted()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("traffic.txt");
                var today = DateTime.Today;
                var firstOfMonth = new DateTime(today.Year, today.Month, 1);
                var log = new TrafficLog(path);
                log.Add(firstOfMonth.AddDays(-1), 9, 9);
                log.Add(firstOfMonth, 1000, 100);
                log.Add(firstOfMonth.AddHours(5), 2000, 200);
                log.Save();

                var loaded = new TrafficLog(path);
                Assert.Equal(3000L, loaded.Day(firstOfMonth).Down);
                Assert.Equal(300L, loaded.Month(firstOfMonth).Up);
                Assert.Equal(9L, loaded.Day(firstOfMonth.AddDays(-1)).Down);
            }
        }

        [Test]
        static void TrafficIgnoresBrokenLines()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("traffic.txt");
                File.WriteAllText(path, "axlat\n2026-11-30;x;1\n2026-11-30;5;6\n");
                Assert.Equal(5L, new TrafficLog(path).Day(new DateTime(2026, 11, 30)).Down);
            }
        }

        [Test]
        static void AzanFileFollowsSettings()
        {
            using (var temp = new TempFolder())
            {
                string general = temp.File("azon.mp3"), fajr = temp.File("bomdod.mp3");
                File.WriteAllText(general, "");
                File.WriteAllText(fajr, "");
                var s = new Settings();
                Assert.Equal<string>(null, AzanPlayer.FileFor(s, 3), "fayl tanlanmagan");
                s.AzanFile = general;
                Assert.Equal(general, AzanPlayer.FileFor(s, 0));
                Assert.Equal<string>(null, AzanPlayer.FileFor(s, PrayerSlot.Sunrise));
                s.FajrAzanFile = fajr;
                Assert.Equal(fajr, AzanPlayer.FileFor(s, 0));
                Assert.Equal(general, AzanPlayer.FileFor(s, 3));
                s.FajrSilent = true;
                Assert.Equal<string>(null, AzanPlayer.FileFor(s, 0));
                s.Azan = false;
                Assert.Equal<string>(null, AzanPlayer.FileFor(s, 3));
            }
        }
    }
}
