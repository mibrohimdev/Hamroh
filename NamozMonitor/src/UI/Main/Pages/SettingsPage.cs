using System;
using NamozMonitor.Infrastructure.Monitoring;
using NamozMonitor.Infrastructure.Storage;
using NamozMonitor.UI.Main.Sections;

namespace NamozMonitor.UI.Main.Pages
{
    /// <summary>All settings, split into independent sections.</summary>
    sealed class SettingsPage : Page
    {
        readonly SettingsSection[] sections;
        readonly BackgroundSection background;
        readonly RamadanSection ramadan;

        public SettingsPage(SettingsStore store, UiEvents events)
            : base("SettingsPage.xaml", "NavSettings")
        {
            var context = new SettingsContext { Store = store, Root = Root, Events = events };
            sections = new SettingsSection[]
            {
                new LanguageSection(context),
                background = new BackgroundSection(context),
                new PrayerSection(context),
                ramadan = new RamadanSection(context),
                new AzanSection(context),
                new OffsetsSection(context)
            };
        }

        public override void ApplyLanguage()
        {
            foreach (var section in sections) section.ApplyLanguage();
        }

        public override void Render(DashboardState state, SystemStats stats)
        {
            ramadan.Refresh(state.Now);
        }

        public void SetWidget(bool visible)
        {
            background.SetWidget(visible);
        }
    }
}
