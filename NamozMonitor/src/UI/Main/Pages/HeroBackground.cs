using System.Windows.Controls;
using System.Windows.Media;

namespace NamozMonitor.UI.Main.Pages
{
    /// <summary>The gradient of the countdown card, which follows the time of day.</summary>
    sealed class HeroBackground
    {
        // Between prayers, Fajr, (Sunrise), Dhuhr, Asr, Maghrib, Isha
        static readonly string[][] Colors =
        {
            new[] { "#1D6FB8", "#3FA7C9" },
            new[] { "#2B3A72", "#7A5C99" },
            new[] { "#1D6FB8", "#3FA7C9" },
            new[] { "#0B6B57", "#2E9E7B" },
            new[] { "#9A5B13", "#C98A2B" },
            new[] { "#8E3B46", "#C4663F" },
            new[] { "#141E3C", "#33477A" }
        };

        readonly Border card;
        int applied = int.MinValue;

        public HeroBackground(Border card)
        {
            this.card = card;
        }

        /// <param name="currentPrayer">-1 between prayers.</param>
        public void Show(int currentPrayer)
        {
            int theme = currentPrayer + 1;
            if (theme == applied) return;
            applied = theme;
            var brush = new LinearGradientBrush(Parse(Colors[theme][0]), Parse(Colors[theme][1]), 20);
            brush.Freeze();
            card.Background = brush;
        }

        static Color Parse(string value)
        {
            return (Color)ColorConverter.ConvertFromString(value);
        }
    }
}
