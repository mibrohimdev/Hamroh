using Hamroh.Core.Prayers;

namespace Hamroh.Core.Configuration
{
    /// <summary>User settings. SettingsStore reads and writes them.</summary>
    public sealed class Settings
    {
        public string Language = "uz";      // one of L.Codes
        public string City = "Toshkent";
        public bool Shafi = false;          // Asr: false = Hanafi, true = Shafi'i
        public int RemindBefore = 10;
        public bool Notifications = true;
        public bool Sound = true;
        public bool Widget = true;
        public bool Bits = false;
        public bool ResourceAlerts = false;
        public int WidgetOffset = 0;
        public bool AutoStartInitialized = false;
        public bool BackgroundHintShown = false;
        public int[] Offsets = new int[PrayerSlot.Count];
        public bool Azan = true;            // nothing plays until a file is selected
        public string AzanFile = "";
        public string FajrAzanFile = "";
        public bool FajrSilent = false;
        public bool RamadanMode = true;     // has an effect only during Ramadan
        public int SaharRemind = 45;        // sahar wake-up, minutes before Fajr; 0: off
        public int HijriOffset = 0;         // Hijri date adjustment in days
        public int AzanVolume = 50;         // percent; 50 is the MediaPlayer default
        public double LimitGb = 0;          // monthly data plan; 0: no limit
        public int LimitStartDay = 1;       // day of the month on which the plan renews
        public bool LimitAlerts = true;     // has an effect only when a limit is set
        public string LimitAlertCycle = ""; // the period of the last announced threshold
        public int LimitAlertLevel = 0;     // that threshold: 0, 80 or 100
        // Both are off at first: the history records which servers the computer talks to
        public bool ConnectionHistory = false;
        public int HistoryDays = 7;         // 7 or 30
        public bool NewProgramAlerts = false;
        // What is hidden in the main window; hidden pages keep working in the background
        public bool HidePrayers, HidePlans, HideNetwork, HideSystem;
        public bool HideHomePlans, HideHomeSystem;
    }
}
