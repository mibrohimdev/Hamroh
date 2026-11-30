using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;

namespace NamozMonitor
{
    /// <summary>Windows 11 ko'rinishi: yorug'/qorong'u rejim, tizim accent rangi, Mica foni.</summary>
    public static class Theme
    {
        [StructLayout(LayoutKind.Sequential)]
        struct MARGINS { public int Left, Right, Top, Bottom; }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("dwmapi.dll")]
        static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS margins);

        const int UseDarkMode = 20, BackdropType = 38, MicaBackdrop = 2;

        static int ReadPersonalize(string name)
        {
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
            {
                object v = k == null ? null : k.GetValue(name);
                return v is int ? (int)v : 1;
            }
        }

        public static bool AppsDark { get { return ReadPersonalize("AppsUseLightTheme") == 0; } }
        public static bool TaskbarDark { get { return ReadPersonalize("SystemUsesLightTheme") == 0; } }
        static bool MicaSupported { get { return Environment.OSVersion.Version.Build >= 22621; } }

        static Color Accent(bool dark)
        {
            // AccentPalette: 8 ta RGBA rang, yorug'dan to'qqa
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent"))
            {
                var p = k == null ? null : k.GetValue("AccentPalette") as byte[];
                int i = (dark ? 1 : 4) * 4;
                if (p != null && p.Length >= 32) return Color.FromRgb(p[i], p[i + 1], p[i + 2]);
            }
            return dark ? Color.FromRgb(96, 205, 255) : Color.FromRgb(0, 95, 184);
        }

        static void Set(ResourceDictionary r, string key, Color c)
        {
            var b = new SolidColorBrush(c);
            b.Freeze();
            r[key] = b;
        }

        static Color Argb(byte a, byte r, byte g, byte b) { return Color.FromArgb(a, r, g, b); }

        public static void Apply(Window window)
        {
            bool dark = AppsDark;
            var r = window.Resources;
            var accent = Accent(dark);
            Set(r, "Text", dark ? Colors.White : Argb(255, 26, 26, 26));
            Set(r, "SubText", dark ? Argb(255, 190, 190, 190) : Argb(255, 96, 96, 96));
            Set(r, "Card", dark ? Argb(14, 255, 255, 255) : Argb(180, 255, 255, 255));
            Set(r, "CardBorder", dark ? Argb(25, 255, 255, 255) : Argb(22, 0, 0, 0));
            Set(r, "Control", dark ? Argb(22, 255, 255, 255) : Argb(235, 255, 255, 255));
            Set(r, "ControlHover", dark ? Argb(40, 255, 255, 255) : Argb(255, 240, 240, 240));
            Set(r, "Popup", dark ? Argb(255, 44, 44, 44) : Argb(255, 249, 249, 249));
            Set(r, "Track", dark ? Argb(40, 255, 255, 255) : Argb(28, 0, 0, 0));
            Set(r, "Accent", accent);
            Set(r, "Second", dark ? Argb(255, 94, 214, 160) : Argb(255, 14, 138, 92));
            Set(r, "AccentSoft", Color.FromArgb(40, accent.R, accent.G, accent.B));
            Set(r, "OnAccent", dark ? Colors.Black : Colors.White);

            var hwnd = new WindowInteropHelper(window).Handle;
            if (hwnd == IntPtr.Zero) return;

            int on = dark ? 1 : 0;
            DwmSetWindowAttribute(hwnd, UseDarkMode, ref on, 4);
            if (MicaSupported)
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
                window.Background = new SolidColorBrush(dark ? Argb(255, 32, 32, 32) : Argb(255, 243, 243, 243));
            }
        }
    }
}
