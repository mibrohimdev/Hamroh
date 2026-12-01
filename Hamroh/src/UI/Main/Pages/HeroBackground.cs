using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>The gradient of the countdown card, which follows the time of day.</summary>
    sealed class HeroBackground
    {
        // Between prayers, Fajr, (Sunrise), Dhuhr, Asr, Maghrib, Isha.
        // White text must be readable on every color here
        internal static readonly string[][] Gradients =
        {
            new[] { "#1D6FB8", "#2F7D98" },
            new[] { "#2B3A72", "#7A5C99" },
            new[] { "#1D6FB8", "#2F7D98" },
            new[] { "#0B6B57", "#257F63" },
            new[] { "#9A5B13", "#9C6A20" },
            new[] { "#8E3B46", "#AE5937" },
            new[] { "#141E3C", "#33477A" }
        };

        readonly Border card;
        int applied = int.MinValue;
        bool appliedHighContrast;

        public HeroBackground(Border card)
        {
            this.card = card;
        }

        /// <param name="currentPrayer">-1 between prayers.</param>
        public void Show(int currentPrayer, bool highContrast)
        {
            int theme = currentPrayer + 1;
            if (theme == applied && highContrast == appliedHighContrast) return;
            applied = theme;
            appliedHighContrast = highContrast;
            card.BorderThickness = new Thickness(highContrast ? 1 : 0);
            if (highContrast)
            {
                card.SetResourceReference(Border.BackgroundProperty, "Card");
                card.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
                return;
            }
            var brush = new LinearGradientBrush(Parse(Gradients[theme][0]), Parse(Gradients[theme][1]), 20);
            brush.Freeze();
            card.Background = brush;
        }

        static Color Parse(string value)
        {
            return (Color)ColorConverter.ConvertFromString(value);
        }
    }
}
