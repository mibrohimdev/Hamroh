using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Hamroh.Core.Reminders;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>All reminders, with search, editing, pausing and deleting.</summary>
    sealed class ReminderList : ILocalized
    {
        readonly Planner planner;
        readonly Func<DateTime, DateTime[]> times;
        readonly ReminderEditor editor;
        readonly ListBox list;
        readonly TextBox search;
        readonly TextBlock status;
        readonly Button edit, toggle, delete;

        public ReminderList(FrameworkElement root, Planner planner, Func<DateTime, DateTime[]> times,
            ReminderEditor editor)
        {
            this.planner = planner;
            this.times = times;
            this.editor = editor;
            list = (ListBox)root.FindName("ReminderRows");
            search = (TextBox)root.FindName("ReminderSearch");
            status = (TextBlock)root.FindName("ReminderStatus");
            edit = (Button)root.FindName("EditReminderButton");
            toggle = (Button)root.FindName("ToggleReminderButton");
            delete = (Button)root.FindName("DeleteReminderButton");

            search.TextChanged += delegate { Show(DateTime.Now); };
            list.SelectionChanged += delegate { EnableButtons(); };
            ((Button)root.FindName("AddReminderButton")).Click += delegate { editor.Open(null, DateTime.Now); };
            edit.Click += delegate
            {
                if (Selected != null) editor.Open(Selected, DateTime.Now);
            };
            toggle.Click += delegate
            {
                var r = Selected;
                if (r == null) return;
                planner.SetEnabled(r, !r.Enabled, DateTime.Now);
                Show(DateTime.Now);
            };
            delete.Click += delegate
            {
                var r = Selected;
                if (r == null || !Confirm(root, L.F("ConfirmDelete", r.Title))) return;
                editor.Close();
                planner.Remove(r);
                Show(DateTime.Now);
            };
            editor.Closed += () => Show(DateTime.Now);
        }

        public static bool Confirm(FrameworkElement root, string question)
        {
            return MessageBox.Show(Window.GetWindow(root), question, "Hamroh", MessageBoxButton.YesNo,
                MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        }

        Reminder Selected
        {
            get
            {
                var row = list.SelectedItem as PlanRow;
                return row == null ? null : row.Item as Reminder;
            }
        }

        public void ApplyLanguage()
        {
            Show(DateTime.Now);
        }

        public void Show(DateTime now)
        {
            var selected = Selected;
            string text = search.Text.Trim();
            var found = new List<Reminder>(planner.Reminders);
            found.Sort((a, b) => string.Compare(a.Title, b.Title, StringComparison.CurrentCultureIgnoreCase));

            list.Items.Clear();
            foreach (var r in found)
            {
                if (text.Length > 0 && !Contains(r.Title, text) && !Contains(r.Note, text)) continue;
                var next = r.Enabled ? ReminderSchedule.Next(r, now, times) : null;
                string state = !r.Enabled ? L.T("StatePaused")
                    : next != null ? L.F("NextAt", ReminderText.DayAndTime(next.Value.Due))
                    : ReminderSchedule.Unfinished(r, now, times) != null ? L.T("StateNotDone")
                    : L.T("StateDone");
                var row = new PlanRow(null, r.Title, ReminderText.Schedule(r), state, r);
                list.Items.Add(row);
                if (r == selected) list.SelectedItem = row;
            }
            status.Text = list.Items.Count == 0 ? L.T("RemindersEmpty") : L.F("ConnectionCount", list.Items.Count);
            EnableButtons();
        }

        static bool Contains(string value, string part)
        {
            return value.IndexOf(part, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        void EnableButtons()
        {
            var r = Selected;
            edit.IsEnabled = toggle.IsEnabled = delete.IsEnabled = r != null;
            toggle.Content = L.T(r != null && !r.Enabled ? "ResumeReminder" : "PauseReminder");
        }
    }
}
