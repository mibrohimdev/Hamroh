using System;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Infrastructure.Storage;
using Hamroh.UI.Main.Sections;

namespace Hamroh.UI.Main.Pages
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
                new MenuSection(context),
                new PrayerSection(context),
                ramadan = new RamadanSection(context),
                new AzanSection(context),
                new OffsetsSection(context)
            };
            Tabs.Wire(Root, "General", "Prayer", "Notifications", "Widget");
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
