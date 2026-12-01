using System;
using System.Collections.Generic;
using System.IO;
using Hamroh.App;
using Hamroh.Core.Notifications;
using Hamroh.Core.Prayers;
using Hamroh.Core.Reminders;
using Hamroh.Infrastructure.Storage;

namespace Hamroh.Tests
{
    static class ReminderTests
    {
        /// <summary>Fajr at 06:00 and then every three hours: Asr is at 15:00.</summary>
        static DateTime[] Times(DateTime date)
        {
            var times = new DateTime[PrayerSlot.Count];
            for (int i = 0; i < times.Length; i++) times[i] = date.Date.AddHours(6 + 3 * i);
            return times;
        }

        static DateTime At(string text) { return DateTime.Parse(text); }

        static Reminder New(Repeat repeat, string date, string time)
        {
            return new Reminder
            {
                Title = "t", Repeat = repeat, Date = At(date), Time = TimeSpan.Parse(time), Since = At(date)
            };
        }

        static void Occurs(Reminder r, string date, bool expected)
        {
            Assert.Equal(expected, ReminderSchedule.OccursOn(r, At(date)), r.Repeat + " " + date);
        }

        [Test]
        static void RepeatsFallOnTheRightDays()
        {
            var once = New(Repeat.Once, "2026-12-01", "10:00");
            Occurs(once, "2026-12-01", true);
            Occurs(once, "2026-12-02", false);
            Occurs(New(Repeat.Daily, "2026-12-01", "10:00"), "2026-11-30", false);

            // 2026-12-07 is a Monday
            var weekly = New(Repeat.Weekly, "2026-12-01", "10:00");
            weekly.Days = Reminder.DayBit(DayOfWeek.Monday) | Reminder.DayBit(DayOfWeek.Sunday);
            Occurs(weekly, "2026-12-06", true);
            Occurs(weekly, "2026-12-07", true);
            Occurs(weekly, "2026-12-08", false);

            var monthly = New(Repeat.Monthly, "2026-12-31", "10:00");
            Occurs(monthly, "2027-02-28", true);
            Occurs(monthly, "2027-02-27", false);
            Occurs(monthly, "2027-03-31", true);

            var yearly = New(Repeat.Yearly, "2028-02-29", "10:00");
            Occurs(yearly, "2029-02-28", true);
            Occurs(yearly, "2032-02-29", true);
            Occurs(yearly, "2032-02-28", false);
        }

        [Test]
        static void PrayerRemindersFollowThePrayerAndCanCrossMidnight()
        {
            var r = New(Repeat.Daily, "2026-12-01", "00:00");
            r.Prayer = PrayerSlot.Asr;
            r.OffsetMinutes = 15;
            Assert.Equal(At("2026-12-03 15:15"), ReminderSchedule.On(r, At("2026-12-03"), Times).Due);

            // Seven hours before Fajr is 23:00 on the previous day
            r.Prayer = PrayerSlot.Fajr;
            r.OffsetMinutes = -420;
            var due = ReminderSchedule.LatestDue(r, At("2026-12-03 23:30"), Times).Value;
            Assert.Equal(At("2026-12-04"), due.Date);
            Assert.Equal(At("2026-12-03 23:00"), due.Due);
        }

        [Test]
        static void EachTimeIsReportedOnceAndOnlyTheLatestWhenMissed()
        {
            var planner = new Planner();
            var r = New(Repeat.Daily, "2026-12-01", "10:00");
            planner.Put(r, At("2026-12-01 09:00"));
            Assert.Equal(0, planner.TakeDue(At("2026-12-01 09:59:59"), Times).Count);
            var alert = planner.TakeDue(At("2026-12-01 10:00:01"), Times)[0];
            Assert.True(!alert.Missed, "vaqtida");
            Assert.Equal(0, planner.TakeDue(At("2026-12-01 10:00:02"), Times).Count);

            // Asleep for three days: one missed alert, for the latest day
            var late = planner.TakeDue(At("2026-12-04 12:00"), Times);
            Assert.Equal(1, late.Count);
            Assert.True(late[0].Missed, "o'tkazib yuborilgan");
            Assert.Equal(At("2026-12-04"), late[0].Occurrence.Date);
        }

        [Test]
        static void PassedTimesOfANewReminderAreNotReported()
        {
            var planner = new Planner();
            planner.Put(New(Repeat.Daily, "2026-11-01", "10:00"), At("2026-12-01 11:00"));
            Assert.Equal(0, planner.TakeDue(At("2026-12-01 11:00:01"), Times).Count);
            Assert.Equal(1, planner.TakeDue(At("2026-12-02 10:00"), Times).Count);

            // Nor after it was paused and turned on again
            var r = planner.Reminders[0];
            planner.SetEnabled(r, false, At("2026-12-02 11:00"));
            Assert.Equal(0, planner.TakeDue(At("2026-12-03 10:00"), Times).Count);
            planner.SetEnabled(r, true, At("2026-12-03 11:00"));
            Assert.Equal(0, planner.TakeDue(At("2026-12-03 11:00:01"), Times).Count);
        }

        [Test]
        static void SnoozeShowsAgainAndDoneStopsIt()
        {
            var planner = new Planner();
            var r = New(Repeat.Daily, "2026-12-01", "10:00");
            planner.Put(r, At("2026-12-01 09:00"));
            planner.TakeDue(At("2026-12-01 10:00"), Times);
            planner.Snooze(r, At("2026-12-01"), At("2026-12-01 10:10"));
            Assert.Equal(0, planner.TakeDue(At("2026-12-01 10:09"), Times).Count);
            var again = planner.TakeDue(At("2026-12-01 10:10"), Times)[0];
            Assert.Equal(At("2026-12-01"), again.Occurrence.Date);
            Assert.Equal(0, planner.TakeDue(At("2026-12-01 10:11"), Times).Count);
            Assert.True(ReminderSchedule.Unfinished(r, At("2026-12-01 10:11"), Times) != null, "bajarilmagan");

            planner.Complete(r, At("2026-12-01"));
            Assert.True(ReminderSchedule.Unfinished(r, At("2026-12-01 10:12"), Times) == null, "bajarilgan");

            // Done before its time: nothing is shown, and the next one is a day later
            planner.Complete(r, At("2026-12-02"));
            Assert.Equal(0, planner.TakeDue(At("2026-12-02 10:00"), Times).Count);
            Assert.Equal(At("2026-12-03 10:00"), ReminderSchedule.Next(r, At("2026-12-02 09:00"), Times).Value.Due);
        }

        sealed class Shown : INotifier
        {
            public readonly List<Notification> All = new List<Notification>();
            public void Show(Notification notification) { All.Add(notification); }
        }

        [Test]
        static void BannerButtonsCompleteAndPostpone()
        {
            var planner = new Planner();
            var r = New(Repeat.Once, "2026-12-01", "10:00");
            r.Note = "izoh";
            planner.Put(r, At("2026-12-01 09:00"));
            var shown = new Shown();
            var now = At("2026-12-01 10:00");
            var announcer = new ReminderAnnouncer(planner, shown, Times, () => now);
            announcer.Tick(now);
            Assert.Equal(1, shown.All.Count);
            Assert.Equal(4, shown.All[0].Actions.Count);
            Assert.True(shown.All[0].Body.Contains("izoh"), shown.All[0].Body);

            shown.All[0].Actions[1].Run();
            Assert.Equal(now.AddMinutes(5), r.SnoozedUntil);
            shown.All[0].Actions[0].Run();
            Assert.Equal(At("2026-12-01"), r.DoneDate);
            Assert.Equal(DateTime.MinValue, r.SnoozedUntil);

            // A button on a banner whose reminder was deleted does nothing
            planner.Remove(r);
            shown.All[0].Actions[1].Run();

            // Several missed reminders share one notification without buttons
            for (int i = 0; i < 5; i++) planner.Put(New(Repeat.Once, "2026-12-02", "10:00"), At("2026-12-02 09:00"));
            shown.All.Clear();
            announcer.Tick(At("2026-12-02 14:00"));
            Assert.Equal(1, shown.All.Count);
            Assert.Equal(0, shown.All[0].Actions.Count);
        }

        [Test]
        static void PlannerSurvivesSaveAndLoad()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("planner.txt");
                var planner = new Planner();
                var file = new PlannerFile(path);
                file.Load(planner);
                var r = New(Repeat.Weekly, "2026-12-01", "18:30");
                r.Title = "tab\tva \\t belgisi";
                r.Note = "ikki\r\nqator";
                r.Days = 5;
                r.Prayer = PrayerSlot.Isha;
                r.OffsetMinutes = -15;
                r.Sound = false;
                planner.Put(r, At("2026-12-01 09:00"));
                planner.Add(new TaskItem { Title = "ish", Priority = TaskPriority.High, Created = At("2026-12-01 09:00") });
                file.Save(planner);
                // A line from a newer version must survive
                File.AppendAllText(path, "X\tkelajakdagi qator\r\n");

                var loaded = new Planner();
                var again = new PlannerFile(path);
                again.Load(loaded);
                Assert.Equal(1, loaded.Reminders.Count);
                var back = loaded.Reminders[0];
                Assert.Equal(r.Id, back.Id);
                Assert.Equal(r.Title, back.Title);
                Assert.Equal(r.Note, back.Note);
                Assert.Equal(Repeat.Weekly, back.Repeat);
                Assert.Equal(5, back.Days);
                Assert.Equal(PrayerSlot.Isha, back.Prayer);
                Assert.Equal(-15, back.OffsetMinutes);
                Assert.Equal(r.Time, back.Time);
                Assert.Equal(r.Since, back.Since);
                Assert.Equal(false, back.Sound);
                Assert.Equal(TaskPriority.High, loaded.Tasks[0].Priority);
                Assert.True(!loaded.Tasks[0].Done, "vazifa");

                loaded.Touch();
                again.Save(loaded);
                Assert.True(File.ReadAllText(path).Contains("kelajakdagi qator"), "noma'lum qator yo'qoldi");
            }
        }

        [Test]
        static void AnUnreadableFileIsNotOverwritten()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("planner.txt");
                File.WriteAllText(path, "muhim ma'lumot");
                var planner = new Planner();
                var file = new PlannerFile(path);
                using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None)) file.Load(planner);
                planner.Add(new TaskItem { Title = "yangi" });
                file.Save(planner);
                Assert.Equal("muhim ma'lumot", File.ReadAllText(path));
            }
        }
    }
}
