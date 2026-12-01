using System;
using System.IO;

namespace NamozMonitor.Infrastructure.Storage
{
    /// <summary>Every file the app writes lives in %APPDATA%\NamozMonitor.</summary>
    public static class AppPaths
    {
        public static string DataFolder
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NamozMonitor");
            }
        }

        public static string Settings { get { return Path.Combine(DataFolder, "settings.txt"); } }
        public static string Traffic { get { return Path.Combine(DataFolder, "traffic.txt"); } }
        public static string ErrorLog { get { return Path.Combine(DataFolder, "error.log"); } }
        public static string NotificationIcon { get { return Path.Combine(DataFolder, "icon.png"); } }
    }
}
