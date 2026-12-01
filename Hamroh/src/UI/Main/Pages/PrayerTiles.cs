using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Hamroh.Core.Prayers;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>The row with today's times; the current and the next one are marked.</summary>
    sealed class PrayerTiles : ILocalized
    {
        readonly Border[] tiles = new Border[PrayerSlot.Count];
        readonly TextBlock[] names = new TextBlock[PrayerSlot.Count], times = new TextBlock[PrayerSlot.Count];

        readonly TextBlock[] marks = new TextBlock[PrayerSlot.Count];

        public PrayerTiles(UniformGrid host)
        {
            for (int i = 0; i < PrayerSlot.Count; i++)
            {
                names[i] = new TextBlock { FontSize = 15, HorizontalAlignment = HorizontalAlignment.Center };
                names[i].SetResourceReference(TextBlock.ForegroundProperty, "SubText");
                times[i] = new TextBlock
                {
                    FontSize = 26,
                    FontWeight = FontWeights.SemiBold,
                    Margin = new Thickness(0, 2, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                marks[i] = new TextBlock
                {
                    FontSize = 13, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center
                };
                marks[i].SetResourceReference(TextBlock.ForegroundProperty, "AccentText");
                var stack = new StackPanel();
                stack.Children.Add(names[i]);
                stack.Children.Add(times[i]);
                stack.Children.Add(marks[i]);
                if (i == PrayerSlot.Sunrise) stack.Opacity = 0.75;
                tiles[i] = new Border
                {
                    Child = stack,
                    CornerRadius = new CornerRadius(12),
                    BorderThickness = new Thickness(2),
                    Padding = new Thickness(2, 9, 2, 7),
                    Margin = new Thickness(4, 0, 4, 0)
                };
                Highlight(i, false, false);
                host.Children.Add(tiles[i]);
            }
        }

        public void ApplyLanguage()
        {
            for (int i = 0; i < PrayerSlot.Count; i++) names[i].Text = L.Prayer(i);
        }

        public void Show(DateTime[] today, int current, int next)
        {
            for (int i = 0; i < PrayerSlot.Count; i++)
            {
                times[i].Text = today[i].ToString("HH:mm");
                marks[i].Text = i == current ? L.T("TileNow") : i == next ? L.T("TileNext") : " ";
                Highlight(i, i == current, i == next);
            }
        }

        void Highlight(int index, bool active, bool next)
        {
            tiles[index].SetResourceReference(Border.BackgroundProperty, active ? "AccentSoft" : "Card");
            tiles[index].SetResourceReference(Border.BorderBrushProperty, active || next ? "Accent" : "CardBorder");
        }
    }
}
