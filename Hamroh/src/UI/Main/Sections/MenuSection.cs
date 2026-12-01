namespace Hamroh.UI.Main.Sections
{
    /// <summary>Which menu pages and home page cards are shown. A switch that is on shows it.</summary>
    sealed class MenuSection : SettingsSection
    {
        public MenuSection(SettingsContext context) : base(context)
        {
            Toggle("ShowPrayersCheck", !Settings.HidePrayers, v => Settings.HidePrayers = !v);
            Toggle("ShowPlansCheck", !Settings.HidePlans, v => Settings.HidePlans = !v);
            Toggle("ShowNetworkCheck", !Settings.HideNetwork, v => Settings.HideNetwork = !v);
            Toggle("ShowSystemCheck", !Settings.HideSystem, v => Settings.HideSystem = !v);
            Toggle("ShowHomePlansCheck", !Settings.HideHomePlans, v => Settings.HideHomePlans = !v);
            Toggle("ShowHomeSystemCheck", !Settings.HideHomeSystem, v => Settings.HideHomeSystem = !v);
        }
    }
}
