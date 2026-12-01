using System;
using System.Windows.Controls;
using Hamroh.Core.Reminders;
using Hamroh.Infrastructure.Monitoring;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>Today's timeline, reminders and tasks.</summary>
    sealed class PlansPage : Page
    {
        readonly Planner planner;
        readonly TodayList today;
        readonly ReminderList reminders;
        readonly ReminderEditor editor;
        readonly TaskListView tasks;
        int shownVersion = -1;
        DateTime shownMinute;

        /// <param name="times">The prayer times of a date.</param>
        public PlansPage(Planner planner, Func<DateTime, DateTime[]> times)
            : base("PlansPage.xaml", "NavPlans")
        {
            this.planner = planner;
            editor = new ReminderEditor(Root, planner, times);
            today = new TodayList(Root, planner, times);
            reminders = new ReminderList(Root, planner, times, editor);
            tasks = new TaskListView(Root, planner);
            Tabs.Wire(Root, "Today", "Reminders", "Tasks");

            Find<Button>("TodayAddButton").Click += delegate { NewReminder(null); };
            Find<RadioButton>("TabToday").Checked += delegate { today.Show(DateTime.Now); };
        }

        /// <summary>Opens the form for a new reminder, optionally starting on a given date.</summary>
        public void NewReminder(DateTime? date)
        {
            Find<RadioButton>("TabReminders").IsChecked = true;
            editor.Open(null, DateTime.Now);
            if (date != null) editor.SetDate(date.Value);
        }

        public override void ApplyLanguage()
        {
            // An open form is left as typed; only its texts change
            editor.ApplyLanguage();
            today.ApplyLanguage();
            reminders.ApplyLanguage();
            tasks.ApplyLanguage();
        }

        public override void Render(DashboardState state, SystemStats stats)
        {
            // The lists change when the data does, or when a time passes
            var minute = state.Now.Date.AddMinutes((int)state.Now.TimeOfDay.TotalMinutes);
            if (planner.Version == shownVersion && minute == shownMinute) return;
            shownVersion = planner.Version;
            shownMinute = minute;
            today.Show(state.Now);
            reminders.Show(state.Now);
            tasks.Show();
        }
    }
}
