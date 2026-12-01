using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace NamozMonitor.Tests
{
    /// <summary>
    /// XAML va stillardagi xatolar faqat ish vaqtida chiqadi.
    /// Bu test oynaning har bir sahifasini haqiqatan chizdirib ko'radi.
    /// </summary>
    static class UiSmokeTests
    {
        static void Pump()
        {
            Dispatcher.CurrentDispatcher.Invoke(new Action(() => { }), DispatcherPriority.ApplicationIdle);
        }

        [Test]
        static void EveryPageAndWidgetRenders()
        {
            Exception unhandled = null;
            DispatcherUnhandledExceptionEventHandler handler = (s, e) => { unhandled = e.Exception; e.Handled = true; };
            Dispatcher.CurrentDispatcher.UnhandledException += handler;

            using (var temp = new TempFolder())
            using (var stats = new SystemStats())
            {
                var settings = Settings.Load(temp.File("settings.txt"));
                var view = new MainView(settings, new TrafficLog(temp.File("traffic.txt")));
                var window = view.Window;
                TaskbarWidget widget = null;
                try
                {
                    // Ekrandan tashqarida: foydalanuvchiga ko'rinmaydi
                    window.WindowStartupLocation = WindowStartupLocation.Manual;
                    window.Left = -4000;
                    window.Top = 0;
                    window.ShowActivated = false;
                    window.ShowInTaskbar = false;
                    window.Show();

                    var scheduler = new PrayerScheduler(settings, d => 5.0);
                    var now = DateTime.Now;
                    var status = scheduler.Status(now);
                    stats.Sample();
                    view.PushHistory(stats);

                    foreach (var page in new[] { "NavHome", "NavSystem", "NavSettings" })
                    {
                        ((RadioButton)window.FindName(page)).IsChecked = true;
                        view.Render(now, stats, scheduler.Today, status, "0:00:00", null);
                        window.UpdateLayout();
                        Pump();
                        var fast = new Fast { Day = 1, Target = now.AddHours(1), SaharEnd = now, IftarTime = now };
                        view.Render(now, stats, scheduler.Today, status, "0:00:00", fast);
                        window.UpdateLayout();
                        Pump();
                    }

                    widget = new TaskbarWidget(settings);
                    widget.Show();
                    widget.SetValues("1 KB/s", "1 KB/s", 50, 60, "Asr 15:14", "0:10");
                    widget.UpdateLayout();
                    Pump();
                }
                finally
                {
                    if (widget != null) widget.Close();
                    window.Close();
                    Dispatcher.CurrentDispatcher.UnhandledException -= handler;
                }
            }
            Assert.True(unhandled == null, "UI xatosi: " + (unhandled == null ? "" : unhandled.Message));
        }
    }
}
