using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

[assembly: AssemblyTitle("Namoz Monitor")]
[assembly: AssemblyProduct("Namoz Monitor")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

namespace NamozMonitor
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            bool first;
            using (var mutex = new Mutex(true, @"Local\NamozMonitor.Single", out first))
            using (var showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\NamozMonitor.Show"))
            {
                // Ikkinchi marta ishga tushirilsa, mavjud oynani ochadi
                if (!first) { showSignal.Set(); return; }

                // CPU bilan chizish: GPU bandlanmaydi va xotira ancha kam sarflanadi
                RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
                // Boshqa dasturlarga xalaqit bermaslik uchun pastroq ustuvorlik
                using (var self = Process.GetCurrentProcess()) self.PriorityClass = ProcessPriorityClass.BelowNormal;

                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.DispatcherUnhandledException += (s, e) => { ErrorLog.Write(e.Exception); e.Handled = true; };
                bool setupAutoStart = Array.IndexOf(args, "--no-autostart") < 0;
                using (var controller = new AppController(app, setupAutoStart))
                {
                    ThreadPool.RegisterWaitForSingleObject(showSignal,
                        delegate { app.Dispatcher.BeginInvoke(new Action(controller.ShowWindow)); }, null, -1, false);
                    if (Array.IndexOf(args, "--tray") < 0) controller.ShowWindow();
                    app.Run();
                }
                GC.KeepAlive(mutex);
            }
        }
    }

    static class ErrorLog
    {
        public static void Write(Exception error)
        {
            try
            {
                string folder = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NamozMonitor");
                System.IO.Directory.CreateDirectory(folder);
                string file = System.IO.Path.Combine(folder, "error.log");
                // Takrorlanuvchi xato diskni to'ldirmasligi uchun
                if (System.IO.File.Exists(file) && new System.IO.FileInfo(file).Length > 256 * 1024)
                    System.IO.File.Delete(file);
                System.IO.File.AppendAllText(file, DateTime.Now.ToString("s") + " " + error + Environment.NewLine);
            }
            catch (System.IO.IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    sealed class AppController : IDisposable
    {
        [DllImport("user32.dll")]
        static extern bool DestroyIcon(IntPtr handle);

        readonly Application app;
        readonly Settings settings = Settings.Load();
        readonly SystemStats stats = new SystemStats();
        readonly TrafficLog traffic = new TrafficLog(TrafficLog.DefaultPath);
        readonly AzanPlayer azan = new AzanPlayer();
        DateTime lastTrafficSave = DateTime.Now;
        readonly MainView view;
        readonly Forms.NotifyIcon tray = new Forms.NotifyIcon();
        readonly Notifier notifier;
        readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Background);
        readonly HashSet<string> fired = new HashSet<string>();
        TaskbarWidget widget;
        Drawing.Icon icon;

        DateTime[] yesterday, today, tomorrow;
        DateTime calculatedFor = DateTime.MinValue;
        int highCpuSeconds, highRamSeconds;
        DateTime lastResourceAlert = DateTime.MinValue;
        bool exiting;

        public AppController(Application app, bool setupAutoStart)
        {
            this.app = app;
            try { Notifier.Register(); }
            catch (UnauthorizedAccessException) { }
            catch (System.Security.SecurityException) { }

            // Birinchi ishga tushishda avto-start yoqiladi (sozlamalardan o'chirish mumkin).
            // Keyin dastur boshqa papkaga ko'chirilsa, yo'l avtomatik yangilanadi.
            if (setupAutoStart)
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

            view = new MainView(settings, traffic);
            view.AzanTestRequested += TestAzan;
            view.AzanStopRequested += azan.Stop;
            view.Window.Closing += OnWindowClosing;
            view.ExitRequested += Exit;
            view.PageChanged += () => { if (today != null) Tick(false); };
            view.SettingsChanged += () => { calculatedFor = DateTime.MinValue; ApplyWidget(); Tick(false); };
            view.TestNotification += () => notifier.Show("Namoz Monitor", "Bildirishnomalar ishlayapti.", settings.Sound);

            icon = CreateIcon();
            tray.Icon = icon;
            tray.Text = "Namoz Monitor";
            var menu = new Forms.ContextMenuStrip();
            menu.Items.Add("Ochish", null, delegate { ShowWindow(); });
            menu.Items.Add("Vidjetni ko'rsatish / yashirish", null, delegate { ToggleWidget(); });
            var stopAzan = menu.Items.Add("Azonni to'xtatish", null, delegate { azan.Stop(); });
            stopAzan.Visible = false;
            azan.StateChanged += () => stopAzan.Visible = azan.IsPlaying;
            azan.Failed += message => notifier.Show("Azon faylini chalib bo'lmadi", message, true);
            menu.Items.Add("Chiqish", null, delegate { Exit(); });
            tray.ContextMenuStrip = menu;
            tray.MouseClick += (s, e) => { if (e.Button == Forms.MouseButtons.Left) ShowWindow(); };
            tray.BalloonTipClicked += delegate { ShowWindow(); };
            tray.Visible = true;
            notifier = new Notifier(tray);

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

        public void ShowWindow()
        {
            view.Window.Show();
            if (view.Window.WindowState == WindowState.Minimized) view.Window.WindowState = WindowState.Normal;
            view.Window.Activate();
            // Oyna o'lchami tayyor bo'lgach grafikni ham chizish
            view.Window.Dispatcher.BeginInvoke(new Action(() => Tick(false)), DispatcherPriority.Loaded);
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
                var menu = new ContextMenu();
                menu.Items.Add(Item("Ochish", ShowWindow));
                menu.Items.Add(Item("Vidjetni yashirish", ToggleWidget));
                menu.Items.Add(Item("Joyini tiklash", () => { settings.WidgetOffset = 0; settings.Save(); widget.Reposition(); }));
                var stopItem = Item("Azonni to'xtatish", azan.Stop);
                menu.Items.Add(stopItem);
                menu.Opened += delegate { stopItem.Visibility = azan.IsPlaying ? Visibility.Visible : Visibility.Collapsed; };
                menu.Items.Add(Item("Chiqish", Exit));
                widget.ContextMenu = menu;
                widget.Show();
            }
            else if (!settings.Widget && widget != null)
            {
                widget.Close();
                widget = null;
            }
        }

        static MenuItem Item(string header, Action action)
        {
            var item = new MenuItem { Header = header };
            item.Click += delegate { action(); };
            return item;
        }

        void Recalculate(DateTime date)
        {
            var city = City.Find(settings.City);
            yesterday = Day(date.AddDays(-1), city);
            today = Day(date, city);
            tomorrow = Day(date.AddDays(1), city);
            calculatedFor = date;
        }

        DateTime[] Day(DateTime date, City city)
        {
            double offset = TimeZoneInfo.Local.GetUtcOffset(date.AddHours(12)).TotalHours;
            return PrayerCalculator.Calculate(date, city.Lat, city.Lon, offset, settings.Offsets);
        }

        static string Countdown(TimeSpan span, bool seconds)
        {
            // Daqiqali ko'rinishda yuqoriga yaxlitlanadi, aks holda "0:00" erta chiqadi
            if (!seconds)
            {
                int total = (int)Math.Ceiling(span.TotalMinutes);
                return (total / 60) + ":" + (total % 60).ToString("00");
            }
            return (int)span.TotalHours + ":" + span.Minutes.ToString("00") + ":" + span.Seconds.ToString("00");
        }

        void Tick(bool sample)
        {
            DateTime now = DateTime.Now;
            if (calculatedFor != now.Date) Recalculate(now.Date);

            if (sample)
            {
                stats.Sample();
                view.PushHistory(stats);
                traffic.Add(now, stats.DownDelta, stats.UpDelta);
                if (Math.Abs((now - lastTrafficSave).TotalSeconds) >= 60)
                {
                    traffic.Save();
                    lastTrafficSave = now;
                }
                CheckResources(now);
            }
            CheckPrayers(now);

            var status = PrayerStatus.Get(now, yesterday, today, tomorrow);
            string next = PrayerCalculator.Names[status.Next];
            string shortLeft = Countdown(status.NextTime - now, false);

            // Oyna ko'rinmayotganda hech narsa chizilmaydi
            if (view.Window.IsVisible && view.Window.WindowState != WindowState.Minimized)
                view.Render(now, stats, today, status, Countdown(status.NextTime - now, true));

            if (widget != null)
            {
                widget.SetValues(
                    SystemStats.FormatSpeed(stats.DownBytesPerSec, settings.Bits),
                    SystemStats.FormatSpeed(stats.UpBytesPerSec, settings.Bits),
                    stats.Cpu,
                    stats.RamPercent,
                    next + " " + status.NextTime.ToString("HH:mm"),
                    "−" + shortLeft);
                widget.Reposition();
            }

            string tip = next + " " + status.NextTime.ToString("HH:mm") + " · " + shortLeft + " qoldi";
            if (tray.Text != tip) tray.Text = tip;
        }

        void CheckPrayers(DateTime now)
        {
            for (int i = 0; i < today.Length; i++)
            {
                if (i == PrayerCalculator.Sunrise) continue;
                string name = PrayerCalculator.Names[i], time = today[i].ToString("HH:mm");
                if (Due(now, today[i], "at" + i))
                {
                    // Azon bildirishnomalar o'chiq bo'lsa ham chalinadi; u chalinsa toast ovozsiz
                    string file = AzanPlayer.FileFor(settings, i);
                    bool playing = file != null && azan.Play(file);
                    if (settings.Notifications)
                        notifier.Show(name + " vaqti kirdi", settings.City + " · " + time, settings.Sound && !playing);
                }
                if (settings.Notifications && settings.RemindBefore > 0 &&
                    Due(now, today[i].AddMinutes(-settings.RemindBefore), "pre" + i))
                    notifier.Show(name + " namoziga " + settings.RemindBefore + " daqiqa qoldi", "Vaqti: " + time, settings.Sound);
            }
        }

        void TestAzan()
        {
            string file = !string.IsNullOrEmpty(settings.AzanFile) ? settings.AzanFile : settings.FajrAzanFile;
            if (!azan.Play(file))
                notifier.Show("Azon fayli tanlanmagan", "Sozlamalarda mp3 yoki wav faylni tanlang.", false);
        }

        // 2 daqiqalik oyna: kompyuter uyqudan uyg'onsa eski eslatmalar yog'ilib ketmaydi
        bool Due(DateTime now, DateTime at, string key)
        {
            if (now < at || now >= at.AddMinutes(2)) return false;
            return fired.Add(at.ToString("yyyyMMddHHmm") + key);
        }

        void CheckResources(DateTime now)
        {
            highCpuSeconds = stats.Cpu >= 90 ? highCpuSeconds + 1 : 0;
            highRamSeconds = stats.RamPercent >= 90 ? highRamSeconds + 1 : 0;
            if (!settings.ResourceAlerts || (now - lastResourceAlert).TotalMinutes < 10) return;
            if (highCpuSeconds < 30 && highRamSeconds < 30) return;
            lastResourceAlert = now;
            notifier.Show("Tizim yuklamasi yuqori",
                "CPU " + stats.Cpu.ToString("0") + "% · RAM " + stats.RamPercent.ToString("0") + "%", settings.Sound);
        }

        void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            app.Dispatcher.BeginInvoke(new Action(() => Theme.Apply(view.Window)));
        }

        void OnTimeChanged(object sender, EventArgs e)
        {
            TimeZoneInfo.ClearCachedData();
            app.Dispatcher.BeginInvoke(new Action(() => calculatedFor = DateTime.MinValue));
        }

        static Drawing.Icon CreateIcon()
        {
            using (var bmp = new Drawing.Bitmap(32, 32))
            {
                using (var g = Drawing.Graphics.FromImage(bmp))
                using (var circle = new Drawing.SolidBrush(Drawing.Color.FromArgb(16, 124, 90)))
                {
                    g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.FillEllipse(circle, 0, 0, 31, 31);
                    // Yarim oy: oq doira ustiga siljitilgan fon doirasi
                    g.FillEllipse(Drawing.Brushes.White, 7, 6, 19, 19);
                    g.FillEllipse(circle, 13, 4, 18, 18);
                }
                IntPtr h = bmp.GetHicon();
                var result = (Drawing.Icon)Drawing.Icon.FromHandle(h).Clone();
                DestroyIcon(h);
                return result;
            }
        }

        public void Dispose()
        {
            SystemEvents.UserPreferenceChanged -= OnPreferenceChanged;
            SystemEvents.TimeChanged -= OnTimeChanged;
            traffic.Save();
            azan.Stop();
            if (widget != null) widget.Close();
            tray.Visible = false;
            tray.Dispose();
            icon.Dispose();
            stats.Dispose();
        }
    }
}
