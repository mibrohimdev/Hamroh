using System;
using System.IO;

namespace Hamroh.Infrastructure.Storage
{
    /// <summary>Every file the app writes lives in %APPDATA%\Hamroh.</summary>
    public static class AppPaths
    {
        public static string DataFolder { get { return InAppData("Hamroh"); } }
        /// <summary>The folder used under the app's former name.</summary>
        public static string LegacyDataFolder { get { return InAppData("NamozMonitor"); } }

        static string InAppData(string name)
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), name);
        }

        public static string Settings { get { return Path.Combine(DataFolder, "settings.txt"); } }
        public static string Traffic { get { return Path.Combine(DataFolder, "traffic.txt"); } }
        public static string ConnectionHistory { get { return Path.Combine(DataFolder, "connections.txt"); } }
        public static string KnownPrograms { get { return Path.Combine(DataFolder, "programs.txt"); } }
        public static string Planner { get { return Path.Combine(DataFolder, "planner.txt"); } }
        public static string TrustedPrograms { get { return Path.Combine(DataFolder, "trusted.txt"); } }
        public static string ErrorLog { get { return Path.Combine(DataFolder, "error.log"); } }
        public static string NotificationIcon { get { return Path.Combine(DataFolder, "icon.png"); } }
    }
}
