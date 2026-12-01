using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Localization;

namespace NamozMonitor.UI.Main.Pages
{
    /// <summary>The row with today's times; the current prayer is highlighted.</summary>
    sealed class PrayerTiles : ILocalized
    {
        readonly Border[] tiles = new Border[PrayerSlot.Count];
        readonly TextBlock[] names = new TextBlock[PrayerSlot.Count], times = new TextBlock[PrayerSlot.Count];

        public PrayerTiles(UniformGrid host)
        {
            for (int i = 0; i < PrayerSlot.Count; i++)
            {
                names[i] = new TextBlock { FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center };
                names[i].SetResourceReference(TextBlock.ForegroundProperty, "SubText");
                times[i] = new TextBlock
                {
                    FontSize = 19,
                    FontWeight = FontWeights.SemiBold,
                    Margin = new Thickness(0, 3, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                var stack = new StackPanel();
                stack.Children.Add(names[i]);
                stack.Children.Add(times[i]);
                if (i == PrayerSlot.Sunrise) stack.Opacity = 0.65;
                tiles[i] = new Border
                {
                    Child = stack,
                    CornerRadius = new CornerRadius(10),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(2, 10, 2, 10),
                    Margin = new Thickness(3, 0, 3, 0)
                };
                Highlight(i, false);
                host.Children.Add(tiles[i]);
            }
        }

        public void ApplyLanguage()
        {
            for (int i = 0; i < PrayerSlot.Count; i++) names[i].Text = L.Prayer(i);
        }

        public void Show(DateTime[] today, int current)
        {
            for (int i = 0; i < PrayerSlot.Count; i++)
            {
                times[i].Text = today[i].ToString("HH:mm");
                Highlight(i, i == current);
            }
        }

        void Highlight(int index, bool active)
        {
            tiles[index].SetResourceReference(Border.BackgroundProperty, active ? "AccentSoft" : "Card");
            tiles[index].SetResourceReference(Border.BorderBrushProperty, active ? "Accent" : "CardBorder");
        }
    }
}
