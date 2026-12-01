using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Diagnostics;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>
    /// Runs Hamroh.Firewall.exe, which changes the firewall with administrator rights. The app
    /// itself never runs elevated; Windows asks the user every time.
    /// </summary>
    public static class FirewallHelper
    {
        public const string FileName = "Hamroh.Firewall.exe";
        const int CancelledByUser = 1223;

        public static string AppFolder
        {
            get { return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location); }
        }

        /// <summary>Waits until the helper ends, so it must not be called on the UI thread.</summary>
        public static HelperResult Run(FirewallCommand command)
        {
            string file = Path.Combine(AppFolder, FileName);
            if (!File.Exists(file)) return HelperResult.Missing;
            var start = new ProcessStartInfo(file, command.ToArguments())
            {
                // Required for the elevation prompt
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            };
            try
            {
                using (var process = Process.Start(start))
                {
                    process.WaitForExit();
                    return process.ExitCode == 0 ? HelperResult.Done : HelperResult.Failed;
                }
            }
            catch (Win32Exception ex)
            {
                if (ex.NativeErrorCode == CancelledByUser) return HelperResult.Cancelled;
                ErrorLog.Write(ex);
                return HelperResult.Failed;
            }
        }
    }
}
