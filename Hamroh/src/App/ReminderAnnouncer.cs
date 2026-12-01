using System;
using System.Collections.Generic;
using System.Globalization;
using Hamroh.Core.Notifications;
using Hamroh.Core.Reminders;
using Hamroh.Localization;

namespace Hamroh.App
{
    /// <summary>Turns due reminders into notifications with "done" and "later" buttons.</summary>
    public sealed class ReminderAnnouncer
    {
        const int ListedTitles = 3;
        static readonly int[] SnoozeMinutes = { 5, 10, 30 };

        readonly Planner planner;
        readonly INotifier notifier;
        readonly Func<DateTime, DateTime[]> times;
        readonly Func<DateTime> clock;

        public ReminderAnnouncer(Planner planner, INotifier notifier, Func<DateTime, DateTime[]> times,
            Func<DateTime> clock)
        {
            this.planner = planner;
            this.notifier = notifier;
            this.times = times;
            this.clock = clock;
        }

        /// <summary>Called every second.</summary>
        public void Tick(DateTime now)
        {
            var missed = new List<ReminderAlert>();
            foreach (var alert in planner.TakeDue(now, times))
            {
                if (alert.Missed) missed.Add(alert);
                else Show(alert);
            }
            // One missed reminder keeps its buttons; several share one summary
            if (missed.Count == 1) Show(missed[0]);
            if (missed.Count > 1) Summarize(missed);
        }

        void Show(ReminderAlert alert)
        {
            var r = alert.Reminder;
            var date = alert.Occurrence.Date;
            string id = r.Id;
            string body = alert.Occurrence.Due.ToString("HH:mm", CultureInfo.InvariantCulture);
            if (alert.Missed)
                body = L.T("ReminderMissed") + " · " +
                       alert.Occurrence.Due.ToString("dd.MM HH:mm", CultureInfo.InvariantCulture);
            if (r.Note.Length > 0) body += "\n" + r.Note;

            var notification = new Notification(r.Title, body, r.Sound) { Stay = true, Tag = "reminder-" + id };
            notification.Actions.Add(new NotificationAction(L.T("ReminderDone"), () =>
            {
                // The reminder may have been edited or deleted while the banner was open
                var current = planner.Find(id);
                if (current != null) planner.Complete(current, date);
            }));
            foreach (int minutes in SnoozeMinutes)
            {
                int delay = minutes;
                notification.Actions.Add(new NotificationAction(L.F("SnoozeFor", delay), () =>
                {
                    var current = planner.Find(id);
                    if (current != null) planner.Snooze(current, date, clock().AddMinutes(delay));
                }));
            }
            notifier.Show(notification);
        }

        void Summarize(List<ReminderAlert> missed)
        {
            var titles = new List<string>();
            bool sound = false;
            for (int i = 0; i < missed.Count; i++)
            {
                if (i < ListedTitles) titles.Add(missed[i].Reminder.Title);
                sound |= missed[i].Reminder.Sound;
            }
            string body = string.Join(", ", titles);
            if (missed.Count > ListedTitles) body += " " + L.F("AndMore", missed.Count - ListedTitles);
            notifier.Show(new Notification(L.F("MissedReminders", missed.Count), body, sound) { Stay = true });
        }
    }
}
