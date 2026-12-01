using System.Windows.Media;
using Microsoft.Win32;

namespace NamozMonitor.Infrastructure.Platform
{
    /// <summary>The Windows light/dark mode and accent color, read from the registry.</summary>
    public static class SystemAppearance
    {
        public static bool AppsDark { get { return ReadPersonalize("AppsUseLightTheme") == 0; } }
        public static bool TaskbarDark { get { return ReadPersonalize("SystemUsesLightTheme") == 0; } }

        static int ReadPersonalize(string name)
        {
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
            {
                object v = k == null ? null : k.GetValue(name);
                return v is int ? (int)v : 1;
            }
        }

        public static Color Accent(bool dark)
        {
            // AccentPalette: 8 RGBA colors, light to dark
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent"))
            {
                var p = k == null ? null : k.GetValue("AccentPalette") as byte[];
                int i = (dark ? 1 : 4) * 4;
                if (p != null && p.Length >= 32) return Color.FromRgb(p[i], p[i + 1], p[i + 2]);
            }
            return dark ? Color.FromRgb(96, 205, 255) : Color.FromRgb(0, 95, 184);
        }
    }
}
