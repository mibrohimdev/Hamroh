using Microsoft.Win32;

namespace Hamroh.Infrastructure.Platform
{
    /// <summary>Replaces what Namoz Monitor, the app's former name, wrote to the registry.</summary>
    public static class LegacyRegistration
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string RunValue = "NamozMonitor";
        const string AppIdKey = @"Software\Classes\AppUserModelId\NamozMonitor.App";

        /// <summary>Moves auto-start to this app. It stays off if the user had turned it off.</summary>
        public static void Replace()
        {
            using (var run = Registry.CurrentUser.OpenSubKey(RunKey, true))
            {
                if (run != null && run.GetValue(RunValue) != null)
                {
                    // The new entry is written first, so a failure never leaves none
                    AutoStart.Enabled = true;
                    run.DeleteValue(RunValue, false);
                }
            }
            Registry.CurrentUser.DeleteSubKeyTree(AppIdKey, false);
        }
    }
}
