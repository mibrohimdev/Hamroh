using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Hamroh.Core.Prayers;
using Hamroh.Core.Reminders;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>The form that creates or changes a reminder.</summary>
    sealed class ReminderEditor : ILocalized
    {
        static readonly int[] Offsets = { -60, -30, -15, -10, -5, 0, 5, 10, 15, 30, 60 };
        static readonly int[] Prayers =
        {
            PrayerSlot.Fajr, PrayerSlot.Sunrise, PrayerSlot.Dhuhr, PrayerSlot.Asr, PrayerSlot.Maghrib, PrayerSlot.Isha
        };

        readonly Planner planner;
        readonly Func<DateTime, DateTime[]> times;
        readonly FrameworkElement panel, timeRow, prayerRow, daysRow;
        readonly TextBlock heading, error;
        readonly TextBox title, note, date, time;
        readonly CheckBox sound;
        readonly ToggleButton[] days = new ToggleButton[7];
        readonly ChoiceBox[] choices;

        // The form's values; the drop-downs write them
        Reminder editing;
        bool byPrayer;
        int prayer = PrayerSlot.Asr, offset;
        Repeat repeat;

        /// <summary>The form was saved or cancelled.</summary>
        public event Action Closed;

        public ReminderEditor(FrameworkElement root, Planner planner, Func<DateTime, DateTime[]> times)
        {
            this.planner = planner;
            this.times = times;
            panel = Find<FrameworkElement>(root, "EditorCard");
            timeRow = Find<FrameworkElement>(root, "TimeRow");
            prayerRow = Find<FrameworkElement>(root, "PrayerRow");
            daysRow = Find<FrameworkElement>(root, "DaysRow");
            heading = Find<TextBlock>(root, "EditorHeading");
            error = Find<TextBlock>(root, "EditorError");
            title = Find<TextBox>(root, "ReminderTitleBox");
            note = Find<TextBox>(root, "ReminderNoteBox");
            date = Find<TextBox>(root, "ReminderDateBox");
            time = Find<TextBox>(root, "ReminderTimeBox");
            sound = Find<CheckBox>(root, "ReminderSoundCheck");
            for (int i = 0; i < days.Length; i++) days[i] = Find<ToggleButton>(root, "Day" + (i + 1));

            choices = new[]
            {
                new ChoiceBox(Find<ComboBox>(root, "ReminderKindBox"),
                    () => new[] { L.T("AtClockTime"), L.T("AtPrayerTime") },
                    () => byPrayer ? 1 : 0,
                    index => { byPrayer = index == 1; ShowRows(); }),
                new ChoiceBox(Find<ComboBox>(root, "ReminderPrayerBox"),
                    () => Array.ConvertAll(Prayers, p => L.Prayer(p)),
                    () => Array.IndexOf(Prayers, prayer),
                    index => prayer = Prayers[index]),
                new ChoiceBox(Find<ComboBox>(root, "ReminderOffsetBox"),
                    () => Array.ConvertAll(Offsets, ReminderText.Offset),
                    () => Math.Max(0, Array.IndexOf(Offsets, offset)),
                    index => offset = Offsets[index]),
                new ChoiceBox(Find<ComboBox>(root, "ReminderRepeatBox"),
                    () => new[]
                    {
                        L.T("RepeatOnce"), L.T("RepeatDaily"), L.T("RepeatWeekly"), L.T("RepeatMonthly"),
                        L.T("RepeatYearly")
                    },
                    () => (int)repeat,
                    index => { repeat = (Repeat)index; ShowRows(); })
            };
            Find<Button>(root, "SaveReminderButton").Click += delegate { Save(DateTime.Now); };
            Find<Button>(root, "CancelReminderButton").Click += delegate { Close(); };
        }

        static T Find<T>(FrameworkElement root, string name) where T : class
        {
            return (T)(object)root.FindName(name);
        }

        public void ApplyLanguage()
        {
            foreach (var choice in choices) choice.Refresh();
            for (int i = 0; i < days.Length; i++) days[i].Content = ReminderText.Weekday(i);
            heading.Text = L.T(editing == null ? "NewReminder" : "EditReminder");
            error.Text = "";
        }

        /// <param name="reminder">Null to create a new one.</param>
        public void Open(Reminder reminder, DateTime now)
        {
            editing = reminder;
            // The next full hour is a convenient starting point
            DateTime suggested = now.Date.AddHours(now.Hour + 1);
            title.Text = reminder == null ? "" : reminder.Title;
            note.Text = reminder == null ? "" : reminder.Note;
            date.Text = ReminderText.Date(reminder == null ? suggested : reminder.Date);
            time.Text = ReminderText.Time(reminder == null || reminder.Prayer != Reminder.NoPrayer
                ? suggested : now.Date + reminder.Time);
            byPrayer = reminder != null && reminder.Prayer != Reminder.NoPrayer;
            prayer = byPrayer ? reminder.Prayer : PrayerSlot.Asr;
            offset = byPrayer ? reminder.OffsetMinutes : 0;
            repeat = reminder == null ? Repeat.Once : reminder.Repeat;
            int mask = reminder == null ? Reminder.DayBit(suggested.DayOfWeek) : reminder.Days;
            for (int i = 0; i < days.Length; i++) days[i].IsChecked = (mask & (1 << i)) != 0;
            sound.IsChecked = reminder == null || reminder.Sound;

            ApplyLanguage();
            ShowRows();
            panel.Visibility = Visibility.Visible;
            panel.BringIntoView();
            title.Focus();
        }

        public void SetDate(DateTime day)
        {
            date.Text = ReminderText.Date(day);
            // The weekday follows the date, in case the reminder is made weekly
            for (int i = 0; i < days.Length; i++) days[i].IsChecked = (1 << i) == Reminder.DayBit(day.DayOfWeek);
        }

        void ShowRows()
        {
            timeRow.Visibility = Visible(!byPrayer);
            prayerRow.Visibility = Visible(byPrayer);
            daysRow.Visibility = Visible(repeat == Repeat.Weekly);
        }

        static Visibility Visible(bool visible)
        {
            return visible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Checks the form; on a mistake it says what is wrong and stays open.</summary>
        void Save(DateTime now)
        {
            string name = title.Text.Trim();
            if (name.Length == 0) { Fail("ErrorNoTitle"); return; }

            DateTime day;
            if (!DateTime.TryParseExact(date.Text.Trim(), new[] { "d.M.yyyy" }, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out day) || day.Year < 2000 || day.Year > 2100)
            {
                Fail("ErrorDate");
                return;
            }
            DateTime clock = day;
            if (!byPrayer && !DateTime.TryParseExact(time.Text.Trim(), new[] { "H:mm", "H.mm" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out clock))
            {
                Fail("ErrorTime");
                return;
            }

            int mask = 0;
            for (int i = 0; i < days.Length; i++)
                if (days[i].IsChecked == true) mask |= 1 << i;
            if (repeat == Repeat.Weekly && mask == 0) { Fail("ErrorNoDays"); return; }

            var reminder = new Reminder
            {
                Title = name,
                Note = note.Text.Trim(),
                Date = day,
                Time = byPrayer ? TimeSpan.Zero : clock.TimeOfDay,
                Prayer = byPrayer ? prayer : Reminder.NoPrayer,
                OffsetMinutes = byPrayer ? offset : 0,
                Repeat = repeat,
                Days = mask,
                Sound = sound.IsChecked == true
            };
            if (repeat == Repeat.Once && ReminderSchedule.On(reminder, day, times).Due <= now)
            {
                Fail("ErrorPast");
                return;
            }
            if (editing != null)
            {
                reminder.Id = editing.Id;
                reminder.Enabled = editing.Enabled;
            }
            planner.Put(reminder, now);
            Close();
        }

        void Fail(string key)
        {
            error.Text = L.T(key);
        }

        public void Close()
        {
            editing = null;
            panel.Visibility = Visibility.Collapsed;
            if (Closed != null) Closed();
        }
    }
}
