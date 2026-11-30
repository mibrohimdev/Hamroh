using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

[assembly: AssemblyTitle("Namoz Monitor")]
[assembly: AssemblyProduct("Namoz Monitor")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

namespace NamozMonitor
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            bool first;
            using (var mutex = new Mutex(true, @"Local\NamozMonitor.Single", out first))
            using (var showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\NamozMonitor.Show"))
            {
                // Launching a second time opens the existing window
                if (!first) { showSignal.Set(); return; }

                // Software rendering: the GPU stays free and much less memory is used
                RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
                // Lower priority so that other apps are not disturbed
                using (var self = Process.GetCurrentProcess()) self.PriorityClass = ProcessPriorityClass.BelowNormal;

                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.DispatcherUnhandledException += (s, e) => { ErrorLog.Write(e.Exception); e.Handled = true; };
                bool setupAutoStart = Array.IndexOf(args, "--no-autostart") < 0;
                using (var controller = new AppController(app, setupAutoStart))
                {
                    ThreadPool.RegisterWaitForSingleObject(showSignal,
                        delegate { app.Dispatcher.BeginInvoke(new Action(controller.ShowWindow)); }, null, -1, false);
                    if (Array.IndexOf(args, "--tray") < 0) controller.ShowWindow();
                    app.Run();
                }
                GC.KeepAlive(mutex);
            }
        }
    }
}
