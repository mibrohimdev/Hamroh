using System.Reflection;
using Microsoft.Win32;

namespace NamozMonitor.Infrastructure.Platform
{
    /// <summary>Start with Windows (current user only).</summary>
    public static class AutoStart
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string ValueName = "NamozMonitor";

        public static bool Enabled
        {
            get
            {
                using (var k = Registry.CurrentUser.OpenSubKey(RunKey))
                    return k != null && k.GetValue(ValueName) != null;
            }
            set
            {
                using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (value)
                        k.SetValue(ValueName, "\"" + Assembly.GetExecutingAssembly().Location + "\" --tray");
                    else
                        k.DeleteValue(ValueName, false);
                }
            }
        }
    }
}
