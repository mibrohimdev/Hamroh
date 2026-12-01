using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Hamroh.Infrastructure.Diagnostics;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;

namespace Hamroh.App
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            bool first;
            using (var mutex = new Mutex(true, @"Local\Hamroh.Single", out first))
            using (var showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\Hamroh.Show"))
            {
                // Launching a second time opens the existing window
                if (!first) { showSignal.Set(); return; }

                // Holding the former app's mutex too keeps the two from running side by side
                // and announcing every prayer twice
                bool noLegacy;
                using (var legacyMutex = new Mutex(true, LegacyUpgrade.MutexName, out noLegacy))
                {
                    if (noLegacy) Run(args, showSignal);
                    else AskToQuitLegacyApp();
                    GC.KeepAlive(legacyMutex);
                }
                GC.KeepAlive(mutex);
            }
        }

        static void AskToQuitLegacyApp()
        {
            // Only the language is needed here, and it is still in the former app's settings
            var path = Path.Combine(AppPaths.LegacyDataFolder, "settings.txt");
            L.Language = new SettingsStore(path).Settings.Language;
            MessageBox.Show(L.T("LegacyRunning"), "Hamroh", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        static void Run(string[] args, EventWaitHandle showSignal)
        {
            // Software rendering: the GPU stays free and much less memory is used
            RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
            // Lower priority so that other apps are not disturbed
            using (var self = Process.GetCurrentProcess()) self.PriorityClass = ProcessPriorityClass.BelowNormal;

            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            app.DispatcherUnhandledException += (s, e) => { ErrorLog.Write(e.Exception); e.Handled = true; };
            bool setupAutoStart = Array.IndexOf(args, "--no-autostart") < 0;
            LegacyUpgrade.Run(setupAutoStart);
            using (var controller = new AppController(app, setupAutoStart))
            {
                ThreadPool.RegisterWaitForSingleObject(showSignal,
                    delegate { app.Dispatcher.BeginInvoke(new Action(controller.ShowWindow)); }, null, -1, false);
                if (Array.IndexOf(args, "--tray") < 0) controller.ShowWindow();
                app.Run();
            }
        }
    }
}
