using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace NamozMonitor.Tests
{
    /// <summary>
    /// Errors in XAML and styles only appear at runtime.
    /// This test actually renders every page of the window.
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
                    // Off-screen: not visible to the user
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

                    // The language changes while the app is running; selected values are kept
                    var languageBox = (ComboBox)window.FindName("LanguageBox");
                    var cityBox = (ComboBox)window.FindName("CityBox");
                    cityBox.SelectedIndex = 3;
                    foreach (var code in new[] { "uz-Cyrl", "ru", "uz" })
                    {
                        languageBox.SelectedIndex = Array.IndexOf(L.Codes, code);
                        Pump();
                        Assert.Equal(code, settings.Language);
                        Assert.Equal(L.T("NavHome"), (string)((RadioButton)window.FindName("NavHome")).Content);
                        Assert.Equal(L.CityName(City.All[3].Name), (string)cityBox.SelectedItem);
                        Assert.Equal(City.All[3].Name, settings.City);
                        Assert.Equal(10, settings.RemindBefore);
                        Assert.Equal(L.F("Minutes", 45), (string)((ComboBox)window.FindName("SaharBox")).SelectedItem);
                        Assert.Equal(L.T("NoAdjustment"), (string)((ComboBox)window.FindName("HijriBox")).SelectedItem);
                        Assert.Equal(45, settings.SaharRemind);
                        Assert.Equal(0, settings.HijriOffset);
                    }

                    widget = new TaskbarWidget(settings);
                    widget.Show();
                    widget.SetValues("1 KB/s", "1 KB/s", 50, 60, "Asr 15:14", "0:10");
                    widget.UpdateLayout();
                    Pump();

                    // A banner with the same tag replaces the old one, and only a few stay open
                    PopupWindow.Display("a", "b", true, "namoz", null, null);
                    var banner = PopupWindow.Display("Asr", "Toshkent · 15:14", true, "namoz", null, null);
                    Pump();
                    Assert.Equal(1, PopupWindow.OpenCount);
                    Assert.True(banner.ActualHeight > 0, "xabar oynasi chizilmadi");
                    for (int i = 0; i < 5; i++) PopupWindow.Display("a", "b", false, null, null, null);
                    Assert.Equal(3, PopupWindow.OpenCount);
                }
                finally
                {
                    PopupWindow.CloseAll();
                    if (widget != null) widget.Close();
                    window.Close();
                    Dispatcher.CurrentDispatcher.UnhandledException -= handler;
                }
            }
            Assert.True(unhandled == null, "UI xatosi: " + (unhandled == null ? "" : unhandled.Message));
        }
    }
}
