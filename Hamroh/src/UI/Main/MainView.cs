using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Hamroh.Core.Network;
using Hamroh.Core.Reminders;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Infrastructure.Network;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;
using Hamroh.UI.Main.Pages;
using Hamroh.UI.Theming;

namespace Hamroh.UI.Main
{
    /// <summary>
    /// Main window: the menu and the pages. It hides to the tray when closed;
    /// nothing is drawn while it is hidden.
    /// </summary>
    public sealed class MainView : IDisposable
    {
        public readonly Window Window;
        public readonly UiEvents Events = new UiEvents();

        readonly UsageHistory history = new UsageHistory();
        readonly SystemPage systemPage;
        readonly PlansPage plansPage;
        readonly Hamroh.Core.Configuration.Settings settings;
        readonly SettingsPage settingsPage;
        readonly Pages.Page[] pages;

        public MainView(SettingsStore store, TrafficLog traffic, ConnectionHistory connections, Planner planner,
            Func<DateTime, DateTime[]> prayerTimes, TrustedPrograms trusted,
            TrafficCounter counter = null)
        {
            L.Language = store.Settings.Language;
            Window = XamlResources.Load<Window>("MainWindow.xaml");
            Window.Resources.MergedDictionaries.Add(XamlResources.Load<ResourceDictionary>("Styles.xaml"));
            System.Windows.Documents.Typography.SetNumeralAlignment(Window, FontNumeralAlignment.Tabular);

            pages = new Pages.Page[]
            {
                new HomePage(store.Settings, traffic, history, planner, prayerTimes, Events),
                new PrayersPage(store.Settings, prayerTimes, Events),
                plansPage = new PlansPage(planner, prayerTimes),
                new NetworkPage(store, traffic, history, connections, trusted, counter ?? new TrafficCounter(), Events),
                systemPage = new SystemPage(store.Settings, traffic, history, Events),
                settingsPage = new SettingsPage(store, Events)
            };
            AddPages();

            Events.ReminderRequested += date =>
            {
                ((RadioButton)Window.FindName(plansPage.NavButton)).IsChecked = true;
                plansPage.NewReminder(date);
            };

            this.settings = store.Settings;
            Events.SettingsChanged += ApplySections;
            ApplySections();

            // Subscribed first, so that the texts are already translated when others react
            Events.LanguageChanged += ApplyLanguage;
            ApplyLanguage();
            Theme.Apply(Window);
            Window.SourceInitialized += delegate { Theme.Apply(Window); };
        }

        void AddPages()
        {
            var host = (Panel)Window.FindName("PageHost");
            for (int i = 0; i < pages.Length; i++)
            {
                var selected = pages[i];
                selected.Shown = i == 0;
                host.Children.Add(selected.Root);
                ((RadioButton)Window.FindName(selected.NavButton)).Checked += delegate
                {
                    foreach (var page in pages) page.Shown = page == selected;
                    Events.OnRefreshRequested();
                };
            }
        }

        void ApplySections()
        {
            Show("NavPrayers", !settings.HidePrayers);
            Show("NavPlans", !settings.HidePlans);
            Show("NavNetwork", !settings.HideNetwork);
            Show("NavSystem", !settings.HideSystem);
        }

        void Show(string navButton, bool visible)
        {
            ((RadioButton)Window.FindName(navButton)).Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Switches to a page by its menu button; the home page if that one is hidden.</summary>
        public void Open(string navButton)
        {
            var button = (RadioButton)Window.FindName(navButton);
            if (button.Visibility != Visibility.Visible) button = (RadioButton)Window.FindName("NavHome");
            button.IsChecked = true;
        }

        /// <summary>Switches all text to the current language without restarting the app.</summary>
        void ApplyLanguage()
        {
            // This updates the {DynamicResource L.*} texts in XAML
            foreach (var key in L.Table.Keys) Window.Resources["L." + key] = L.T(key);
            foreach (var page in pages) page.ApplyLanguage();
        }

        /// <summary>Finds a named element in the window or on any page.</summary>
        public T Find<T>(string name) where T : class
        {
            object found = Window.FindName(name);
            for (int i = 0; found == null && i < pages.Length; i++) found = pages[i].Root.FindName(name);
            return (T)found;
        }

        public void PushHistory(SystemStats stats)
        {
            history.Push(stats);
        }

        /// <summary>Only the open page is updated.</summary>
        public void Render(DashboardState state, SystemStats stats)
        {
            foreach (var page in pages)
                if (page.Shown) page.Render(state, stats);
        }

        /// <summary>Keeps the switch in step when the widget is toggled outside the window.</summary>
        public void SetWidgetSwitch(bool visible)
        {
            settingsPage.SetWidget(visible);
        }

        public void Dispose()
        {
            systemPage.Dispose();
        }
    }
}
