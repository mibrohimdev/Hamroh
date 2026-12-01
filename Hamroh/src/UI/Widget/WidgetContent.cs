using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Hamroh.UI.Widget
{
    /// <summary>The visual tree of the widget: network speed, load meters and the next prayer.</summary>
    sealed class WidgetContent : Border
    {
        const double BarWidth = 54;

        readonly TextBlock down = Line(), up = Line(), cpu = Line(), ram = Line(), prayer = Line(), left = Line();
        readonly TextBlock downArrow = Arrow("↓"), upArrow = Arrow("↑");
        readonly Border cpuFill = new Border(), ramFill = new Border();
        readonly Border cpuTrack = new Border(), ramTrack = new Border();
        readonly Border prayerBox = new Border(), separator = new Border();
        readonly FrameworkElement net, load;
        double speedWidth, loadWidth; // last measured widths, kept while the parts are collapsed

        public WidgetLevel Level { get; private set; }

        public WidgetContent()
        {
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

            Child = panel;
            CornerRadius = new CornerRadius(6);
            Padding = new Thickness(3, 2, 3, 2);
            Highlight(false);
            MouseEnter += delegate { Highlight(true); };
            MouseLeave += delegate { Highlight(false); };
        }

        /// <summary>The part that contains an element of the widget.</summary>
        public WidgetPart PartOf(object element)
        {
            for (var at = element as DependencyObject; at != null && at != this; at = VisualTreeHelper.GetParent(at))
            {
                if (at == net) return WidgetPart.Network;
                if (at == load) return WidgetPart.Load;
                if (at == prayerBox) return WidgetPart.Prayer;
            }
            return WidgetPart.Other;
        }

        void Highlight(bool hover)
        {
            // Alpha = 1: invisible, but still receives mouse clicks
            Background = new SolidColorBrush(Color.FromArgb(hover ? (byte)24 : (byte)1, 128, 128, 128));
        }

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

        static SolidColorBrush Rgb(byte r, byte g, byte b) { return new SolidColorBrush(Color.FromRgb(r, g, b)); }

        /// <summary>The text color is inherited from the window, so the caller sets that one.</summary>
        public void ApplyColors(bool dark)
        {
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

        public void SetValues(WidgetValues values)
        {
            Update(down, values.Down);
            Update(up, values.Up);
            Update(cpu, "CPU " + values.CpuPercent.ToString("0") + "%");
            Update(ram, "RAM " + values.RamPercent.ToString("0") + "%");
            cpuFill.Width = Math.Round(BarWidth * values.CpuPercent / 100);
            ramFill.Width = Math.Round(BarWidth * values.RamPercent / 100);
            Update(prayer, values.Prayer);
            Update(left, values.TimeLeft);
        }

        static void Update(TextBlock t, string value)
        {
            if (t.Text != value) t.Text = value;
        }

        /// <summary>Drops the less important parts until the widget fits into the free width (in DIPs).</summary>
        public void FitInto(double free)
        {
            UpdateLayout();
            if (net.Visibility == Visibility.Visible) speedWidth = net.DesiredSize.Width;
            if (load.Visibility == Visibility.Visible) loadWidth = load.DesiredSize.Width + separator.DesiredSize.Width;

            double fullWidth = DesiredSize.Width
                + (net.Visibility == Visibility.Visible ? 0 : speedWidth)
                + (load.Visibility == Visibility.Visible ? 0 : loadWidth);
            var fitted = TaskbarSpace.Fit(free, fullWidth, speedWidth, loadWidth);
            if (fitted == Level) return;

            Level = fitted;
            net.Visibility = Level == WidgetLevel.Full ? Visibility.Visible : Visibility.Collapsed;
            var loadVisibility = Level <= WidgetLevel.NoSpeed ? Visibility.Visible : Visibility.Collapsed;
            load.Visibility = loadVisibility;
            separator.Visibility = loadVisibility;
            UpdateLayout();
        }
    }
}
