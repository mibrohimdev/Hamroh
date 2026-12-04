using System;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;
using Hamroh.Core.Configuration;
using Hamroh.Core.Monitoring;
using Hamroh.Core.Network;
using Hamroh.Core.Notifications;
using Hamroh.Core.Prayers;
using Hamroh.Core.Reminders;
using Hamroh.Core.Ramadan;
using Hamroh.Infrastructure.Audio;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Infrastructure.Network;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;
using Hamroh.UI.Main;
using Hamroh.UI.Notifications;
using Hamroh.UI.Theming;
using Hamroh.UI.Tray;
using Hamroh.UI.Widget;

namespace Hamroh.App
{
    /// <summary>The composition root: creates the components, wires them and updates them every second.</summary>
    sealed class AppController : IDisposable
    {
        const int TrafficSaveSeconds = 60;

        readonly Application app;
        readonly SettingsStore store = new SettingsStore(AppPaths.Settings);
        readonly SystemStats stats = new SystemStats();
        readonly TrafficLog traffic = new TrafficLog(AppPaths.Traffic);
        readonly ConnectionHistory connectionHistory = new ConnectionHistory();
        readonly ConnectionMonitor connections;
        readonly TrafficCounter trafficCounter = new TrafficCounter();
        readonly Planner planner = new Planner();
        readonly TrustedPrograms trusted = new TrustedPrograms();
        readonly TrustedProgramsFile trustedFile = new TrustedProgramsFile(AppPaths.TrustedPrograms);
        readonly PlannerFile plannerFile = new PlannerFile(AppPaths.Planner);
        readonly ReminderAnnouncer reminders;
        readonly AzanPlayer azan = new AzanPlayer();
        readonly ResourceWatcher resources = new ResourceWatcher();
        readonly PrayerScheduler scheduler;
        readonly PrayerAnnouncer announcer;
        readonly MainView view;
        readonly TrayIcon tray;
        readonly WidgetHost widget;
        readonly INotifier notifier;
        readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Background);
        DateTime lastTrafficSave = DateTime.Now;
        bool exiting;

        Settings Settings { get { return store.Settings; } }

        public AppController(Application app, bool setupAutoStart)
        {
            this.app = app;
            StartupRegistration.Notifications();
            if (setupAutoStart) StartupRegistration.RunAtSignIn(store);

            scheduler = new PrayerScheduler(Settings);
            plannerFile.Load(planner);
            trustedFile.Load(trusted);
            view = new MainView(store, traffic, connectionHistory, planner, scheduler.TimesFor, trusted, trafficCounter);
            tray = new TrayIcon(ShowWindow, ToggleWidget, azan.Stop, Exit);
            widget = new WidgetHost(store, azan, OpenFromWidget, ShowWindow, ToggleWidget, Exit);
            notifier = new Notifier(ShowWindow);
            announcer = new PrayerAnnouncer(Settings, scheduler, notifier, azan);
            reminders = new ReminderAnnouncer(planner, notifier, scheduler.TimesFor, () => DateTime.Now);
            connections = new ConnectionMonitor(Settings, notifier, connectionHistory,
                AppPaths.ConnectionHistory, AppPaths.KnownPrograms, trusted, trafficCounter);

            WireView();
            WireAzan();
            WireSystem();

            widget.Apply();
            Tick(true);
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += delegate { Tick(true); };
            timer.Start();
        }

        void WireView()
        {
            view.Window.Closing += OnWindowClosing;
            view.Events.ExitRequested += Exit;
            view.Events.RefreshRequested += () => Tick(false);
            view.Events.SettingsChanged += OnSettingsChanged;
            view.Events.LanguageChanged += () =>
            {
                tray.ApplyLanguage();
                widget.ApplyLanguage();
            };
            view.Events.TestNotificationRequested += TestNotification;
            view.Events.AzanTestRequested += TestAzan;
            view.Events.AzanStopRequested += StopAudio;
        }

        void WireAzan()
        {
            azan.Volume = Settings.AzanVolume;
            azan.StateChanged += () => tray.AzanPlaying = azan.IsPlaying;
            azan.Failed += message => notifier.Show(
                new Notification(L.T("AzanFailed"), message, false) { Stay = true });
        }

        void WireSystem()
        {
            SystemEvents.UserPreferenceChanged += OnPreferenceChanged;
            SystemEvents.TimeChanged += OnTimeChanged;
            // Don't lose traffic totals when the computer is shutting down
            app.SessionEnding += delegate { traffic.Save(); connections.Save(); plannerFile.Save(planner); };
        }

        void OnSettingsChanged()
        {
            azan.Volume = Settings.AzanVolume;
            scheduler.Invalidate();
            widget.Apply();
            Tick(false);
        }

        public void ShowWindow()
        {
            view.Window.Show();
            if (view.Window.WindowState == WindowState.Minimized) view.Window.WindowState = WindowState.Normal;
            view.Window.Activate();
            // Draw the graph too once the window size is known
            view.Window.Dispatcher.BeginInvoke(new Action(() => Tick(false)), DispatcherPriority.Loaded);
        }

        void OpenFromWidget(WidgetPart part)
        {
            if (part == WidgetPart.Network) view.Open("NavNetwork");
            if (part == WidgetPart.Load) view.Open("NavSystem");
            if (part == WidgetPart.Prayer) view.Open("NavPrayers");
            ShowWindow();
        }

        void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (exiting) return;
            e.Cancel = true;
            view.Window.Hide();
            if (Settings.BackgroundHintShown) return;
            Settings.BackgroundHintShown = true;
            store.Save();
            notifier.Show(new Notification(L.T("HintTitle"), L.T("HintBody"), false));
        }

        void Exit()
        {
            exiting = true;
            timer.Stop();
            app.Shutdown();
        }

        void ToggleWidget()
        {
            Settings.Widget = !Settings.Widget;
            store.Save();
            view.SetWidgetSwitch(Settings.Widget);
            widget.Apply();
            Tick(false);
        }

        /// <param name="sample">True once a second; false only redraws.</param>
        void Tick(bool sample)
        {
            DateTime now = DateTime.Now;
            if (sample) Sample(now);

            foreach (var due in scheduler.TakeDue(now)) announcer.Announce(due, now);
            if (sample)
            {
                reminders.Tick(now);
                // Does nothing unless something changed
                plannerFile.Save(planner);
                trustedFile.Save(trusted);
            }

            var status = scheduler.Status(now);
            var fast = Fast.Next(Settings, now, scheduler.Today, scheduler.Tomorrow);
            string next = PrayerMessages.NextName(status, fast) + " " + status.NextTime.ToString("HH:mm");
            string shortLeft = PrayerTimeText.Countdown(status.NextTime - now, false);

            // Nothing is drawn while the window is not visible
            if (view.Window.IsVisible && view.Window.WindowState != WindowState.Minimized)
                view.Render(new DashboardState { Now = now, Today = scheduler.Today, Status = status, Fast = fast }, stats);

            widget.Update(new WidgetValues
            {
                Down = ByteFormat.Speed(stats.DownBytesPerSec, Settings.Bits),
                Up = ByteFormat.Speed(stats.UpBytesPerSec, Settings.Bits),
                CpuPercent = stats.Cpu,
                RamPercent = stats.RamPercent,
                Prayer = next,
                TimeLeft = "−" + shortLeft
            });

            tray.Tooltip = next + " · " + L.F("TrayLeft", shortLeft);
        }

        void Sample(DateTime now)
        {
            stats.Sample();
            view.PushHistory(stats);
            connections.Tick(now);

            traffic.Add(now, stats.DownDelta, stats.UpDelta);
            if (Math.Abs((now - lastTrafficSave).TotalSeconds) >= TrafficSaveSeconds)
            {
                traffic.Save();
                lastTrafficSave = now;
            }

            if (resources.Observe(now, stats.Cpu, stats.RamPercent, Settings.ResourceAlerts))
                notifier.Show(new Notification(L.T("HighLoad"),
                    "CPU " + stats.Cpu.ToString("0") + "% · RAM " + stats.RamPercent.ToString("0") + "%", Settings.Sound));

            CheckDataLimit(now);
        }

        void CheckDataLimit(DateTime now)
        {
            if (Settings.LimitGb <= 0) return;
            var status = LimitStatus.Compute(traffic.Day, now, Settings.LimitStartDay, Settings.LimitGb);
            bool changed;
            int level = LimitWatcher.Observe(status, Settings, out changed);
            if (changed) store.Save();
            if (level == 0) return;
            string title = L.T(level == LimitWatcher.Reached ? "LimitReachedTitle" : "LimitWarningTitle");
            string body = L.F("LimitUsed", ByteFormat.Size(status.Used), ByteFormat.Size(status.Limit),
                Math.Floor(status.Percent).ToString("0"));
            notifier.Show(new Notification(title, body, Settings.Sound) { Stay = level == LimitWatcher.Reached });
        }

        void TestNotification()
        {
            notifier.Show(new Notification("Hamroh", L.T("TestBody"), Settings.Sound));
        }

        void TestAzan()
        {
            string file = !string.IsNullOrEmpty(Settings.AzanFile) ? Settings.AzanFile : Settings.FajrAzanFile;
            if (azan.Play(file)) return;
            // Without a file, preview what will be heard instead. The answer to a button press
            // is shown in a dialog, because a toast banner can go unnoticed
            Chime.Play();
            MessageBox.Show(view.Window, L.T("NoAzanTitle") + "\n\n" + L.T("NoAzanBody"),
                "Hamroh", MessageBoxButton.OK, MessageBoxImage.None);
        }

        void StopAudio()
        {
            azan.Stop();
            Chime.Stop();
        }

        void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            app.Dispatcher.BeginInvoke(new Action(() => Theme.Apply(view.Window)));
        }

        void OnTimeChanged(object sender, EventArgs e)
        {
            TimeZoneInfo.ClearCachedData();
            app.Dispatcher.BeginInvoke(new Action(scheduler.Invalidate));
        }

        public void Dispose()
        {
            SystemEvents.UserPreferenceChanged -= OnPreferenceChanged;
            SystemEvents.TimeChanged -= OnTimeChanged;
            traffic.Save();
            connections.Save();
            plannerFile.Save(planner);
            trustedFile.Save(trusted);
            azan.Stop();
            PopupWindow.CloseAll();
            widget.Close();
            tray.Dispose();
            view.Dispose();
            stats.Dispose();
        }
    }
}
