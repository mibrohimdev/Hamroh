using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Hamroh.Core.Prayers;
using Hamroh.Core.Reminders;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>
    /// Today as one timeline of prayer times and reminders, with unfinished reminders from
    /// earlier days on top.
    /// </summary>
    sealed class TodayList : ILocalized
    {
        sealed class Entry
        {
            public Reminder Reminder;
            public DateTime Date;
        }

        readonly Planner planner;
        readonly Func<DateTime, DateTime[]> times;
        readonly ListBox list;
        readonly Button done;

        public TodayList(FrameworkElement root, Planner planner, Func<DateTime, DateTime[]> times)
        {
            this.planner = planner;
            this.times = times;
            list = (ListBox)root.FindName("TodayRows");
            done = (Button)root.FindName("TodayDoneButton");
            list.SelectionChanged += delegate { EnableButtons(); };
            done.Click += delegate
            {
                var row = list.SelectedItem as PlanRow;
                var entry = row == null ? null : row.Item as Entry;
                if (entry == null) return;
                planner.Complete(entry.Reminder, entry.Date);
                Show(DateTime.Now);
            };
        }

        public void ApplyLanguage()
        {
            Show(DateTime.Now);
        }

        public void Show(DateTime now)
        {
            var selected = list.SelectedItem as PlanRow;
            var rows = new List<KeyValuePair<DateTime, PlanRow>>();

            var prayers = times(now.Date);
            for (int i = 0; i < PrayerSlot.Count; i++)
                Add(rows, prayers[i], new PlanRow(ReminderText.Time(prayers[i]), L.Prayer(i), L.T("PrayerTimeRow"), "", null));

            foreach (var r in planner.Reminders)
            {
                if (!r.Enabled) continue;
                // An unfinished time from before today stays visible until it is marked as done
                var late = ReminderSchedule.Unfinished(r, now, times);
                if (late != null && late.Value.Due < now.Date) Add(rows, r, late.Value, now);

                // Yesterday's and tomorrow's dates can fall on today because of a prayer offset
                for (int shift = -1; shift <= 1; shift++)
                {
                    DateTime date = now.Date.AddDays(shift);
                    if (!ReminderSchedule.OccursOn(r, date)) continue;
                    var found = ReminderSchedule.On(r, date, times);
                    if (found.Due.Date == now.Date) Add(rows, r, found, now);
                }
            }
            rows.Sort((a, b) => a.Key.CompareTo(b.Key));

            list.Items.Clear();
            foreach (var row in rows)
            {
                list.Items.Add(row.Value);
                if (selected != null && selected.Title == row.Value.Title && selected.Left == row.Value.Left)
                    list.SelectedItem = row.Value;
            }
            EnableButtons();
        }

        void Add(List<KeyValuePair<DateTime, PlanRow>> rows, Reminder r, Occurrence at, DateTime now)
        {
            bool finished = at.Date <= r.DoneDate;
            string state = finished ? L.T("StateDone")
                : r.SnoozedUntil != DateTime.MinValue && r.SnoozedDate == at.Date
                    ? L.F("StateSnoozed", ReminderText.Time(r.SnoozedUntil))
                : at.Due > now ? "" : L.T("StateNotDone");
            string left = at.Due.Date == now.Date ? ReminderText.Time(at.Due) : ReminderText.DayAndTime(at.Due);
            Add(rows, at.Due, new PlanRow(left, r.Title, r.Note.Length > 0 ? r.Note : ReminderText.Schedule(r), state,
                finished ? null : new Entry { Reminder = r, Date = at.Date }));
        }

        static void Add(List<KeyValuePair<DateTime, PlanRow>> rows, DateTime at, PlanRow row)
        {
            rows.Add(new KeyValuePair<DateTime, PlanRow>(at, row));
        }

        void EnableButtons()
        {
            var row = list.SelectedItem as PlanRow;
            done.IsEnabled = row != null && row.Item != null;
        }
    }
}
