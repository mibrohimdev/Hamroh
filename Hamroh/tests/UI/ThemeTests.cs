using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Hamroh.UI.Main.Pages;
using Hamroh.UI.Theming;

namespace Hamroh.Tests
{
    /// <summary>Colors must stay readable, whatever accent color the user has chosen.</summary>
    static class ThemeTests
    {
        // The Windows defaults, then very light, very dark and middle colors
        static readonly Color[] Accents =
        {
            Color.FromRgb(0, 120, 212), Color.FromRgb(255, 185, 0), Color.FromRgb(255, 255, 0),
            Color.FromRgb(232, 17, 35), Color.FromRgb(16, 124, 16), Color.FromRgb(136, 23, 152),
            Color.FromRgb(118, 118, 118), Colors.White, Colors.Black
        };

        static Color Brush(ResourceDictionary resources, string key)
        {
            return ((SolidColorBrush)resources[key]).Color;
        }

        static Color Over(Color top, Color bottom)
        {
            double share = top.A / 255.0;
            return Color.FromRgb(
                (byte)Math.Round(top.R * share + bottom.R * (1 - share)),
                (byte)Math.Round(top.G * share + bottom.G * (1 - share)),
                (byte)Math.Round(top.B * share + bottom.B * (1 - share)));
        }

        static void Readable(Color text, Color background, string what)
        {
            double ratio = Theme.Contrast(text, background);
            Assert.True(ratio >= Theme.TextContrast, what + ": " + ratio.ToString("0.00"));
        }

        [Test]
        static void ContrastFollowsTheWcagRatio()
        {
            Assert.True(Math.Abs(Theme.Contrast(Colors.Black, Colors.White) - 21) < 0.01, "21");
            Assert.True(Math.Abs(Theme.Contrast(Colors.White, Colors.White) - 1) < 0.01, "1");
        }

        [Test]
        static void TextIsReadableInBothModesWithAnyAccent()
        {
            foreach (var dark in new[] { true, false })
            foreach (var accent in Accents)
            {
                var r = new ResourceDictionary();
                Theme.ApplyPalette(r, dark, accent);
                var window = dark ? Color.FromRgb(32, 32, 32) : Color.FromRgb(243, 243, 243);
                var card = Over(Brush(r, "Card"), window);
                var backgrounds = new[]
                {
                    card, Over(Brush(r, "AccentSoft"), card), Over(Brush(r, "ControlHover"), card)
                };
                string name = (dark ? "dark " : "light ") + accent;
                foreach (var background in backgrounds)
                {
                    Readable(Brush(r, "AccentText"), background, "AccentText " + name);
                    Readable(Brush(r, "Text"), background, "Text " + name);
                }
                foreach (var key in new[] { "SubText", "Second", "Danger" })
                    Readable(Brush(r, key), card, key + " " + name);
                Readable(Brush(r, "OnAccent"), accent, "OnAccent " + name);
            }
        }

        [Test]
        static void CountdownCardTextIsReadableOnEveryGradient()
        {
            // A color between two that pass is never lighter than the lighter of them
            foreach (var gradient in HeroBackground.Gradients)
            foreach (var end in gradient)
                Readable(Colors.White, (Color)ColorConverter.ConvertFromString(end), end);
        }

        [Test]
        static void HighContrastDefinesTheSameKeys()
        {
            var normal = new ResourceDictionary();
            Theme.ApplyPalette(normal, true, Accents[0]);
            var high = new ResourceDictionary();
            Theme.ApplyHighContrast(high);
            Assert.Equal(Keys(normal), Keys(high));
            Assert.Equal(SystemColors.WindowTextColor, Brush(high, "Text"));
            Assert.Equal(SystemColors.WindowColor, Brush(high, "Card"));
            // Text lies on the tab strip, so it must not use the gray of the progress tracks
            Assert.Equal(SystemColors.WindowColor, Brush(high, "TabStrip"));
            Assert.Equal(SystemColors.HighlightColor, Brush(high, "Accent"));
            Assert.Equal(SystemColors.HighlightTextColor, Brush(high, "OnAccent"));
        }

        static string Keys(ResourceDictionary resources)
        {
            return string.Join(",", resources.Keys.Cast<string>().OrderBy(k => k));
        }
    }
}
