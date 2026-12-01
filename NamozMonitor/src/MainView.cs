using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace NamozMonitor
{
    /// <summary>Main window. Hides to the tray when closed; nothing is drawn while hidden.</summary>
    public sealed class MainView
    {
        public readonly Window Window;
        readonly Settings settings;
        readonly History cpuHistory = new History(), ramHistory = new History();
        readonly History downHistory = new History(), upHistory = new History();
        readonly Border[] tiles = new Border[6];
        readonly TextBlock[] tileTimes = new TextBlock[6];
        readonly TextBlock[] tileNames = new TextBlock[6], offsetNames = new TextBlock[6];
        static readonly int[] RemindMinutes = { 0, 5, 10, 15, 20, 30 };
        static readonly int[] SaharMinutes = { 0, 30, 45, 60, 90, 120 };
        TextBlock processHeader;
        Action refreshAzanNames;
        bool refreshingLists;   // selection events are ignored while lists are being refilled
        Ring heroRing, cpuRing, ramRing;
        AreaGraph homeGraph, cpuGraph, ramGraph, netGraph;
        int heroTheme = int.MinValue;
        bool loading = true;
        DateTime hijriInfoDate;

        public event Action SettingsChanged;
        public event Action TestNotification;
        public event Action ExitRequested;
        public event Action PageChanged;
        public event Action AzanTestRequested;
        public event Action AzanStopRequested;
        public event Action LanguageChanged;

        const int ProcessRows = 12;
        readonly TrafficLog traffic;
        readonly ProcessMonitor processes = new ProcessMonitor();
        readonly TextBlock[][] processCells = new TextBlock[ProcessRows][];
        readonly System.Diagnostics.Stopwatch processAge = new System.Diagnostics.Stopwatch();

        // Gradient per time of day: between prayers, Fajr, (Sunrise), Dhuhr, Asr, Maghrib, Isha
        static readonly string[][] HeroColors =
        {
            new[] { "#1D6FB8", "#3FA7C9" },
            new[] { "#2B3A72", "#7A5C99" },
            new[] { "#1D6FB8", "#3FA7C9" },
            new[] { "#0B6B57", "#2E9E7B" },
            new[] { "#9A5B13", "#C98A2B" },
            new[] { "#8E3B46", "#C4663F" },
            new[] { "#141E3C", "#33477A" }
        };

        T Find<T>(string name) where T : class { return (T)Window.FindName(name); }
        TextBlock Text(string name) { return Find<TextBlock>(name); }

        public MainView(Settings settings, TrafficLog traffic)
        {
            this.settings = settings;
            this.traffic = traffic;
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MainWindow.xaml"))
                Window = (Window)XamlReader.Load(s);

            System.Windows.Documents.Typography.SetNumeralAlignment(Window, FontNumeralAlignment.Tabular);
            BuildVisuals();
            BuildPrayerTiles();
            BuildNavigation();
            BuildSettings();
            BuildAzan();
            BuildRamadan();
            BuildProcessList();
            BuildLanguage();
            ApplyLanguage();
            Theme.Apply(Window);
            Window.SourceInitialized += delegate { Theme.Apply(Window); };
            loading = false;
        }

        void BuildVisuals()
        {
            heroRing = new Ring { Thickness = 8 };
            heroRing.SetValue(Ring.StrokeProperty, Brushes.White);
            heroRing.SetValue(Ring.TrackProperty, new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)));
            Find<Border>("HeroRing").Child = heroRing;
            cpuRing = SmallRing("CpuRing", "Accent");
            ramRing = SmallRing("RamRing", "Second");

            homeGraph = new AreaGraph(downHistory, upHistory);
            netGraph = new AreaGraph(downHistory, upHistory);
            cpuGraph = new AreaGraph(cpuHistory, null) { FixedMax = 100 };
            ramGraph = new AreaGraph(ramHistory, null) { FixedMax = 100 };
            ramGraph.SetResourceReference(AreaGraph.StrokeProperty, "Second");
            Find<Border>("HomeGraph").Child = homeGraph;
            Find<Border>("NetGraph").Child = netGraph;
            Find<Border>("CpuGraph").Child = cpuGraph;
            Find<Border>("RamGraph").Child = ramGraph;
        }

        Ring SmallRing(string host, string brush)
        {
            var ring = new Ring();
            ring.SetResourceReference(Ring.StrokeProperty, brush);
            ring.SetResourceReference(Ring.TrackProperty, "Track");
            Find<Border>(host).Child = ring;
            return ring;
        }

        void BuildPrayerTiles()
        {
            var list = Find<System.Windows.Controls.Primitives.UniformGrid>("PrayerList");
            for (int i = 0; i < 6; i++)
            {
                var name = tileNames[i] = new TextBlock { FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center };
                name.SetResourceReference(TextBlock.ForegroundProperty, "SubText");
                var time = new TextBlock
                {
                    FontSize = 19,
                    FontWeight = FontWeights.SemiBold,
                    Margin = new Thickness(0, 3, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                var stack = new StackPanel();
                stack.Children.Add(name);
                stack.Children.Add(time);
                if (i == PrayerCalculator.Sunrise) stack.Opacity = 0.65;
                tiles[i] = new Border
                {
                    Child = stack,
                    CornerRadius = new CornerRadius(10),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(2, 10, 2, 10),
                    Margin = new Thickness(3, 0, 3, 0)
                };
                Highlight(i, false);
                tileTimes[i] = time;
                list.Children.Add(tiles[i]);
            }
        }

        void Highlight(int index, bool active)
        {
            tiles[index].SetResourceReference(Border.BackgroundProperty, active ? "AccentSoft" : "Card");
            tiles[index].SetResourceReference(Border.BorderBrushProperty, active ? "Accent" : "CardBorder");
        }

        void BuildNavigation()
        {
            string[] buttons = { "NavHome", "NavSystem", "NavSettings" };
            string[] pages = { "HomePage", "SystemPage", "SettingsPage" };
            for (int i = 0; i < buttons.Length; i++)
            {
                int selected = i;
                Find<RadioButton>(buttons[i]).Checked += delegate
                {
                    for (int p = 0; p < pages.Length; p++)
                        Find<FrameworkElement>(pages[p]).Visibility = p == selected ? Visibility.Visible : Visibility.Collapsed;
                    if (PageChanged != null) PageChanged();
                };
            }
        }

        void BuildSettings()
        {
            // Lists are filled inside ApplyLanguage()
            var city = Find<ComboBox>("CityBox");
            city.SelectionChanged += delegate
            {
                if (refreshingLists || city.SelectedIndex < 0) return;
                settings.City = City.All[city.SelectedIndex].Name;
                Changed();
            };

            var madhab = Find<ComboBox>("MadhabBox");
            madhab.SelectionChanged += delegate
            {
                if (refreshingLists || madhab.SelectedIndex < 0) return;
                settings.Shafi = madhab.SelectedIndex == 1;
                Changed();
            };

            var remind = Find<ComboBox>("RemindBox");
            remind.SelectionChanged += delegate
            {
                if (refreshingLists || remind.SelectedIndex < 0) return;
                settings.RemindBefore = RemindMinutes[remind.SelectedIndex];
                Changed();
            };

            Bind("NotifyCheck", settings.Notifications, v => settings.Notifications = v);
            Bind("SoundCheck", settings.Sound, v => settings.Sound = v);
            Bind("ResourceCheck", settings.ResourceAlerts, v => settings.ResourceAlerts = v);
            Bind("WidgetCheck", settings.Widget, v => { settings.Widget = v; if (v) settings.WidgetOffset = 0; });
            Bind("BitsCheck", settings.Bits, v => settings.Bits = v);
            Bind("AutoStartCheck", AutoStart.Enabled, v => AutoStart.Enabled = v);

            var offsets = Find<StackPanel>("OffsetList");
            for (int i = 0; i < 6; i++) offsets.Children.Add(OffsetRow(i));

            Find<Button>("TestButton").Click += delegate { if (TestNotification != null) TestNotification(); };
            Find<Button>("ExitButton").Click += delegate { if (ExitRequested != null) ExitRequested(); };
        }

        void BuildAzan()
        {
            Bind("AzanCheck", settings.Azan, v => { settings.Azan = v; if (!v) Raise(AzanStopRequested); });
            Bind("FajrSilentCheck", settings.FajrSilent, v => settings.FajrSilent = v);
            BindFile("Azan", "AzanEmpty", () => settings.AzanFile, v => settings.AzanFile = v);
            BindFile("Fajr", "FajrEmpty", () => settings.FajrAzanFile, v => settings.FajrAzanFile = v);
            BindVolume();
            Find<Button>("AzanTest").Click += delegate { Raise(AzanTestRequested); };
            Find<Button>("AzanStop").Click += delegate { Raise(AzanStopRequested); };
        }

        void BuildRamadan()
        {
            Bind("RamadanCheck", settings.RamadanMode, v => settings.RamadanMode = v);

            var sahar = Find<ComboBox>("SaharBox");
            sahar.SelectionChanged += delegate
            {
                if (refreshingLists || sahar.SelectedIndex < 0) return;
                settings.SaharRemind = SaharMinutes[sahar.SelectedIndex];
                Changed();
            };

            var offset = Find<ComboBox>("HijriBox");
            offset.SelectionChanged += delegate
            {
                if (refreshingLists || offset.SelectedIndex < 0) return;
                settings.HijriOffset = offset.SelectedIndex - Hijri.MaxOffset;
                RenderHijriInfo(DateTime.Now);
                Changed();
            };
        }

        void BindVolume()
        {
            var slider = Find<Slider>("VolumeSlider");
            var text = Text("VolumeText");
            slider.Value = settings.AzanVolume;
            text.Text = settings.AzanVolume + "%";
            slider.ValueChanged += delegate
            {
                int value = (int)Math.Round(slider.Value);
                if (value == settings.AzanVolume) return;
                settings.AzanVolume = value;
                text.Text = value + "%";
                Changed();
            };
        }

        static string[] HijriOffsetNames()
        {
            var names = new string[2 * Hijri.MaxOffset + 1];
            for (int d = -Hijri.MaxOffset; d <= Hijri.MaxOffset; d++)
                names[d + Hijri.MaxOffset] = d == 0 ? L.T("NoAdjustment") : L.F("DaysOffset", d.ToString("+0;-0"));
            return names;
        }

        /// <summary>Today's date and the start of Ramadan, so the user can verify the adjustment.</summary>
        void RenderHijriInfo(DateTime now)
        {
            hijriInfoDate = now.Date;
            int offset = settings.HijriOffset;
            string ramadan = Hijri.Month(now, offset) == Hijri.RamadanMonth
                ? L.T("RamadanNow")
                : L.F("RamadanStarts", Hijri.NextRamadanStart(now, offset).ToString("dd.MM.yyyy"));
            Text("HijriInfo").Text = L.F("HijriToday", Hijri.Format(now, offset)) + " " + ramadan + " " + L.T("HijriHint");
        }

        static void Raise(Action handler)
        {
            if (handler != null) handler();
        }

        void BuildLanguage()
        {
            L.Language = settings.Language;
            var box = Find<ComboBox>("LanguageBox");
            foreach (var name in L.LanguageNames) box.Items.Add(name);
            box.SelectedIndex = Array.IndexOf(L.Codes, L.Language);
            box.SelectionChanged += delegate
            {
                settings.Language = L.Language = L.Codes[box.SelectedIndex];
                ApplyLanguage();
                Raise(LanguageChanged);
                Changed();
            };
        }

        /// <summary>Switches all text to the current language without restarting the app.</summary>
        void ApplyLanguage()
        {
            // This updates the {DynamicResource L.*} texts in XAML
            foreach (var key in L.Table.Keys) Window.Resources["L." + key] = L.T(key);

            for (int i = 0; i < 6; i++) tileNames[i].Text = offsetNames[i].Text = L.Prayer(i);
            processHeader.Text = L.T("ProcessName");
            refreshAzanNames();

            refreshingLists = true;
            Fill("CityBox", Array.ConvertAll(City.All, c => L.CityName(c.Name)),
                Array.IndexOf(City.All, City.Find(settings.City)));
            Fill("MadhabBox", new[] { L.T("Hanafi"), L.T("Shafi") }, settings.Shafi ? 1 : 0);
            Fill("RemindBox", Array.ConvertAll(RemindMinutes, m => m == 0 ? L.T("RemindNone") : L.F("Minutes", m)),
                Math.Max(0, Array.IndexOf(RemindMinutes, settings.RemindBefore)));
            Fill("SortBox", new[] { L.T("SortRam"), L.T("SortCpu") },
                Math.Max(0, Find<ComboBox>("SortBox").SelectedIndex));
            Fill("SaharBox", Array.ConvertAll(SaharMinutes, m => m == 0 ? L.T("RemindNone") : L.F("Minutes", m)),
                Math.Max(0, Array.IndexOf(SaharMinutes, settings.SaharRemind)));
            Fill("HijriBox", HijriOffsetNames(), settings.HijriOffset + Hijri.MaxOffset);
            refreshingLists = false;
            RenderHijriInfo(DateTime.Now);
        }

        void Fill(string name, string[] items, int selected)
        {
            var box = Find<ComboBox>(name);
            box.Items.Clear();
            foreach (var item in items) box.Items.Add(item);
            box.SelectedIndex = selected;
        }

        void BindFile(string prefix, string emptyKey, Func<string> get, Action<string> set)
        {
            var label = Text(prefix + "Name");
            Action refresh = () =>
            {
                string file = get();
                if (string.IsNullOrEmpty(file)) label.Text = L.T(emptyKey);
                else label.Text = System.IO.File.Exists(file) ? System.IO.Path.GetFileName(file) : L.T("FileMissing");
                label.ToolTip = string.IsNullOrEmpty(file) ? null : file;
            };
            refreshAzanNames += refresh;
            Find<Button>(prefix + "Pick").Click += delegate
            {
                var dialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = L.T("PickAzanTitle"),
                    Filter = L.T("AudioFiles") + "|*.mp3;*.wav;*.m4a;*.wma"
                };
                if (dialog.ShowDialog(Window) != true) return;
                set(dialog.FileName);
                refresh();
                Changed();
            };
            Find<Button>(prefix + "Clear").Click += delegate
            {
                set("");
                refresh();
                Changed();
            };
        }

        void BuildProcessList()
        {
            var sort = Find<ComboBox>("SortBox");
            sort.SelectionChanged += delegate
            {
                if (refreshingLists) return;
                processAge.Reset();
                if (PageChanged != null) PageChanged();
            };

            var list = Find<StackPanel>("ProcessList");
            list.Children.Add(ProcessRow(
                processHeader = new TextBlock(), new TextBlock { Text = "CPU" }, new TextBlock { Text = "RAM" }, true));
            for (int i = 0; i < ProcessRows; i++)
            {
                processCells[i] = new[]
                {
                    new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis },
                    new TextBlock(),
                    new TextBlock()
                };
                list.Children.Add(ProcessRow(processCells[i][0], processCells[i][1], processCells[i][2], false));
            }
        }

        static UIElement ProcessRow(TextBlock name, TextBlock cpu, TextBlock memory, bool header)
        {
            var row = new Grid { Margin = new Thickness(0, 4, 6, 4) };
            double[] widths = { 0, 52, 70 };
            var cells = new[] { name, cpu, memory };
            for (int i = 0; i < cells.Length; i++)
            {
                row.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = i == 0 ? new GridLength(1, GridUnitType.Star) : new GridLength(widths[i])
                });
                cells[i].FontSize = header ? 11 : 12.5;
                if (i > 0) cells[i].TextAlignment = TextAlignment.Right;
                if (header) cells[i].SetResourceReference(TextBlock.ForegroundProperty, "SubText");
                Grid.SetColumn(cells[i], i);
                row.Children.Add(cells[i]);
            }
            return row;
        }

        /// <summary>Only while the System page is visible, once every 2 seconds.</summary>
        void RenderProcesses()
        {
            if (processAge.IsRunning && processAge.ElapsedMilliseconds < 1900) return;
            var items = processes.Sample();
            processAge.Restart();

            // Sort by RAM until CPU usage has been measured
            bool byCpu = Find<ComboBox>("SortBox").SelectedIndex == 1 && processes.HasCpu;
            items.Sort((a, b) => byCpu ? b.Cpu.CompareTo(a.Cpu) : b.Memory.CompareTo(a.Memory));

            for (int i = 0; i < ProcessRows; i++)
            {
                var cells = processCells[i];
                if (i >= items.Count)
                {
                    cells[0].Text = cells[1].Text = cells[2].Text = "";
                    continue;
                }
                var p = items[i];
                cells[0].Text = p.Count > 1 ? p.Name + " (" + p.Count + ")" : p.Name;
                cells[0].ToolTip = cells[0].Text;
                cells[1].Text = processes.HasCpu ? p.Cpu.ToString("0.0") + "%" : "…";
                cells[2].Text = SystemStats.FormatBytes(p.Memory);
            }
        }

        string Usage(Traffic t)
        {
            return "↓ " + SystemStats.FormatBytes(t.Down) + "  ↑ " + SystemStats.FormatBytes(t.Up);
        }

        UIElement OffsetRow(int index)
        {
            var value = new TextBlock { Width = 42, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            Action refresh = () => value.Text = settings.Offsets[index].ToString("+0;-0;0");
            refresh();
            Func<string, int, Button> step = (label, delta) =>
            {
                var b = new Button { Content = label, Width = 30, Height = 26, Padding = new Thickness(0) };
                b.Click += delegate
                {
                    settings.Offsets[index] = Math.Max(-30, Math.Min(30, settings.Offsets[index] + delta));
                    refresh();
                    Changed();
                };
                return b;
            };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            buttons.Children.Add(step("−", -1));
            buttons.Children.Add(value);
            buttons.Children.Add(step("+", 1));
            DockPanel.SetDock(buttons, Dock.Right);

            var row = new DockPanel { Margin = new Thickness(0, 2, 0, 2) };
            row.Children.Add(buttons);
            row.Children.Add(offsetNames[index] = new TextBlock { VerticalAlignment = VerticalAlignment.Center });
            return row;
        }

        void Bind(string name, bool initial, Action<bool> apply)
        {
            var check = Find<CheckBox>(name);
            check.IsChecked = initial;
            RoutedEventHandler handler = delegate { apply(check.IsChecked == true); Changed(); };
            check.Checked += handler;
            check.Unchecked += handler;
        }

        void Changed()
        {
            if (loading) return;
            settings.Save();
            if (SettingsChanged != null) SettingsChanged();
        }

        /// <summary>Graph history is collected even while the window is hidden (very cheap).</summary>
        public void PushHistory(SystemStats stats)
        {
            cpuHistory.Push(stats.Cpu);
            ramHistory.Push(stats.RamPercent);
            downHistory.Push(stats.DownBytesPerSec);
            upHistory.Push(stats.UpBytesPerSec);
        }

        bool Shown(string page) { return Find<FrameworkElement>(page).Visibility == Visibility.Visible; }

        /// <summary>Only the open page is updated.</summary>
        public void Render(DateTime now, SystemStats stats, DateTime[] today, PrayerStatus status, string countdown, Fast fast)
        {
            if (Shown("HomePage"))
            {
                RenderHome(now, stats, today, status, countdown);
                RenderFast(now, fast);
            }
            else if (Shown("SystemPage")) RenderSystem(stats);
            else if (hijriInfoDate != now.Date) RenderHijriInfo(now);
        }

        void RenderHome(DateTime now, SystemStats stats, DateTime[] today, PrayerStatus status, string countdown)
        {
            int theme = status.Current + 1;
            if (theme != heroTheme)
            {
                heroTheme = theme;
                var brush = new LinearGradientBrush(
                    (Color)ColorConverter.ConvertFromString(HeroColors[theme][0]),
                    (Color)ColorConverter.ConvertFromString(HeroColors[theme][1]), 20);
                brush.Freeze();
                Find<Border>("Hero").Background = brush;
            }

            string next = L.Prayer(status.Next);
            Text("DateText").Text = L.CityName(settings.City) + " · " + now.ToString("dd.MM.yyyy") + " · " +
                                    Hijri.Format(now, settings.HijriOffset);
            Text("CurrentText").Text = (status.Current < 0 ? L.T("BetweenPrayers") : L.F("CurrentPrayer", L.Prayer(status.Current))) +
                                       " · " + L.F("UntilPrayer", next);
            Text("CountdownText").Text = countdown;
            Text("NextText").Text = next + " — " + status.NextTime.ToString("HH:mm");
            Text("ClockText").Text = now.ToString("HH:mm:ss");
            Text("PercentText").Text = L.F("Elapsed", (status.Progress * 100).ToString("0"));
            heroRing.Value = status.Progress;

            for (int i = 0; i < 6; i++)
            {
                tileTimes[i].Text = today[i].ToString("HH:mm");
                Highlight(i, i == status.Current);
            }

            Text("CpuText").Text = stats.Cpu.ToString("0") + "%";
            cpuRing.Value = stats.Cpu / 100;
            Text("CpuDetail").Text = L.F("Cores", Environment.ProcessorCount);
            Text("RamText").Text = stats.RamPercent.ToString("0") + "%";
            ramRing.Value = stats.RamPercent / 100;
            Text("RamDetail").Text = stats.RamUsedGb.ToString("0.0") + " / " + stats.RamTotalGb.ToString("0.0") + " GB";

            Text("NetState").Text = L.T(stats.Online ? "Online" : "Offline");
            Text("DownText").Text = "↓ " + SystemStats.FormatSpeed(stats.DownBytesPerSec, settings.Bits);
            Text("UpText").Text = "↑ " + SystemStats.FormatSpeed(stats.UpBytesPerSec, settings.Bits);
            Text("TrafficText").Text = L.T("Today") + ":  " + Usage(traffic.Day(now)) +
                                       "\n" + L.T("ThisMonth") + ":  " + Usage(traffic.Month(now));
            homeGraph.InvalidateVisual();
        }

        /// <summary>Card shown only during Ramadan (and on the eve of day 1).</summary>
        void RenderFast(DateTime now, Fast fast)
        {
            Find<Border>("RamadanCard").Visibility = fast == null ? Visibility.Collapsed : Visibility.Visible;
            if (fast == null) return;
            Text("RamadanDay").Text = L.F("RamadanDay", fast.Day);
            Text("RamadanTimes").Text = L.F("FastTimes", fast.SaharEnd.ToString("HH:mm"), fast.IftarTime.ToString("HH:mm"));
            Text("RamadanLabel").Text = fast.Label;
            Text("RamadanCountdown").Text = PrayerScheduler.Countdown(fast.Target - now, true);
        }

        void RenderSystem(SystemStats stats)
        {
            Text("CpuBigText").Text = stats.Cpu.ToString("0") + "%";
            Text("RamBigText").Text = stats.RamPercent.ToString("0") + "% · " +
                                      stats.RamUsedGb.ToString("0.0") + " / " + stats.RamTotalGb.ToString("0.0") + " GB";
            Text("NetBigText").Text = "↓ " + SystemStats.FormatSpeed(stats.DownBytesPerSec, settings.Bits) +
                                      "    ↑ " + SystemStats.FormatSpeed(stats.UpBytesPerSec, settings.Bits);
            Text("PeakText").Text = L.T("Peak") + ": ↓ " + SystemStats.FormatSpeed(downHistory.Max, settings.Bits) +
                                    " · ↑ " + SystemStats.FormatSpeed(upHistory.Max, settings.Bits) +
                                    "\n" + L.T("Today") + ": " + Usage(traffic.Day(DateTime.Now)) +
                                    "\n" + L.T("ThisMonth") + ": " + Usage(traffic.Month(DateTime.Now));
            RenderProcesses();
            cpuGraph.InvalidateVisual();
            ramGraph.InvalidateVisual();
            netGraph.InvalidateVisual();
        }
    }
}
