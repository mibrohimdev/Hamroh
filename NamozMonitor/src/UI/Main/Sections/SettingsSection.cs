using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using NamozMonitor.Core.Configuration;
using NamozMonitor.Infrastructure.Storage;
using NamozMonitor.Localization;

namespace NamozMonitor.UI.Main.Sections
{
    /// <summary>
    /// One group of controls on the settings page. Every change is saved immediately.
    /// To add a group, derive from this class and register it in SettingsPage.
    /// </summary>
    abstract class SettingsSection : ILocalized
    {
        readonly SettingsStore store;
        readonly FrameworkElement root;
        readonly List<ChoiceBox> choices = new List<ChoiceBox>();

        protected readonly UiEvents Events;

        protected SettingsSection(SettingsContext context)
        {
            store = context.Store;
            root = context.Root;
            Events = context.Events;
        }

        protected Settings Settings { get { return store.Settings; } }

        protected T Find<T>(string name) where T : class { return (T)root.FindName(name); }

        /// <summary>Saves the settings and tells the app about the change.</summary>
        protected void Commit()
        {
            store.Save();
            Events.OnSettingsChanged();
        }

        public virtual void ApplyLanguage()
        {
            foreach (var choice in choices) choice.Refresh();
        }

        /// <summary>A switch bound to a true/false setting.</summary>
        protected CheckBox Toggle(string name, bool initial, Action<bool> apply)
        {
            var check = Find<CheckBox>(name);
            // Set before subscribing, so that loading is not reported as a change
            check.IsChecked = initial;
            RoutedEventHandler handler = delegate { apply(check.IsChecked == true); Commit(); };
            check.Checked += handler;
            check.Unchecked += handler;
            return check;
        }

        /// <summary>A translated drop-down list; it is filled by ApplyLanguage.</summary>
        protected void Choice(string name, Func<string[]> items, Func<int> selected, Action<int> apply)
        {
            choices.Add(new ChoiceBox(Find<ComboBox>(name), items, selected, index =>
            {
                apply(index);
                Commit();
            }));
        }

        /// <summary>A list of minute values; 0 means off.</summary>
        protected void MinutesChoice(string name, int[] minutes, Func<int> get, Action<int> set)
        {
            Choice(name,
                () => Array.ConvertAll(minutes, m => m == 0 ? L.T("RemindNone") : L.F("Minutes", m)),
                () => Math.Max(0, Array.IndexOf(minutes, get())),
                index => set(minutes[index]));
        }
    }
}
