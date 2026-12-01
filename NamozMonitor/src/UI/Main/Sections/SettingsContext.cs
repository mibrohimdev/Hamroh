using System.Windows;
using NamozMonitor.Infrastructure.Storage;

namespace NamozMonitor.UI.Main.Sections
{
    /// <summary>What every settings section needs.</summary>
    sealed class SettingsContext
    {
        public SettingsStore Store;
        public FrameworkElement Root;   // the settings page, used to find controls
        public UiEvents Events;
    }
}
