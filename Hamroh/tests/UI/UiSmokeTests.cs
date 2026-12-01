using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Hamroh.Core.Notifications;
using Hamroh.Core.Prayers;
using Hamroh.Core.Ramadan;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;
using Hamroh.UI.Main;
using Hamroh.UI.Notifications;
using Hamroh.UI.Widget;

namespace Hamroh.Tests
{
    /// <summary>
    /// Errors in XAML and styles only appear at runtime.
    /// This test actually renders every page of the window.
    /// </summary>
    static class UiSmokeTests
    {
        static void Pump()
        {
            Dispatcher.CurrentDispatcher.Invoke(new Action(() => { }), DispatcherPriority.ApplicationIdle);
        }

        static Notification Banner(string title, string body, bool stay, string tag)
        {
            return new Notification(title, body, false) { Stay = stay, Tag = tag };
        }

        static void Click(Button button)
        {
            button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        }

        [Test]
        static void EveryPageAndWidgetRenders()
        {
            Exception unhandled = null;
            DispatcherUnhandledExceptionEventHandler handler = (s, e) => { unhandled = e.Exception; e.Handled = true; };
            Dispatcher.CurrentDispatcher.UnhandledException += handler;

            using (var temp = new TempFolder())
            using (var stats = new SystemStats())
            {
                var store = new SettingsStore(temp.File("settings.txt"));
                var settings = store.Settings;
                var connectionHistory = new Hamroh.Core.Network.ConnectionHistory();
                connectionHistory.Add(new Hamroh.Core.Network.ConnectionRecord
                {
                    FirstSeen = DateTime.Now, LastSeen = DateTime.Now, Program = "app", Address = "93.184.216.34", Port = 443
                });
                var planner = new Hamroh.Core.Reminders.Planner();
                var view = new MainView(store, new TrafficLog(temp.File("traffic.txt")), connectionHistory,
                    planner, new PrayerScheduler(settings, d => 5.0).TimesFor,
                    new Hamroh.Core.Network.TrustedPrograms());

                var window = view.Window;
                TaskbarWidget widget = null;
                try
                {
                    // Off-screen: not visible to the user
                    window.WindowStartupLocation = WindowStartupLocation.Manual;
                    window.Left = -4000;
                    window.Top = 0;
                    window.ShowActivated = false;
                    window.ShowInTaskbar = false;
                    window.Show();

                    var scheduler = new PrayerScheduler(settings, d => 5.0);
                    var now = DateTime.Now;
                    var status = scheduler.Status(now);
                    stats.Sample();
                    view.PushHistory(stats);

                    foreach (var page in new[] { "NavHome", "NavNetwork", "NavSystem", "NavSettings" })
                    {
                        ((RadioButton)window.FindName(page)).IsChecked = true;
                        view.Render(new DashboardState { Now = now, Today = scheduler.Today, Status = status }, stats);
                        window.UpdateLayout();
                        Pump();
                        var fast = new Fast { Day = 1, Target = now.AddHours(1), SaharEnd = now, IftarTime = now };
                        view.Render(new DashboardState { Now = now, Today = scheduler.Today, Status = status, Fast = fast }, stats);
                        window.UpdateLayout();
                        Pump();
                    }

                    // Each settings tab shows its own panel and hides the others
                    var tabs = new[] { "General", "Prayer", "Notifications", "Widget" };
                    foreach (var tab in new[] { "Prayer", "Notifications", "Widget", "General" })
                    {
                        view.Find<RadioButton>("Tab" + tab).IsChecked = true;
                        window.UpdateLayout();
                        Pump();
                        foreach (var other in tabs)
                            Assert.Equal(other == tab ? Visibility.Visible : Visibility.Collapsed,
                                view.Find<FrameworkElement>("Panel" + other).Visibility, other);
                    }

                    // The network page: every chart range renders, with and without a limit
                    view.Find<RadioButton>("NavNetwork").IsChecked = true;
                    var state = new DashboardState { Now = now, Today = scheduler.Today, Status = status };
                    foreach (var gb in new[] { 0.0, 50.0 })
                    {
                        settings.LimitGb = gb;
                        view.Find<RadioButton>(gb > 0 ? "TabLimit" : "TabTraffic").IsChecked = true;
                        for (int i = 0; i < 3; i++)
                        {
                            view.Find<ComboBox>("RangeBox").SelectedIndex = i;
                            view.Render(state, stats);
                            window.UpdateLayout();
                            Pump();
                        }
                        Assert.Equal(gb > 0 ? Visibility.Visible : Visibility.Collapsed,
                            view.Find<ProgressBar>("LimitBar").Visibility, "limit bar");
                    }

                    // The connections tab reads Windows in the background, then fills its list
                    view.Find<RadioButton>("TabConnections").IsChecked = true;
                    view.Render(new DashboardState { Now = now, Today = scheduler.Today, Status = status }, stats);
                    view.Find<ComboBox>("ViewBox").SelectedIndex = (int)Hamroh.Core.Network.ConnectionView.All;
                    var rows = view.Find<ListBox>("ConnectionRows");
                    var waiting = System.Diagnostics.Stopwatch.StartNew();
                    while (rows.Items.Count == 0 && waiting.Elapsed.TotalSeconds < 30)
                    {
                        System.Threading.Thread.Sleep(50);
                        Pump();
                    }
                    Assert.True(rows.Items.Count > 0, "ulanishlar ro'yxati bo'sh");
                    rows.SelectedIndex = 0;
                    window.UpdateLayout();
                    Pump();
                    Assert.True(view.Find<Button>("CopyIpButton").IsEnabled, "nusxalash tugmasi");
                    view.Find<TextBox>("ConnectionSearch").Text = "bunday-dastur-yoq";
                    Assert.Equal(0, rows.Items.Count, "qidiruv");
                    view.Find<TextBox>("ConnectionSearch").Text = "";

                    // The blocked tab reads the firewall in the background; nothing is changed
                    view.Find<RadioButton>("TabBlocked").IsChecked = true;
                    var blockedStatus = view.Find<TextBlock>("BlockedStatus");
                    waiting = System.Diagnostics.Stopwatch.StartNew();
                    while (blockedStatus.Text == L.T("ConnectionsLoading") && waiting.Elapsed.TotalSeconds < 30)
                    {
                        System.Threading.Thread.Sleep(50);
                        Pump();
                    }
                    Assert.True(blockedStatus.Text != L.T("ConnectionsLoading") &&
                                blockedStatus.Text != L.T("BlockedUnreadable"), "bloklar: " + blockedStatus.Text);
                    Assert.True(!view.Find<Button>("UnblockButton").IsEnabled, "ochish tugmasi");

                    // The history tab lists what was remembered and searches it
                    view.Find<RadioButton>("TabHistory").IsChecked = true;
                    window.UpdateLayout();
                    Pump();
                    var records = view.Find<ListBox>("HistoryRows");
                    Assert.Equal(1, records.Items.Count, "tarix");
                    view.Find<TextBox>("HistorySearch").Text = "yoq";
                    Assert.Equal(0, records.Items.Count, "tarix qidiruvi");
                    view.Find<TextBox>("HistorySearch").Text = "";

                    // Plans: a reminder made in the form appears in the lists; a task is added
                    view.Find<RadioButton>("NavPlans").IsChecked = true;
                    view.Render(new DashboardState { Now = DateTime.Now, Today = scheduler.Today, Status = status }, stats);
                    view.Find<RadioButton>("TabReminders").IsChecked = true;
                    Click(view.Find<Button>("AddReminderButton"));
                    Click(view.Find<Button>("SaveReminderButton"));
                    Assert.Equal(L.T("ErrorNoTitle"), view.Find<TextBlock>("EditorError").Text);
                    view.Find<TextBox>("ReminderTitleBox").Text = "Sinov";
                    view.Find<TextBox>("ReminderDateBox").Text = "01.01.2020";
                    Click(view.Find<Button>("SaveReminderButton"));
                    Assert.Equal(L.T("ErrorPast"), view.Find<TextBlock>("EditorError").Text);
                    view.Find<TextBox>("ReminderDateBox").Text = "31.02.2027";
                    Click(view.Find<Button>("SaveReminderButton"));
                    Assert.Equal(L.T("ErrorDate"), view.Find<TextBlock>("EditorError").Text);
                    view.Find<TextBox>("ReminderDateBox").Text = "5.2.2099";
                    view.Find<TextBox>("ReminderTimeBox").Text = "25:00";
                    Click(view.Find<Button>("SaveReminderButton"));
                    Assert.Equal(L.T("ErrorTime"), view.Find<TextBlock>("EditorError").Text);
                    view.Find<TextBox>("ReminderTimeBox").Text = "9:05";
                    Click(view.Find<Button>("SaveReminderButton"));
                    Assert.Equal(1, planner.Reminders.Count);
                    Assert.Equal(new DateTime(2099, 2, 5), planner.Reminders[0].Date);
                    Assert.Equal(new TimeSpan(9, 5, 0), planner.Reminders[0].Time);
                    var reminderRows = view.Find<ListBox>("ReminderRows");
                    Assert.Equal(1, reminderRows.Items.Count);
                    reminderRows.SelectedIndex = 0;
                    Click(view.Find<Button>("EditReminderButton"));
                    view.Find<ComboBox>("ReminderKindBox").SelectedIndex = 1;
                    view.Find<ComboBox>("ReminderRepeatBox").SelectedIndex = 2;
                    window.UpdateLayout();
                    Pump();
                    Click(view.Find<Button>("SaveReminderButton"));
                    Assert.Equal(1, planner.Reminders.Count);
                    Assert.True(planner.Reminders[0].Prayer >= 0, "namozga bog'lanmadi");
                    view.Find<RadioButton>("TabTasks").IsChecked = true;
                    view.Find<TextBox>("TaskTitleBox").Text = "Vazifa";
                    Click(view.Find<Button>("AddTaskButton"));
                    view.Find<ListBox>("TaskRows").SelectedIndex = 0;
                    Click(view.Find<Button>("TaskDoneButton"));
                    Assert.True(planner.Tasks[0].Done, "vazifa bajarilmadi");
                    view.Find<RadioButton>("TabToday").IsChecked = true;
                    window.UpdateLayout();
                    Pump();
                    Assert.True(view.Find<ListBox>("TodayRows").Items.Count >= 6, "bugun");

                    // A banner with buttons renders
                    var withButtons = Banner("a", "b", true, "reminder");
                    withButtons.Actions.Add(new NotificationAction("ok", () => { }));
                    PopupWindow.Display(withButtons, null);
                    Pump();
                    PopupWindow.CloseAll();

                    // The prayer page: this month is shown, months change, and a day leads to a reminder
                    view.Find<RadioButton>("NavPrayers").IsChecked = true;
                    var pageState = new DashboardState { Now = DateTime.Now, Today = scheduler.Today, Status = status };
                    view.Render(pageState, stats);
                    window.UpdateLayout();
                    Pump();
                    var monthRows = view.Find<ListBox>("MonthRows");
                    Assert.Equal(DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month), monthRows.Items.Count);
                    Assert.True(monthRows.SelectedItem != null, "bugun tanlanmadi");
                    Click(view.Find<Button>("NextMonthButton"));
                    var next = DateTime.Today.AddMonths(1);
                    Assert.Equal(DateTime.DaysInMonth(next.Year, next.Month), monthRows.Items.Count);
                    monthRows.SelectedIndex = 4;
                    foreach (var tab in new[] { "TabRamadan", "TabDates", "TabMonth" })
                    {
                        view.Find<RadioButton>(tab).IsChecked = true;
                        window.UpdateLayout();
                        Pump();
                    }
                    Assert.True(view.Find<ListBox>("RamadanRows").Items.Count >= 29, "ramazon");
                    Assert.Equal(6, view.Find<ListBox>("DateRows").Items.Count);
                    Click(view.Find<Button>("DayReminderButton"));
                    Assert.True(view.Find<RadioButton>("NavPlans").IsChecked == true, "rejalarga o'tmadi");
                    Assert.Equal("05." + next.ToString("MM.yyyy"), view.Find<TextBox>("ReminderDateBox").Text);
                    Click(view.Find<Button>("CancelReminderButton"));

                    // A hidden section leaves the menu, and opening it falls back to the home page
                    view.Find<CheckBox>("ShowNetworkCheck").IsChecked = false;
                    Assert.Equal(Visibility.Collapsed, view.Find<RadioButton>("NavNetwork").Visibility, "menyu");
                    view.Open("NavNetwork");
                    Assert.True(view.Find<RadioButton>("NavHome").IsChecked == true, "asosiyga qaytmadi");
                    view.Find<CheckBox>("ShowNetworkCheck").IsChecked = true;
                    Assert.Equal(Visibility.Visible, view.Find<RadioButton>("NavNetwork").Visibility, "menyu");

                    // The home page: today's plans, hiding cards, and starting a reminder
                    settings.LimitGb = 1;
                    view.Render(new DashboardState { Now = DateTime.Now, Today = scheduler.Today, Status = status }, stats);
                    Assert.True(view.Find<TextBlock>("TrafficText").Text.Contains("%"), "paket qatori");
                    Assert.Equal(Visibility.Visible, view.Find<Border>("PlansCard").Visibility, "rejalar kartasi");
                    settings.HideHomePlans = settings.HideHomeSystem = true;
                    view.Render(new DashboardState { Now = DateTime.Now, Today = scheduler.Today, Status = status }, stats);
                    Assert.Equal(Visibility.Collapsed, view.Find<Border>("PlansCard").Visibility, "yashirilmadi");
                    Assert.Equal(Visibility.Collapsed, view.Find<Grid>("SystemCards").Visibility, "yashirilmadi");
                    settings.HideHomePlans = settings.HideHomeSystem = false;
                    Click(view.Find<Button>("HomeAddButton"));
                    Assert.True(view.Find<RadioButton>("NavPlans").IsChecked == true, "rejalarga o'tmadi");
                    Click(view.Find<Button>("CancelReminderButton"));

                    // Both system tabs render
                    view.Open("NavSystem");
                    foreach (var tab in new[] { "TabApps", "TabIndicators" })
                    {
                        view.Find<RadioButton>(tab).IsChecked = true;
                        view.Render(new DashboardState { Now = DateTime.Now, Today = scheduler.Today, Status = status }, stats);
                        window.UpdateLayout();
                        Pump();
                    }

                    // The language changes while the app is running; selected values are kept
                    var languageBox = view.Find<ComboBox>("LanguageBox");
                    var cityBox = view.Find<ComboBox>("CityBox");
                    cityBox.SelectedIndex = 3;
                    foreach (var code in new[] { "uz-Cyrl", "ru", "uz" })
                    {
                        languageBox.SelectedIndex = Array.IndexOf(L.Codes, code);
                        Pump();
                        Assert.Equal(code, settings.Language);
                        Assert.Equal(L.T("NavHome"), (string)((RadioButton)window.FindName("NavHome")).Content);
                        Assert.Equal(L.CityName(City.All[3].Name), (string)cityBox.SelectedItem);
                        Assert.Equal(City.All[3].Name, settings.City);
                        Assert.Equal(10, settings.RemindBefore);
                        Assert.Equal(L.F("Minutes", 45), (string)(view.Find<ComboBox>("SaharBox")).SelectedItem);
                        Assert.Equal(L.T("NoAdjustment"), (string)(view.Find<ComboBox>("HijriBox")).SelectedItem);
                        Assert.Equal(45, settings.SaharRemind);
                        Assert.Equal(0, settings.HijriOffset);
                    }

                    widget = new TaskbarWidget(store);
                    widget.Show();
                    widget.SetValues(new WidgetValues
                    {
                        Down = "1 KB/s", Up = "1 KB/s", CpuPercent = 50, RamPercent = 60, Prayer = "Asr 15:14", TimeLeft = "0:10"
                    });
                    widget.UpdateLayout();
                    Pump();

                    // A banner with the same tag replaces the old one, and only a few stay open
                    PopupWindow.Display(Banner("a", "b", true, "namoz"), null);
                    var banner = PopupWindow.Display(Banner("Asr", "Toshkent · 15:14", true, "namoz"), null);
                    Pump();
                    Assert.Equal(1, PopupWindow.OpenCount);
                    Assert.True(banner.ActualHeight > 0, "xabar oynasi chizilmadi");
                    for (int i = 0; i < 5; i++) PopupWindow.Display(Banner("a", "b", false, null), null);
                    Assert.Equal(3, PopupWindow.OpenCount);
                }
                finally
                {
                    PopupWindow.CloseAll();
                    if (widget != null) widget.Close();
                    window.Close();
                    view.Dispose();
                    Dispatcher.CurrentDispatcher.UnhandledException -= handler;
                }
            }
            Assert.True(unhandled == null, "UI xatosi: " + (unhandled == null ? "" : unhandled.Message));
        }
    }
}
