using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Hamroh.Core.Configuration;
using Hamroh.Core.Prayers;
using Hamroh.Core.Timetable;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>The monthly prayer timetable, the Ramadan timetable and important dates.</summary>
    sealed class PrayersPage : Page
    {
        const int UpcomingDays = 6;
        const int FirstYear = 2000, LastYear = 2070;   // well inside the Umm al-Qura tables

        readonly Settings settings;
        readonly Func<DateTime, DateTime[]> times;
        readonly ListBox monthRows, ramadanRows, dateRows;
        readonly Button addReminder;
        DateTime month;
        /// <summary>What the tables were built from; they are rebuilt when it changes.</summary>
        string builtFrom;

        public PrayersPage(Settings settings, Func<DateTime, DateTime[]> times, UiEvents events)
            : base("PrayersPage.xaml", "NavPrayers")
        {
            this.settings = settings;
            this.times = times;
            month = FirstOfMonth(DateTime.Today);
            monthRows = Find<ListBox>("MonthRows");
            ramadanRows = Find<ListBox>("RamadanRows");
            dateRows = Find<ListBox>("DateRows");
            addReminder = Find<Button>("DayReminderButton");
            Tabs.Wire(Root, "Month", "Ramadan", "Dates");

            Find<Button>("PreviousMonthButton").Click += delegate { Show(month.AddMonths(-1)); };
            Find<Button>("NextMonthButton").Click += delegate { Show(month.AddMonths(1)); };
            Find<Button>("ThisMonthButton").Click += delegate { Show(FirstOfMonth(DateTime.Today)); };
            monthRows.SelectionChanged += delegate { EnableButtons(); };
            addReminder.Click += delegate
            {
                var row = monthRows.SelectedItem as TimetableRow;
                if (row != null) events.OnReminderRequested(row.Date);
            };
            EnableButtons();
        }

        static DateTime FirstOfMonth(DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        void Show(DateTime first)
        {
            if (first.Year < FirstYear || first.Year > LastYear) return;
            month = first;
            BuildMonth(DateTime.Today);
        }

        public override void ApplyLanguage()
        {
            builtFrom = null;
            if (Shown) Build(DateTime.Today);
        }

        public override void Render(DashboardState state, SystemStats stats)
        {
            Build(state.Now);
        }

        void Build(DateTime now)
        {
            string source = string.Join("|", new[]
            {
                now.ToString("yyyyMMdd", CultureInfo.InvariantCulture), L.Language, settings.City,
                settings.Shafi.ToString(), settings.HijriOffset.ToString(CultureInfo.InvariantCulture),
                string.Join(",", settings.Offsets)
            });
            if (source == builtFrom) return;
            builtFrom = source;
            BuildMonth(now);
            BuildRamadan(now);
            BuildDates(now);
        }

        void BuildMonth(DateTime now)
        {
            Text("MonthTitle").Text = L.T("Month" + month.Month) + " " + month.Year.ToString(CultureInfo.InvariantCulture);
            var names = new string[PrayerSlot.Count];
            for (int i = 0; i < names.Length; i++) names[i] = L.Prayer(i);
            Find<ContentControl>("MonthHeader").Content = new TimetableRow
            {
                First = L.T("DateColumn"), Second = "", Third = L.T("HijriColumn"), Times = names
            };

            var selected = monthRows.SelectedItem as TimetableRow;
            var rows = new List<TimetableRow>();
            foreach (var day in Timetables.Month(month.Year, month.Month, settings.HijriOffset, times))
                rows.Add(Row(day, now, Short(day.Date), Weekday(day.Date),
                    day.Hijri.Day + " " + L.HijriMonth(day.Hijri.Month), Clock(day.Times)));
            Fill(monthRows, rows, now, selected);
            EnableButtons();
        }

        void BuildRamadan(DateTime now)
        {
            var days = Timetables.Ramadan(now, settings.HijriOffset, times);
            DateTime first = days[0].Date, last = days[days.Count - 1].Date;
            int wait = (first - now.Date).Days;
            Text("RamadanTitle").Text = L.F("RamadanPeriod", days[0].Hijri.Year, Long(first), Long(last));
            Text("RamadanStatus").Text = wait > 0
                ? L.F("RamadanStartsIn", wait)
                : L.F("RamadanToday", (now.Date - first).Days + 1);

            Find<ContentControl>("RamadanHeader").Content = new TimetableRow
            {
                First = L.T("RamadanDayColumn"), Second = "", Third = L.T("DateColumn"),
                Times = new[] { L.T("Sahar"), L.T("Iftar") }
            };
            var rows = new List<TimetableRow>();
            foreach (var day in days)
                rows.Add(Row(day, now, day.Hijri.Day.ToString(CultureInfo.InvariantCulture), Weekday(day.Date),
                    Long(day.Date),
                    Clock(new[] { day.Times[PrayerSlot.Fajr], day.Times[PrayerSlot.Maghrib] })));
            Fill(ramadanRows, rows, now, null);
        }

        void BuildDates(DateTime now)
        {
            dateRows.Items.Clear();
            foreach (var day in Timetables.Upcoming(now, settings.HijriOffset, UpcomingDays))
            {
                int wait = (day.Date - now.Date).Days;
                dateRows.Items.Add(new PlanRow(Long(day.Date), L.T("Day" + day.Important),
                    day.Hijri.Day + " " + L.HijriMonth(day.Hijri.Month) + " " + day.Hijri.Year,
                    wait == 0 ? L.T("Today") : L.F("DaysLeft", wait), null));
            }
        }

        static TimetableRow Row(TimetableDay day, DateTime now, string first, string second, string third,
            string[] columns)
        {
            return new TimetableRow
            {
                Date = day.Date, First = first, Second = second, Third = third, Times = columns,
                Note = day.Important == ImportantDay.None ? null : L.T("Day" + day.Important),
                Weight = day.Date == now.Date ? FontWeights.Bold : FontWeights.Normal
            };
        }

        /// <summary>Keeps the selection, or else selects today and scrolls to it.</summary>
        static void Fill(ListBox list, List<TimetableRow> rows, DateTime now, TimetableRow selected)
        {
            list.Items.Clear();
            TimetableRow choose = null;
            foreach (var row in rows)
            {
                list.Items.Add(row);
                if (selected != null ? row.Date == selected.Date : row.Date == now.Date) choose = row;
            }
            list.SelectedItem = choose;
            if (choose == null) return;
            // The list can only scroll once its rows have been laid out
            list.Dispatcher.BeginInvoke(new Action(() => list.ScrollIntoView(choose)), DispatcherPriority.Loaded);
        }

        void EnableButtons()
        {
            var row = monthRows.SelectedItem as TimetableRow;
            addReminder.IsEnabled = row != null && row.Date >= DateTime.Today;
        }

        static string[] Clock(DateTime[] values)
        {
            return Array.ConvertAll(values, ReminderText.Time);
        }

        static string Weekday(DateTime date)
        {
            return ReminderText.Weekday(((int)date.DayOfWeek + 6) % 7);
        }

        static string Short(DateTime date)
        {
            return date.ToString("dd.MM", CultureInfo.InvariantCulture);
        }

        static string Long(DateTime date)
        {
            return ReminderText.Date(date);
        }
    }
}
