using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;

namespace NamozMonitor
{
    /// <summary>Wires the components together and updates them every second.</summary>
    sealed class AppController : IDisposable
    {
        const int TrafficSaveSeconds = 60;

        readonly Application app;
        readonly Settings settings = Settings.Load();
        readonly SystemStats stats = new SystemStats();
        readonly TrafficLog traffic = new TrafficLog(TrafficLog.DefaultPath);
        readonly AzanPlayer azan = new AzanPlayer();
        readonly ResourceWatcher resources = new ResourceWatcher();
        readonly PrayerScheduler scheduler;
        readonly MainView view;
        readonly TrayIcon tray;
        readonly Notifier notifier;
        readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Background);
        TaskbarWidget widget;
        DateTime lastTrafficSave = DateTime.Now;
        bool exiting;

        public AppController(Application app, bool setupAutoStart)
        {
            this.app = app;
            try { Notifier.Register(); }
            catch (UnauthorizedAccessException) { }
            catch (System.Security.SecurityException) { }
            // The app still starts if the icon cannot be saved
            catch (System.IO.IOException ex) { ErrorLog.Write(ex); }
            catch (ExternalException ex) { ErrorLog.Write(ex); }
            if (setupAutoStart) SetupAutoStart();

            scheduler = new PrayerScheduler(settings);
            view = new MainView(settings, traffic);
            view.Window.Closing += OnWindowClosing;
            view.ExitRequested += Exit;
            view.PageChanged += () => Tick(false);
            azan.Volume = settings.AzanVolume;
            view.SettingsChanged += () =>
            {
                azan.Volume = settings.AzanVolume;
                scheduler.Invalidate();
                ApplyWidget();
                Tick(false);
            };
            view.TestNotification += TestNotification;
            view.AzanTestRequested += TestAzan;
            view.AzanStopRequested += StopAudio;

            tray = new TrayIcon(ShowWindow, ToggleWidget, azan.Stop, Exit);
            view.LanguageChanged += () =>
            {
                tray.ApplyLanguage();
                if (widget != null) widget.ContextMenu = WidgetMenu();
            };
            notifier = new Notifier(ShowWindow);
            azan.StateChanged += () => tray.AzanPlaying = azan.IsPlaying;
            azan.Failed += message => notifier.Show(L.T("AzanFailed"), message, true);

            SystemEvents.UserPreferenceChanged += OnPreferenceChanged;
            SystemEvents.TimeChanged += OnTimeChanged;
            // Don't lose traffic totals when the computer is shutting down
            app.SessionEnding += delegate { traffic.Save(); };

            ApplyWidget();
            Tick(true);
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += delegate { Tick(true); };
            timer.Start();
        }

        /// <summary>
        /// Enables auto-start on the first run (it can be turned off in settings).
        /// If the app is later moved to another folder, the path is updated automatically.
        /// </summary>
        void SetupAutoStart()
        {
            try
            {
                if (!settings.AutoStartInitialized)
                {
                    AutoStart.Enabled = true;
                    settings.AutoStartInitialized = true;
                    settings.Save();
                }
                else if (AutoStart.Enabled) AutoStart.Enabled = true;
            }
            catch (UnauthorizedAccessException) { }
            catch (System.Security.SecurityException) { }
        }

        public void ShowWindow()
        {
            view.Window.Show();
            if (view.Window.WindowState == WindowState.Minimized) view.Window.WindowState = WindowState.Normal;
            view.Window.Activate();
            // Draw the graph too once the window size is known
            view.Window.Dispatcher.BeginInvoke(new Action(() => Tick(false)), DispatcherPriority.Loaded);
        }

        void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (exiting) return;
            e.Cancel = true;
            view.Window.Hide();
            if (settings.BackgroundHintShown) return;
            settings.BackgroundHintShown = true;
            settings.Save();
            notifier.Show(L.T("HintTitle"), L.T("HintBody"), false);
        }

        void Exit()
        {
            exiting = true;
            timer.Stop();
            app.Shutdown();
        }

        void ToggleWidget()
        {
            settings.Widget = !settings.Widget;
            settings.Save();
            var check = (CheckBox)view.Window.FindName("WidgetCheck");
            if (check.IsChecked != settings.Widget) check.IsChecked = settings.Widget;
            ApplyWidget();
            Tick(false);
        }

        void ApplyWidget()
        {
            if (settings.Widget && widget == null)
            {
                widget = new TaskbarWidget(settings);
                widget.Clicked += ShowWindow;
                widget.ContextMenu = WidgetMenu();
                widget.Show();
            }
            else if (!settings.Widget && widget != null)
            {
                widget.Close();
                widget = null;
            }
        }

        ContextMenu WidgetMenu()
        {
            var menu = new ContextMenu();
            menu.Items.Add(Item(L.T("Open"), ShowWindow));
            menu.Items.Add(Item(L.T("HideWidget"), ToggleWidget));
            menu.Items.Add(Item(L.T("ResetPosition"), () => { settings.WidgetOffset = 0; settings.Save(); widget.Reposition(); }));
            var stopItem = Item(L.T("StopAzan"), azan.Stop);
            menu.Items.Add(stopItem);
            menu.Opened += delegate { stopItem.Visibility = azan.IsPlaying ? Visibility.Visible : Visibility.Collapsed; };
            menu.Items.Add(Item(L.T("Exit"), Exit));
            return menu;
        }

        static MenuItem Item(string header, Action action)
        {
            var item = new MenuItem { Header = header };
            item.Click += delegate { action(); };
            return item;
        }

        void Tick(bool sample)
        {
            DateTime now = DateTime.Now;
            if (sample) Sample(now);

            foreach (var due in scheduler.TakeDue(now)) Announce(due);

            var status = scheduler.Status(now);
            var left = status.NextTime - now;
            var fast = Fast.Next(settings, now, scheduler.Today, scheduler.Tomorrow);
            // When the next time is a fasting boundary, the widget names it sahar or iftar
            string nextName = fast != null && fast.Target == status.NextTime
                ? L.T(fast.Iftar ? "Iftar" : "Sahar")
                : L.Prayer(status.Next);
            string next = nextName + " " + status.NextTime.ToString("HH:mm");
            string shortLeft = PrayerScheduler.Countdown(left, false);

            // Nothing is drawn while the window is not visible
            if (view.Window.IsVisible && view.Window.WindowState != WindowState.Minimized)
                view.Render(now, stats, scheduler.Today, status, PrayerScheduler.Countdown(left, true), fast);

            if (widget != null)
            {
                widget.SetValues(
                    SystemStats.FormatSpeed(stats.DownBytesPerSec, settings.Bits),
                    SystemStats.FormatSpeed(stats.UpBytesPerSec, settings.Bits),
                    stats.Cpu, stats.RamPercent, next, "−" + shortLeft);
                widget.Reposition();
            }

            tray.Tooltip = next + " · " + L.F("TrayLeft", shortLeft);
        }

        void Sample(DateTime now)
        {
            stats.Sample();
            view.PushHistory(stats);

            traffic.Add(now, stats.DownDelta, stats.UpDelta);
            if (Math.Abs((now - lastTrafficSave).TotalSeconds) >= TrafficSaveSeconds)
            {
                traffic.Save();
                lastTrafficSave = now;
            }

            if (resources.Observe(now, stats.Cpu, stats.RamPercent, settings.ResourceAlerts))
                notifier.Show(L.T("HighLoad"),
                    "CPU " + stats.Cpu.ToString("0") + "% · RAM " + stats.RamPercent.ToString("0") + "%", settings.Sound);
        }

        void Announce(PrayerEvent due)
        {
            string time = due.Time.ToString("HH:mm");
            // Prayer notifications share one tag: a new one replaces the outdated one
            const string tag = "namoz";
            if (due.Reminder)
            {
                if (settings.Notifications)
                    notifier.Show(due.Title(PrayerScheduler.MinutesLeft(due.Time, DateTime.Now)),
                        L.F(due.Sahar ? "SaharBody" : "ReminderBody", time), settings.Sound, true, tag, due.Time);
                return;
            }
            // The azan plays even if notifications are off; when it plays, the toast is silent
            string file = AzanPlayer.FileFor(settings, due.Prayer);
            bool playing = file != null && azan.Play(file);
            if (settings.Notifications)
                notifier.Show(due.Title(0), L.CityName(settings.City) + " · " + time, settings.Sound && !playing,
                    true, tag, scheduler.Status(DateTime.Now).NextTime);
        }

        void TestNotification()
        {
            notifier.Show("Namoz Monitor", L.T("TestBody"), settings.Sound);
        }

        void TestAzan()
        {
            string file = !string.IsNullOrEmpty(settings.AzanFile) ? settings.AzanFile : settings.FajrAzanFile;
            if (azan.Play(file)) return;
            // Without a file, preview what will be heard instead. The answer to a button press
            // is shown in a dialog, because a toast banner can go unnoticed
            Chime.Play();
            MessageBox.Show(view.Window, L.T("NoAzanTitle") + "\n\n" + L.T("NoAzanBody"),
                "Namoz Monitor", MessageBoxButton.OK, MessageBoxImage.None);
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
            azan.Stop();
            PopupWindow.CloseAll();
            if (widget != null) widget.Close();
            tray.Dispose();
            stats.Dispose();
        }
    }
}
