using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Hamroh.Infrastructure.Platform;

namespace Hamroh.UI.Theming
{
    /// <summary>Windows 11 look: light/dark mode, accent color, Mica backdrop, high contrast.</summary>
    public static class Theme
    {
        [StructLayout(LayoutKind.Sequential)]
        struct MARGINS { public int Left, Right, Top, Bottom; }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("dwmapi.dll")]
        static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS margins);

        const int UseDarkMode = 20, BackdropType = 38, NoBackdrop = 1, MicaBackdrop = 2;
        /// <summary>The WCAG minimum for text of a normal size.</summary>
        public const double TextContrast = 4.5;

        static bool MicaSupported { get { return Environment.OSVersion.Version.Build >= 22621; } }

        static void Set(ResourceDictionary resources, string key, Color color)
        {
            resources[key] = Paint.Brush(color);
        }

        static Color Argb(byte a, byte r, byte g, byte b) { return Color.FromArgb(a, r, g, b); }

        public static void Apply(Window window)
        {
            bool dark = SystemAppearance.AppsDark;
            bool highContrast = SystemParameters.HighContrast;
            if (highContrast) ApplyHighContrast(window.Resources);
            else ApplyPalette(window.Resources, dark, SystemAppearance.Accent(dark));
            ApplyFrame(window, dark, highContrast);
        }

        /// <summary>The brush keys that XAML refers to with DynamicResource.</summary>
        public static void ApplyPalette(ResourceDictionary r, bool dark, Color accent)
        {
            Set(r, "Text", dark ? Argb(255, 245, 245, 245) : Argb(255, 20, 20, 20));
            Set(r, "SubText", dark ? Argb(255, 200, 200, 200) : Argb(255, 74, 74, 74));
            // Cards are almost opaque, so that the wallpaper behind Mica does not lower the contrast
            Set(r, "Card", dark ? Argb(235, 45, 45, 45) : Argb(245, 255, 255, 255));
            Set(r, "CardBorder", dark ? Argb(28, 255, 255, 255) : Argb(30, 0, 0, 0));
            Set(r, "Sidebar", dark ? Argb(50, 0, 0, 0) : Argb(110, 255, 255, 255));
            Set(r, "Control", dark ? Argb(255, 60, 60, 60) : Argb(255, 246, 246, 246));
            Set(r, "ControlBorder", dark ? Argb(45, 255, 255, 255) : Argb(55, 0, 0, 0));
            Set(r, "ControlHover", dark ? Argb(34, 255, 255, 255) : Argb(18, 0, 0, 0));
            Set(r, "RowAlt", dark ? Argb(10, 255, 255, 255) : Argb(8, 0, 0, 0));
            Set(r, "Popup", dark ? Argb(255, 48, 48, 48) : Argb(255, 252, 252, 252));
            Set(r, "Track", dark ? Argb(26, 255, 255, 255) : Argb(18, 0, 0, 0));
            Set(r, "TabStrip", dark ? Argb(26, 255, 255, 255) : Argb(18, 0, 0, 0));
            Set(r, "Accent", accent);
            Set(r, "Second", dark ? Argb(255, 94, 214, 160) : Argb(255, 11, 118, 78));
            var soft = Color.FromArgb(48, accent.R, accent.G, accent.B);
            Set(r, "AccentSoft", soft);
            Set(r, "AccentText", AccentText(dark, accent));
            Set(r, "HeroText", Colors.White);
            Set(r, "HeroTrack", Argb(60, 255, 255, 255));
            Set(r, "OnAccent", TextOn(accent));
            Set(r, "Danger", dark ? Argb(255, 255, 153, 143) : Argb(255, 179, 38, 30));
        }

        /// <summary>
        /// The same keys filled with the colors the user chose in Windows. Soft fills become
        /// plain background, so selection is shown by borders, marks and filled controls.
        /// </summary>
        public static void ApplyHighContrast(ResourceDictionary r)
        {
            Color back = SystemColors.WindowColor, text = SystemColors.WindowTextColor;
            foreach (var key in new[] { "Card", "Sidebar", "Control", "Popup", "AccentSoft", "TabStrip" }) Set(r, key, back);
            foreach (var key in new[]
                     {
                         "Text", "SubText", "CardBorder", "ControlBorder", "AccentText", "Danger", "HeroText"
                     })
                Set(r, key, text);
            foreach (var key in new[] { "ControlHover", "RowAlt" }) Set(r, key, Colors.Transparent);
            foreach (var key in new[] { "Track", "HeroTrack" }) Set(r, key, SystemColors.GrayTextColor);
            Set(r, "Accent", SystemColors.HighlightColor);
            Set(r, "OnAccent", SystemColors.HighlightTextColor);
            Set(r, "Second", SystemColors.HotTrackColor);
        }

        /// <summary>
        /// The accent color for text: made lighter or darker, only as far as needed, until it can
        /// be read on a card, on a selected row and on a row under the mouse.
        /// </summary>
        public static Color AccentText(bool dark, Color accent)
        {
            // The nearly opaque card, as it looks over the window behind it
            var card = dark ? Argb(255, 45, 45, 45) : Colors.White;
            var selected = Over(Color.FromArgb(48, accent.R, accent.G, accent.B), card);
            var hover = Over(dark ? Argb(34, 255, 255, 255) : Argb(18, 0, 0, 0), card);
            var target = dark ? Colors.White : Colors.Black;
            for (int step = 0; step < 20; step++)
            {
                var color = Over(Color.FromArgb((byte)(step * 255 / 20), target.R, target.G, target.B), accent);
                if (Contrast(color, card) >= TextContrast && Contrast(color, selected) >= TextContrast &&
                    Contrast(color, hover) >= TextContrast)
                    return color;
            }
            return target;
        }

        /// <summary>A translucent color as it looks on an opaque one.</summary>
        static Color Over(Color top, Color bottom)
        {
            double share = top.A / 255.0;
            return Color.FromRgb(
                (byte)Math.Round(top.R * share + bottom.R * (1 - share)),
                (byte)Math.Round(top.G * share + bottom.G * (1 - share)),
                (byte)Math.Round(top.B * share + bottom.B * (1 - share)));
        }

        /// <summary>The WCAG contrast ratio of two opaque colors, from 1 to 21.</summary>
        public static double Contrast(Color first, Color second)
        {
            double a = Luminance(first), b = Luminance(second);
            return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
        }

        static double Luminance(Color color)
        {
            return 0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);
        }

        /// <summary>Black or white, whichever is easier to read on the given color.</summary>
        public static Color TextOn(Color background)
        {
            return Contrast(Colors.Black, background) > Contrast(Colors.White, background)
                ? Colors.Black : Colors.White;
        }

        static double Linear(byte channel)
        {
            double value = channel / 255.0;
            return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        static void ApplyFrame(Window window, bool dark, bool highContrast)
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            if (hwnd == IntPtr.Zero) return;

            int on = dark ? 1 : 0;
            DwmSetWindowAttribute(hwnd, UseDarkMode, ref on, 4);
            if (MicaSupported && !highContrast)
            {
                window.Background = Brushes.Transparent;
                HwndSource.FromHwnd(hwnd).CompositionTarget.BackgroundColor = Colors.Transparent;
                var m = new MARGINS { Left = -1, Right = -1, Top = -1, Bottom = -1 };
                DwmExtendFrameIntoClientArea(hwnd, ref m);
                int mica = MicaBackdrop;
                DwmSetWindowAttribute(hwnd, BackdropType, ref mica, 4);
            }
            else
            {
                if (MicaSupported)
                {
                    // High contrast may be switched on while the backdrop is showing
                    int none = NoBackdrop;
                    DwmSetWindowAttribute(hwnd, BackdropType, ref none, 4);
                }
                window.Background = highContrast
                    ? SystemColors.WindowBrush
                    : new SolidColorBrush(dark ? Argb(255, 32, 32, 32) : Argb(255, 243, 243, 243));
            }
        }
    }
}
