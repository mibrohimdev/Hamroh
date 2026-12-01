using System.Windows;
using Hamroh.Infrastructure.Storage;

namespace Hamroh.UI.Main.Sections
{
    /// <summary>What every settings section needs.</summary>
    sealed class SettingsContext
    {
        public SettingsStore Store;
        public FrameworkElement Root;   // the settings page, used to find controls
        public UiEvents Events;
    }
}
