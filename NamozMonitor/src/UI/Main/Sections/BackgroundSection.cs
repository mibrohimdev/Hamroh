using System.Windows.Controls;
using NamozMonitor.Infrastructure.Platform;

namespace NamozMonitor.UI.Main.Sections
{
    /// <summary>Auto-start, the taskbar widget and quitting.</summary>
    sealed class BackgroundSection : SettingsSection
    {
        readonly CheckBox widget;

        public BackgroundSection(SettingsContext context) : base(context)
        {
            Toggle("AutoStartCheck", AutoStart.Enabled, v => AutoStart.Enabled = v);
            widget = Toggle("WidgetCheck", Settings.Widget, v =>
            {
                Settings.Widget = v;
                if (v) Settings.WidgetOffset = 0;
            });
            Toggle("BitsCheck", Settings.Bits, v => Settings.Bits = v);
            Find<Button>("ExitButton").Click += delegate { Events.OnExitRequested(); };
        }

        /// <summary>
        /// Moving the switch applies the change in the same way as a click on it.
        /// </summary>
        public void SetWidget(bool visible)
        {
            widget.IsChecked = visible;
        }
    }
}
