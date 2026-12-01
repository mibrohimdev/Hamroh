using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NamozMonitor.Core.Notifications;
using NamozMonitor.Infrastructure.Platform;
using NamozMonitor.UI.Common;
using NamozMonitor.UI.Theming;

namespace NamozMonitor.UI.Notifications
{
    /// <summary>
    /// The app's own notification banner in the bottom-right corner. Windows may accept a toast
    /// and still not show its banner, so the text is not left to the system.
    /// </summary>
    public sealed class PopupWindow : OverlayWindow
    {
        const int MaxOpen = 3;
        const double Gap = 4;
        static readonly TimeSpan ShortLife = TimeSpan.FromSeconds(10);

        // Oldest first; the newest one is at the bottom of the screen
        static readonly List<PopupWindow> open = new List<PopupWindow>();

        readonly DispatcherTimer timer = new DispatcherTimer();
        readonly DateTime closeAt;
        readonly string tag;

        /// <summary>
        /// A banner that stays is closed by the user or when it expires; others close on their own.
        /// </summary>
        public static PopupWindow Display(Notification notification, Action clicked)
        {
            if (notification.Tag != null)
                foreach (var old in open.ToArray())
                    if (old.tag == notification.Tag) old.Close();
            while (open.Count >= MaxOpen) open[0].Close();

            var popup = new PopupWindow(notification, clicked);
            open.Add(popup);
            popup.Show();
            Arrange();
            return popup;
        }

        public static int OpenCount { get { return open.Count; } }

        public static void CloseAll()
        {
            foreach (var popup in open.ToArray()) popup.Close();
        }

        PopupWindow(Notification notification, Action clicked)
        {
            tag = notification.Tag;
            closeAt = !notification.Stay ? DateTime.Now + ShortLife : notification.Expires ?? DateTime.MaxValue;

            SizeToContent = SizeToContent.Height;
            Width = 380;
            Title = notification.Title;
            Content = Build(notification.Title, notification.Body, clicked);

            SizeChanged += delegate { Arrange(); };
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += delegate { if (DateTime.Now >= closeAt) Close(); };
            timer.Start();
            Closed += delegate
            {
                timer.Stop();
                open.Remove(this);
                Arrange();
            };
        }

        UIElement Build(string title, string body, Action clicked)
        {
            bool dark = SystemAppearance.AppsDark;
            var text = Paint.Brush(dark ? Colors.White : Color.FromRgb(26, 26, 26));
            var subText = Paint.Brush(dark ? Color.FromRgb(200, 200, 200) : Color.FromRgb(80, 80, 80));

            var lines = new StackPanel();
            lines.Children.Add(new TextBlock { Text = "Namoz Monitor", FontSize = 12, Foreground = subText });
            lines.Children.Add(new TextBlock
            {
                Text = title, FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = text,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 2)
            });
            lines.Children.Add(new TextBlock
            {
                Text = body, FontSize = 13, Foreground = subText, TextWrapping = TextWrapping.Wrap
            });

            var close = new TextBlock
            {
                Text = "✕", FontSize = 13, Foreground = subText, Background = Brushes.Transparent,
                Padding = new Thickness(8, 0, 0, 8), VerticalAlignment = VerticalAlignment.Top,
                Cursor = Cursors.Hand
            };
            close.MouseLeftButtonUp += (s, e) => { e.Handled = true; Close(); };

            var panel = new DockPanel();
            DockPanel.SetDock(close, Dock.Right);
            panel.Children.Add(close);
            panel.Children.Add(lines);

            var card = new Border
            {
                Background = Paint.Brush(dark ? Color.FromRgb(44, 44, 44) : Color.FromRgb(249, 249, 249)),
                BorderBrush = Paint.Brush(dark ? Color.FromRgb(70, 70, 70) : Color.FromRgb(204, 204, 204)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16, 12, 14, 14),
                Margin = new Thickness(8, Gap, 12, Gap),
                Cursor = Cursors.Hand,
                Child = panel
            };
            card.MouseLeftButtonUp += delegate
            {
                Close();
                if (clicked != null) clicked();
            };
            return card;
        }

        static void Arrange()
        {
            var area = SystemParameters.WorkArea;
            double bottom = area.Bottom - Gap;
            for (int i = open.Count - 1; i >= 0; i--)
            {
                bottom -= open[i].ActualHeight;
                open[i].Left = area.Right - open[i].Width;
                open[i].Top = bottom;
            }
        }
    }
}
