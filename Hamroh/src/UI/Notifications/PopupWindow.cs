using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Hamroh.Core.Notifications;
using Hamroh.Infrastructure.Platform;
using Hamroh.UI.Common;
using Hamroh.UI.Theming;

namespace Hamroh.UI.Notifications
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
            Width = 440;
            Title = notification.Title;
            Content = Build(notification, clicked);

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

        UIElement Build(Notification notification, Action clicked)
        {
            string title = notification.Title, body = notification.Body;
            bool dark = SystemAppearance.AppsDark;
            bool highContrast = SystemParameters.HighContrast;
            Brush text = highContrast ? SystemColors.WindowTextBrush
                : Paint.Brush(dark ? Colors.White : Color.FromRgb(26, 26, 26));
            Brush subText = highContrast ? SystemColors.WindowTextBrush
                : Paint.Brush(dark ? Color.FromRgb(200, 200, 200) : Color.FromRgb(80, 80, 80));

            var lines = new StackPanel();
            lines.Children.Add(new TextBlock { Text = "Hamroh", FontSize = 13, Foreground = subText });
            lines.Children.Add(new TextBlock
            {
                Text = title, FontSize = 18, FontWeight = FontWeights.SemiBold, Foreground = text,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 2)
            });
            lines.Children.Add(new TextBlock
            {
                Text = body, FontSize = 15, Foreground = subText, TextWrapping = TextWrapping.Wrap
            });
            if (notification.Actions.Count > 0)
            {
                var buttons = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
                for (int i = 0; i < notification.Actions.Count; i++)
                    buttons.Children.Add(ActionButton(notification.Actions[i], i == 0, dark, text));
                lines.Children.Add(buttons);
            }

            var close = new TextBlock
            {
                Text = "✕", FontSize = 16, Foreground = subText, Background = Brushes.Transparent,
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
                Background = highContrast ? SystemColors.WindowBrush
                    : Paint.Brush(dark ? Color.FromRgb(44, 44, 44) : Color.FromRgb(249, 249, 249)),
                BorderBrush = highContrast ? SystemColors.WindowTextBrush
                    : Paint.Brush(dark ? Color.FromRgb(70, 70, 70) : Color.FromRgb(204, 204, 204)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(18, 14, 16, 16),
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

        /// <summary>The banner has no style sheet, so its buttons are drawn here.</summary>
        UIElement ActionButton(NotificationAction action, bool primary, bool dark, Brush text)
        {
            bool highContrast = SystemParameters.HighContrast;
            var accent = highContrast ? SystemColors.HighlightColor : SystemAppearance.Accent(dark);
            var plain = highContrast ? SystemColors.WindowColor
                : dark ? Color.FromRgb(68, 68, 68) : Color.FromRgb(228, 228, 228);
            var button = new Border
            {
                Background = Paint.Brush(primary ? accent : plain),
                BorderBrush = highContrast ? SystemColors.WindowTextBrush : null,
                BorderThickness = new Thickness(highContrast ? 1 : 0),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(11, 8, 11, 8),
                Margin = new Thickness(0, 0, 6, 6),
                Cursor = Cursors.Hand,
                Child = new TextBlock
                {
                    Text = action.Label, FontSize = 14,
                    Foreground = !primary ? text
                        : highContrast ? SystemColors.HighlightTextBrush : Paint.Brush(Theme.TextOn(accent))
                }
            };
            button.MouseLeftButtonUp += (s, e) =>
            {
                // Otherwise the click would also open the main window
                e.Handled = true;
                Close();
                action.Run();
            };
            return button;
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
