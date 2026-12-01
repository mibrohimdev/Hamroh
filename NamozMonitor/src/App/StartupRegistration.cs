using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using NamozMonitor.Infrastructure.Diagnostics;
using NamozMonitor.Infrastructure.Notifications;
using NamozMonitor.Infrastructure.Platform;
using NamozMonitor.Infrastructure.Storage;
using NamozMonitor.UI.Branding;

namespace NamozMonitor.App
{
    /// <summary>What the app registers in Windows when it starts. A failure never stops the app.</summary>
    static class StartupRegistration
    {
        public static void Notifications()
        {
            try
            {
                using (var icon = AppIcon.Draw(64)) WindowsToast.Register(icon);
            }
            catch (UnauthorizedAccessException) { }
            catch (SecurityException) { }
            // The app still starts if the icon cannot be saved
            catch (IOException ex) { ErrorLog.Write(ex); }
            catch (ExternalException ex) { ErrorLog.Write(ex); }
        }

        /// <summary>
        /// Enables auto-start on the first run (it can be turned off in settings).
        /// If the app is later moved to another folder, the path is updated automatically.
        /// </summary>
        public static void RunAtSignIn(SettingsStore store)
        {
            try
            {
                if (!store.Settings.AutoStartInitialized)
                {
                    AutoStart.Enabled = true;
                    store.Settings.AutoStartInitialized = true;
                    store.Save();
                }
                else if (AutoStart.Enabled) AutoStart.Enabled = true;
            }
            catch (UnauthorizedAccessException) { }
            catch (SecurityException) { }
        }
    }
}
