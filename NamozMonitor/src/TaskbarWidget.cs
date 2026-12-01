using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace NamozMonitor
{
    /// <summary>
    /// A mini window that sits on the taskbar next to the clock.
    /// Windows 11 does not allow widgets inside the taskbar, so a transparent
    /// window is placed on top of it.
    /// </summary>
    public sealed class TaskbarWidget : Window
    {
        [StructLayout(LayoutKind.Sequential)]
        struct RECT { public int Left, Top, Right, Bottom; }

        delegate void WinEventProc(IntPtr hook, uint evt, IntPtr hwnd, int idObject, int idChild, uint thread, uint time);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindow(string cls, string title);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);
        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hwnd, int index, int value);
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        static extern bool SetForegroundWindow(IntPtr hwnd);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int GetClassName(IntPtr hwnd, StringBuilder name, int max);
        [DllImport("user32.dll")]
        static extern int GetSystemMetrics(int index);
        [DllImport("user32.dll")]
        static extern IntPtr SetWinEventHook(uint min, uint max, IntPtr module, WinEventProc proc, uint pid, uint tid, uint flags);
        [DllImport("user32.dll")]
        static extern bool UnhookWinEvent(IntPtr hook);

        static readonly IntPtr TopMost = new IntPtr(-1);
        const uint NoSize = 0x1, NoMove = 0x2, NoActivate = 0x10;
        const int ExStyle = -20, ToolWindow = 0x80, NoActivateStyle = 0x08000000;
        const uint ForegroundEvent = 3;

        readonly TextBlock down = Line(), up = Line(), cpu = Line(), ram = Line(), prayer = Line(), left = Line();
        readonly TextBlock downArrow = Arrow("↓"), upArrow = Arrow("↑");
        readonly Border cpuFill = new Border(), ramFill = new Border();
        readonly Border cpuTrack = new Border(), ramTrack = new Border();
        readonly Border prayerBox = new Border(), separator = new Border();
        readonly TaskbarSpace space = new TaskbarSpace();
        readonly FrameworkElement net, load;
        WidgetLevel level = WidgetLevel.Full;
        double speedWidth, loadWidth; // last measured widths, kept while the parts are collapsed
        const double BarWidth = 54;        readonly Border root;
        readonly Settings settings;
        readonly WinEventProc foregroundHandler; // stored so that the GC does not collect it
        IntPtr handle, hook;
        bool pressed, dragging;
        Point pressPoint;
        int offsetAtPress;
        bool? appliedDark;

        public event Action Clicked;

        static TextBlock Line()
        {
            return new TextBlock { FontSize = 11.5, LineHeight = 16, TextTrimming = TextTrimming.None };
        }

        static TextBlock Arrow(string symbol)
        {
            return new TextBlock { Text = symbol, FontSize = 12, FontWeight = FontWeights.Bold, LineHeight = 16, Width = 13 };
        }

        static StackPanel Row(UIElement a, UIElement b)
        {
            var p = new StackPanel { Orientation = Orientation.Horizontal };
            p.Children.Add(a);
            p.Children.Add(b);
            return p;
        }

        static StackPanel Column(double width, UIElement a, UIElement b)
        {
            var p = new StackPanel { MinWidth = width, VerticalAlignment = VerticalAlignment.Center };
            p.Children.Add(a);
            p.Children.Add(b);
            return p;
        }

        /// <summary>Text with a thin load bar under it.</summary>
        static StackPanel Meter(TextBlock label, Border track, Border fill)
        {
            label.LineHeight = 14;
            fill.HorizontalAlignment = HorizontalAlignment.Left;
            fill.CornerRadius = new CornerRadius(1);
            track.CornerRadius = new CornerRadius(1);
            track.Height = 2;
            track.Width = BarWidth;
            track.HorizontalAlignment = HorizontalAlignment.Left;
            track.Child = fill;
            var p = new StackPanel();
            p.Children.Add(label);
            p.Children.Add(track);
            return p;
        }
        public TaskbarWidget(Settings settings)
        {
            this.settings = settings;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            ShowInTaskbar = false;
            ShowActivated = false;
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            Topmost = true;
            Left = -10000;
            Top = -10000;
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");
            System.Windows.Documents.Typography.SetNumeralAlignment(this, FontNumeralAlignment.Tabular);

            var panel = new StackPanel { Orientation = Orientation.Horizontal };
            // Fixed minimum width, so the widget does not "jump" when numbers change
            net = Column(80, Row(downArrow, down), Row(upArrow, up));
            net.Margin = new Thickness(4, 0, 6, 0);
            load = Column(BarWidth, Meter(cpu, cpuTrack, cpuFill), Meter(ram, ramTrack, ramFill));
            load.Margin = new Thickness(0, 0, 8, 0);
            separator.Width = 1;
            separator.Margin = new Thickness(0, 7, 8, 7);
            prayer.FontWeight = FontWeights.SemiBold;
            prayerBox.Child = Column(62, prayer, left);
            prayerBox.CornerRadius = new CornerRadius(5);
            prayerBox.Padding = new Thickness(8, 1, 8, 1);
            panel.Children.Add(net);
            panel.Children.Add(load);
            panel.Children.Add(separator);
            panel.Children.Add(prayerBox);

            // Alpha = 1: invisible, but still receives mouse clicks
            root = new Border
            {
                Child = panel,
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(3, 2, 3, 2),
                Background = new SolidColorBrush(Color.FromArgb(1, 128, 128, 128))
            };            Content = root;
            Background = Brushes.Transparent;

            root.MouseEnter += delegate { root.Background = new SolidColorBrush(Color.FromArgb(24, 128, 128, 128)); };
            root.MouseLeave += delegate { root.Background = new SolidColorBrush(Color.FromArgb(1, 128, 128, 128)); };
            root.MouseLeftButtonDown += OnPress;
            root.MouseMove += OnDrag;
            root.MouseLeftButtonUp += OnRelease;
            root.PreviewMouseRightButtonDown += delegate { SetForegroundWindow(handle); };

            foregroundHandler = delegate { if (IsVisible) Raise(); };
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            handle = new WindowInteropHelper(this).Handle;
            SetWindowLong(handle, ExStyle, GetWindowLong(handle, ExStyle) | ToolWindow | NoActivateStyle);
            // Keeps the widget from ending up under the taskbar when the taskbar is clicked
            hook = SetWinEventHook(ForegroundEvent, ForegroundEvent, IntPtr.Zero, foregroundHandler, 0, 0, 0);
        }

        protected override void OnClosed(EventArgs e)
        {
            if (hook != IntPtr.Zero) UnhookWinEvent(hook);
            base.OnClosed(e);
        }

        void OnPress(object sender, MouseButtonEventArgs e)
        {
            pressed = true;
            dragging = false;
            pressPoint = PointToScreen(e.GetPosition(this));
            offsetAtPress = settings.WidgetOffset;
            root.CaptureMouse();
        }

        void OnDrag(object sender, MouseEventArgs e)
        {
            if (!pressed) return;
            double dx = PointToScreen(e.GetPosition(this)).X - pressPoint.X;
            if (!dragging && Math.Abs(dx) < 6) return;
            dragging = true;
            settings.WidgetOffset = Math.Max(0, offsetAtPress - (int)dx);
            Reposition();
        }

        void OnRelease(object sender, MouseButtonEventArgs e)
        {
            if (!pressed) return;
            pressed = false;
            root.ReleaseMouseCapture();
            if (dragging) settings.Save();
            else if (Clicked != null) Clicked();
        }

        static SolidColorBrush Rgb(byte r, byte g, byte b) { return new SolidColorBrush(Color.FromRgb(r, g, b)); }

        void ApplyColors(bool dark)
        {
            Foreground = dark ? Brushes.White : Brushes.Black;
            var blue = dark ? Rgb(96, 205, 255) : Rgb(0, 95, 184);
            var green = dark ? Rgb(94, 214, 160) : Rgb(14, 138, 92);
            byte tone = dark ? (byte)255 : (byte)0;
            var track = new SolidColorBrush(Color.FromArgb(45, tone, tone, tone));
            downArrow.Foreground = blue;
            upArrow.Foreground = green;
            cpuFill.Background = blue;
            ramFill.Background = green;
            cpuTrack.Background = track;
            ramTrack.Background = track;
            separator.Background = track;
            prayerBox.Background = new SolidColorBrush(Color.FromArgb(dark ? (byte)34 : (byte)40, 40, 190, 130));
        }

        public void SetValues(string downText, string upText, double cpuPercent, double ramPercent, string prayerText, string leftText)
        {
            bool dark = Theme.TaskbarDark;
            if (appliedDark != dark)
            {
                appliedDark = dark;
                ApplyColors(dark);
            }
            Update(down, downText);
            Update(up, upText);
            Update(cpu, "CPU " + cpuPercent.ToString("0") + "%");
            Update(ram, "RAM " + ramPercent.ToString("0") + "%");
            cpuFill.Width = Math.Round(BarWidth * cpuPercent / 100);
            ramFill.Width = Math.Round(BarWidth * ramPercent / 100);
            Update(prayer, prayerText);
            Update(left, leftText);
        }
        static void Update(TextBlock t, string value)
        {
            if (t.Text != value) t.Text = value;
        }

        public void Reposition()
        {
            if (handle == IntPtr.Zero) return;
            IntPtr taskbar = FindWindow("Shell_TrayWnd", null);
            RECT bar, own;
            if (taskbar == IntPtr.Zero || !GetWindowRect(taskbar, out bar) || !GetWindowRect(handle, out own)) return;

            int screenHeight = GetSystemMetrics(1);
            // Hidden during a full-screen app (video, game) or when the taskbar is hidden
            bool hide = bar.Top >= screenHeight - 4 || IsFullScreenAppActive();
            if (hide)
            {
                MoveAway();
                return;
            }

            int rightEdge = bar.Right - 300;
            IntPtr notify = FindWindowEx(taskbar, IntPtr.Zero, "TrayNotifyWnd", null);
            RECT tray;
            if (notify != IntPtr.Zero && GetWindowRect(notify, out tray) && tray.Left > bar.Left) rightEdge = tray.Left;

            space.Refresh(taskbar, (bar.Left + bar.Right) / 2.0, rightEdge);
            rightEdge = (int)Math.Min(rightEdge, space.WidgetsLeft);
            // The widget never goes further left than the last app button
            int leftLimit = (int)Math.Max(bar.Left, space.AppsRight + 4);

            FitInto(rightEdge - 4 - leftLimit);
            if (level == WidgetLevel.Hidden)
            {
                MoveAway();
                return;
            }
            Opacity = 1;
            IsHitTestVisible = true;
            if (!GetWindowRect(handle, out own)) return; // the size may have just changed

            int width = own.Right - own.Left, height = own.Bottom - own.Top;
            // While dragging, the offset stops at the limit, so that dragging back responds at once
            if (dragging && pressed)
                settings.WidgetOffset = Math.Max(0, Math.Min(settings.WidgetOffset, rightEdge - width - 4 - leftLimit));
            int x = Math.Max(leftLimit, rightEdge - width - 4 - settings.WidgetOffset);
            int y = bar.Top + (bar.Bottom - bar.Top - height) / 2;
            SetWindowPos(handle, TopMost, x, y, 0, 0, NoSize | NoActivate);
        }

        void MoveAway()
        {
            Opacity = 0;
            IsHitTestVisible = false;
            SetWindowPos(handle, TopMost, -10000, -10000, 0, 0, NoSize | NoActivate);
        }

        /// <summary>Drops the less important parts until the widget fits into the free pixels.</summary>
        void FitInto(int freePixels)
        {
            var source = PresentationSource.FromVisual(this);
            if (source == null) return;
            UpdateLayout();
            if (net.Visibility == Visibility.Visible) speedWidth = net.DesiredSize.Width;
            if (load.Visibility == Visibility.Visible) loadWidth = load.DesiredSize.Width + separator.DesiredSize.Width;

            double fullWidth = root.DesiredSize.Width
                + (net.Visibility == Visibility.Visible ? 0 : speedWidth)
                + (load.Visibility == Visibility.Visible ? 0 : loadWidth);
            double free = freePixels / source.CompositionTarget.TransformToDevice.M11;
            var fitted = TaskbarSpace.Fit(free, fullWidth, speedWidth, loadWidth);
            if (fitted == level) return;

            level = fitted;
            net.Visibility = level == WidgetLevel.Full ? Visibility.Visible : Visibility.Collapsed;
            var loadVisibility = level <= WidgetLevel.NoSpeed ? Visibility.Visible : Visibility.Collapsed;
            load.Visibility = loadVisibility;
            separator.Visibility = loadVisibility;
            UpdateLayout();
        }

        void Raise()
        {
            if (Opacity > 0) SetWindowPos(handle, TopMost, 0, 0, 0, 0, NoSize | NoMove | NoActivate);
        }

        bool IsFullScreenAppActive()
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero || fg == handle) return false;
            var name = new StringBuilder(64);
            GetClassName(fg, name, name.Capacity);
            string cls = name.ToString();
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" || cls == "XamlExplorerHostIslandWindow") return false;
            RECT r;
            if (!GetWindowRect(fg, out r)) return false;
            return r.Left <= 0 && r.Top <= 0 && r.Right >= GetSystemMetrics(0) && r.Bottom >= GetSystemMetrics(1);
        }
    }
}
