using System;

namespace Hamroh.UI.Main
{
    /// <summary>What the user asks for in the main window. The window does not act on these itself.</summary>
    public sealed class UiEvents
    {
        public event Action SettingsChanged;
        public event Action LanguageChanged;
        public event Action RefreshRequested;
        public event Action TestNotificationRequested;
        public event Action AzanTestRequested;
        public event Action AzanStopRequested;
        public event Action ExitRequested;
        /// <summary>A new reminder, for a given date if there is one.</summary>
        public event Action<DateTime?> ReminderRequested;

        public void OnSettingsChanged() { Raise(SettingsChanged); }
        public void OnLanguageChanged() { Raise(LanguageChanged); }
        public void OnRefreshRequested() { Raise(RefreshRequested); }
        public void OnTestNotificationRequested() { Raise(TestNotificationRequested); }
        public void OnAzanTestRequested() { Raise(AzanTestRequested); }
        public void OnAzanStopRequested() { Raise(AzanStopRequested); }
        public void OnExitRequested() { Raise(ExitRequested); }
        public void OnReminderRequested(DateTime? date)
        {
            if (ReminderRequested != null) ReminderRequested(date);
        }

        static void Raise(Action handler)
        {
            if (handler != null) handler();
        }
    }
}
