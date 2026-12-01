using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;

namespace NamozMonitor
{
    /// <summary>Qismlarni bir-biriga ulaydi va har soniyada yangilaydi.</summary>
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
            if (setupAutoStart) SetupAutoStart();

            scheduler = new PrayerScheduler(settings);
            view = new MainView(settings, traffic);
            view.Window.Closing += OnWindowClosing;
            view.ExitRequested += Exit;
            view.PageChanged += () => Tick(false);
            view.SettingsChanged += () => { scheduler.Invalidate(); ApplyWidget(); Tick(false); };
            view.TestNotification += () => notifier.Show("Namoz Monitor", "Bildirishnomalar ishlayapti.", settings.Sound);
            view.AzanTestRequested += TestAzan;
            view.AzanStopRequested += azan.Stop;

            tray = new TrayIcon(ShowWindow, ToggleWidget, azan.Stop, Exit);
            notifier = new Notifier(tray.Icon);
            azan.StateChanged += () => tray.AzanPlaying = azan.IsPlaying;
            azan.Failed += message => notifier.Show("Azon faylini chalib bo'lmadi", message, true);

            SystemEvents.UserPreferenceChanged += OnPreferenceChanged;
            SystemEvents.TimeChanged += OnTimeChanged;
            // Kompyuter o'chirilayotganda sarf hisobi yo'qolmasin
            app.SessionEnding += delegate { traffic.Save(); };

            ApplyWidget();
            Tick(true);
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += delegate { Tick(true); };
            timer.Start();
        }

        /// <summary>
        /// Birinchi ishga tushishda avto-start yoqiladi (sozlamalardan o'chirish mumkin).
        /// Keyin dastur boshqa papkaga ko'chirilsa, yo'l avtomatik yangilanadi.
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
            // Oyna o'lchami tayyor bo'lgach grafikni ham chizish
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
            notifier.Show("Namoz Monitor fonda ishlayapti", "Ochish uchun vidjet yoki tray belgisini bosing.", false);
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
            menu.Items.Add(Item("Ochish", ShowWindow));
            menu.Items.Add(Item("Vidjetni yashirish", ToggleWidget));
            menu.Items.Add(Item("Joyini tiklash", () => { settings.WidgetOffset = 0; settings.Save(); widget.Reposition(); }));
            var stopItem = Item("Azonni to'xtatish", azan.Stop);
            menu.Items.Add(stopItem);
            menu.Opened += delegate { stopItem.Visibility = azan.IsPlaying ? Visibility.Visible : Visibility.Collapsed; };
            menu.Items.Add(Item("Chiqish", Exit));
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
                ? (fast.Iftar ? "Iftor" : "Saharlik")
                : PrayerCalculator.Names[status.Next];
            string next = nextName + " " + status.NextTime.ToString("HH:mm");
            string shortLeft = PrayerScheduler.Countdown(left, false);

            // Oyna ko'rinmayotganda hech narsa chizilmaydi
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

            tray.Tooltip = next + " · " + shortLeft + " qoldi";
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
                notifier.Show("Tizim yuklamasi yuqori",
                    "CPU " + stats.Cpu.ToString("0") + "% · RAM " + stats.RamPercent.ToString("0") + "%", settings.Sound);
        }

        void Announce(PrayerEvent due)
        {
            string time = due.Time.ToString("HH:mm");
            if (due.Reminder)
            {
                if (!settings.Notifications) return;
                string body = due.Sahar ? "Saharlik " + time + " da tugaydi" : "Vaqti: " + time;
                notifier.Show(due.Title(settings.RemindBefore), body, settings.Sound);
                return;
            }
            // Azon bildirishnomalar o'chiq bo'lsa ham chalinadi; u chalinsa toast ovozsiz
            string file = AzanPlayer.FileFor(settings, due.Prayer);
            bool playing = file != null && azan.Play(file);
            if (settings.Notifications)
                notifier.Show(due.Title(0), settings.City + " · " + time, settings.Sound && !playing);
        }

        void TestAzan()
        {
            string file = !string.IsNullOrEmpty(settings.AzanFile) ? settings.AzanFile : settings.FajrAzanFile;
            if (!azan.Play(file))
                notifier.Show("Azon fayli tanlanmagan", "Sozlamalarda mp3 yoki wav faylni tanlang.", false);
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
            if (widget != null) widget.Close();
            tray.Dispose();
            stats.Dispose();
        }
    }
}
