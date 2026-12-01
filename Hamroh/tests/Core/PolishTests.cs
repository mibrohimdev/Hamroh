using System;
using System.IO;
using Hamroh.Core.Network;
using Hamroh.Core.Prayers;
using Hamroh.Core.Reminders;
using Hamroh.Infrastructure.Network;
using Hamroh.Infrastructure.Storage;

namespace Hamroh.Tests
{
    static class PolishTests
    {
        static DateTime[] Times(DateTime date)
        {
            var times = new DateTime[PrayerSlot.Count];
            for (int i = 0; i < times.Length; i++) times[i] = date.Date.AddHours(6 + 3 * i);
            return times;
        }

        static Reminder Daily(string title, int hour)
        {
            return new Reminder
            {
                Title = title, Repeat = Repeat.Daily, Date = new DateTime(2026, 12, 1), Time = TimeSpan.FromHours(hour)
            };
        }

        [Test]
        static void AgendaHasUnfinishedAndLaterTodayEarliestFirst()
        {
            var planner = new Planner();
            var added = new DateTime(2026, 12, 1, 7, 0, 0);
            planner.Put(Daily("kech", 20), added);
            planner.Put(Daily("ertalab", 9), added);
            var done = Daily("bajarilgan", 10);
            planner.Put(done, added);
            planner.Complete(done, added);

            var agenda = planner.Agenda(new DateTime(2026, 12, 1, 12, 0, 0), Times);
            Assert.Equal(2, agenda.Count);
            Assert.Equal("ertalab", agenda[0].Reminder.Title);
            Assert.True(agenda[0].Missed, "bajarilmagan");
            Assert.Equal("kech", agenda[1].Reminder.Title);
            Assert.True(!agenda[1].Missed, "kelgusi");
        }

        [Test]
        static void TrustedProgramsAreSaved()
        {
            using (var temp = new TempFolder())
            {
                var programs = new TrustedPrograms();
                var file = new TrustedProgramsFile(temp.File("trusted.txt"));
                file.Load(programs);
                programs.Toggle(@"C:\Apps\a.exe");
                programs.Toggle(@"C:\Apps\b.exe");
                programs.Toggle(@"c:\apps\B.EXE");
                file.Save(programs);

                var loaded = new TrustedPrograms();
                new TrustedProgramsFile(temp.File("trusted.txt")).Load(loaded);
                Assert.True(loaded.Contains(@"C:\APPS\A.EXE"), "a");
                Assert.True(!loaded.Contains(@"C:\Apps\b.exe"), "b");
                Assert.True(!loaded.Contains("") && !loaded.Contains(null), "bo'sh");
            }
        }

        [Test]
        static void BlockDatesAreReadFromRuleDescriptions()
        {
            Assert.Equal(new DateTime(2026, 12, 1, 11, 30, 0),
                WindowsFirewall.AddedAt("Added by Hamroh on 2026-12-01 11:30"));
            Assert.Equal(DateTime.MinValue, WindowsFirewall.AddedAt("boshqa matn"));
            Assert.Equal(DateTime.MinValue, WindowsFirewall.AddedAt(null));
        }
    }
}
