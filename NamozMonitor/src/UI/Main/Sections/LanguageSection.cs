using System;
using System.Windows.Controls;
using NamozMonitor.Localization;

namespace NamozMonitor.UI.Main.Sections
{
    sealed class LanguageSection : SettingsSection
    {
        public LanguageSection(SettingsContext context) : base(context)
        {
            // Language names are not translated, so this list is filled only once
            var box = Find<ComboBox>("LanguageBox");
            foreach (var name in L.LanguageNames) box.Items.Add(name);
            box.SelectedIndex = Math.Max(0, Array.IndexOf(L.Codes, Settings.Language));
            box.SelectionChanged += delegate
            {
                Settings.Language = L.Language = L.Codes[box.SelectedIndex];
                Events.OnLanguageChanged();
                Commit();
            };
        }
    }
}
