using System;
using System.Windows.Controls;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Localization;

namespace NamozMonitor.UI.Main.Sections
{
    /// <summary>City, madhab, reminders and notifications.</summary>
    sealed class PrayerSection : SettingsSection
    {
        static readonly int[] RemindMinutes = { 0, 5, 10, 15, 20, 30 };

        public PrayerSection(SettingsContext context) : base(context)
        {
            Choice("CityBox",
                () => Array.ConvertAll(City.All, c => L.CityName(c.Name)),
                () => Array.IndexOf(City.All, City.Find(Settings.City)),
                index => Settings.City = City.All[index].Name);
            Choice("MadhabBox",
                () => new[] { L.T("Hanafi"), L.T("Shafi") },
                () => Settings.Shafi ? 1 : 0,
                index => Settings.Shafi = index == 1);
            MinutesChoice("RemindBox", RemindMinutes, () => Settings.RemindBefore, v => Settings.RemindBefore = v);

            Toggle("NotifyCheck", Settings.Notifications, v => Settings.Notifications = v);
            Toggle("SoundCheck", Settings.Sound, v => Settings.Sound = v);
            Toggle("ResourceCheck", Settings.ResourceAlerts, v => Settings.ResourceAlerts = v);
            Find<Button>("TestButton").Click += delegate { Events.OnTestNotificationRequested(); };
        }
    }
}
