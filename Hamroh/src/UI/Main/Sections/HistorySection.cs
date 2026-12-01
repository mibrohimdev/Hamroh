using System;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Sections
{
    /// <summary>The switches of the connection history and the new-program alert.</summary>
    sealed class HistorySection : SettingsSection
    {
        static readonly int[] Days = { 7, 30 };

        public HistorySection(SettingsContext context) : base(context)
        {
            Toggle("HistoryCheck", Settings.ConnectionHistory, v => Settings.ConnectionHistory = v);
            Choice("HistoryDaysBox",
                () => Array.ConvertAll(Days, d => L.F("DaysCount", d)),
                () => Math.Max(0, Array.IndexOf(Days, Settings.HistoryDays)),
                index => Settings.HistoryDays = Days[index]);
            Toggle("NewProgramCheck", Settings.NewProgramAlerts, v => Settings.NewProgramAlerts = v);
        }
    }
}
