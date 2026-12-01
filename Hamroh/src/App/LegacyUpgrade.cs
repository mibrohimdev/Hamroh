using System;
using System.IO;
using System.Security;
using Hamroh.Infrastructure.Diagnostics;
using Hamroh.Infrastructure.Platform;
using Hamroh.Infrastructure.Storage;

namespace Hamroh.App
{
    /// <summary>The move from Namoz Monitor, the app's former name. A failure never stops the app.</summary>
    static class LegacyUpgrade
    {
        /// <summary>The single-instance mutex of the former app.</summary>
        public const string MutexName = @"Local\NamozMonitor.Single";

        /// <summary>Must run before the settings and traffic files are loaded.</summary>
        public static void Run(bool updateRegistry)
        {
            try
            {
                LegacyData.Import(AppPaths.LegacyDataFolder, AppPaths.DataFolder);
                if (updateRegistry) LegacyRegistration.Replace();
            }
            catch (IOException ex) { ErrorLog.Write(ex); }
            catch (UnauthorizedAccessException ex) { ErrorLog.Write(ex); }
            catch (SecurityException ex) { ErrorLog.Write(ex); }
        }
    }
}
