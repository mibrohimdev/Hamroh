using System;
using System.Windows;
using System.Windows.Controls;
using Hamroh.Core.Prayers;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Sections
{
    /// <summary>Manual adjustment of each time, in minutes.</summary>
    sealed class OffsetsSection : SettingsSection
    {
        const int MaxMinutes = 30;

        readonly TextBlock[] names = new TextBlock[PrayerSlot.Count];

        public OffsetsSection(SettingsContext context) : base(context)
        {
            var list = Find<StackPanel>("OffsetList");
            for (int i = 0; i < PrayerSlot.Count; i++) list.Children.Add(Row(i));
        }

        public override void ApplyLanguage()
        {
            base.ApplyLanguage();
            for (int i = 0; i < PrayerSlot.Count; i++) names[i].Text = L.Prayer(i);
        }

        UIElement Row(int index)
        {
            var value = new TextBlock
            {
                Width = 56, FontSize = 17, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            Action refresh = () => value.Text = Settings.Offsets[index].ToString("+0;-0;0");
            refresh();
            Func<string, int, Button> step = (label, delta) =>
            {
                var button = new Button { Content = label, Width = 42, Height = 36, FontSize = 18, Padding = new Thickness(0) };
                button.Click += delegate
                {
                    Settings.Offsets[index] =
                        Math.Max(-MaxMinutes, Math.Min(MaxMinutes, Settings.Offsets[index] + delta));
                    refresh();
                    Commit();
                };
                return button;
            };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal };
            buttons.Children.Add(step("−", -1));
            buttons.Children.Add(value);
            buttons.Children.Add(step("+", 1));
            DockPanel.SetDock(buttons, Dock.Right);

            var row = new DockPanel { Margin = new Thickness(0, 4, 0, 4) };
            row.Children.Add(buttons);
            row.Children.Add(names[index] = new TextBlock { VerticalAlignment = VerticalAlignment.Center });
            return row;
        }
    }
}
