using System;
using System.Collections.Generic;

namespace Hamroh.Core.Reminders
{
    /// <summary>The user's reminders and tasks. Every change raises Version.</summary>
    public sealed class Planner
    {
        // A reminder that came due longer ago than this is reported as missed
        static readonly TimeSpan OnTime = TimeSpan.FromMinutes(2);

        public readonly List<Reminder> Reminders = new List<Reminder>();
        public readonly List<TaskItem> Tasks = new List<TaskItem>();

        /// <summary>Views and the file update when it changes.</summary>
        public int Version { get; private set; }

        public void Touch()
        {
            Version++;
        }

        public Reminder Find(string id)
        {
            return Reminders.Find(r => r.Id == id);
        }

        /// <summary>
        /// Adds a new reminder, or replaces the one with the same id. It starts over: times
        /// that already passed are not reported.
        /// </summary>
        public void Put(Reminder reminder, DateTime now)
        {
            reminder.Since = now;
            reminder.DoneDate = reminder.NotifiedDate = DateTime.MinValue;
            reminder.SnoozedUntil = reminder.SnoozedDate = DateTime.MinValue;
            int at = Reminders.FindIndex(r => r.Id == reminder.Id);
            if (at < 0) Reminders.Add(reminder);
            else Reminders[at] = reminder;
            Touch();
        }

        public void Remove(Reminder reminder)
        {
            if (Reminders.Remove(reminder)) Touch();
        }

        /// <summary>Turning a reminder back on doesn't report what passed while it was off.</summary>
        public void SetEnabled(Reminder reminder, bool enabled, DateTime now)
        {
            reminder.Enabled = enabled;
            if (enabled) reminder.Since = now;
            reminder.SnoozedUntil = reminder.SnoozedDate = DateTime.MinValue;
            Touch();
        }

        /// <param name="date">The date of the occurrence that is done.</param>
        public void Complete(Reminder reminder, DateTime date)
        {
            if (date.Date > reminder.DoneDate) reminder.DoneDate = date.Date;
            if (reminder.SnoozedDate <= date.Date) reminder.SnoozedUntil = reminder.SnoozedDate = DateTime.MinValue;
            Touch();
        }

        public void Snooze(Reminder reminder, DateTime date, DateTime until)
        {
            reminder.SnoozedDate = date.Date;
            reminder.SnoozedUntil = until;
            Touch();
        }

        /// <summary>
        /// What should be shown now; each is returned only once. If several times of one
        /// reminder passed, only the latest is returned.
        /// </summary>
        public List<ReminderAlert> TakeDue(DateTime now, Func<DateTime, DateTime[]> times)
        {
            var alerts = new List<ReminderAlert>();
            foreach (var r in Reminders)
            {
                if (!r.Enabled) continue;
                ReminderAlert alert = null;

                Occurrence? latest = ReminderSchedule.LatestDue(r, now, times);
                if (latest != null && latest.Value.Date > r.NotifiedDate && latest.Value.Date > r.DoneDate)
                {
                    r.NotifiedDate = latest.Value.Date;
                    alert = new ReminderAlert
                    {
                        Reminder = r, Occurrence = latest.Value, Missed = now - latest.Value.Due > OnTime
                    };
                    // A newer time replaces a postponed older one
                    r.SnoozedUntil = r.SnoozedDate = DateTime.MinValue;
                }
                else if (r.SnoozedUntil != DateTime.MinValue && now >= r.SnoozedUntil)
                {
                    alert = new ReminderAlert
                    {
                        Reminder = r,
                        Occurrence = new Occurrence { Date = r.SnoozedDate, Due = r.SnoozedUntil },
                        Missed = now - r.SnoozedUntil > OnTime
                    };
                    r.SnoozedUntil = r.SnoozedDate = DateTime.MinValue;
                }

                if (alert == null) continue;
                alerts.Add(alert);
                Touch();
            }
            return alerts;
        }

        /// <summary>
        /// What still needs attention today: unfinished times, and the ones yet to come today.
        /// Earliest first.
        /// </summary>
        public List<ReminderAlert> Agenda(DateTime now, Func<DateTime, DateTime[]> times)
        {
            var agenda = new List<ReminderAlert>();
            foreach (var r in Reminders)
            {
                if (!r.Enabled) continue;
                Occurrence? late = ReminderSchedule.Unfinished(r, now, times);
                if (late != null)
                    agenda.Add(new ReminderAlert { Reminder = r, Occurrence = late.Value, Missed = true });
                Occurrence? next = ReminderSchedule.Next(r, now, times);
                if (next != null && next.Value.Due.Date == now.Date)
                    agenda.Add(new ReminderAlert { Reminder = r, Occurrence = next.Value });
            }
            agenda.Sort((a, b) => a.Occurrence.Due.CompareTo(b.Occurrence.Due));
            return agenda;
        }

        public void Add(TaskItem task)
        {
            Tasks.Add(task);
            Touch();
        }

        public void SetDone(TaskItem task, bool done, DateTime now)
        {
            task.DoneAt = done ? now : DateTime.MinValue;
            Touch();
        }

        public void Remove(TaskItem task)
        {
            if (Tasks.Remove(task)) Touch();
        }

        public void RemoveDoneTasks()
        {
            if (Tasks.RemoveAll(t => t.Done) > 0) Touch();
        }
    }
}
