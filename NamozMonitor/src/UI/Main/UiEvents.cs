using System;

namespace NamozMonitor.UI.Main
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

        public void OnSettingsChanged() { Raise(SettingsChanged); }
        public void OnLanguageChanged() { Raise(LanguageChanged); }
        public void OnRefreshRequested() { Raise(RefreshRequested); }
        public void OnTestNotificationRequested() { Raise(TestNotificationRequested); }
        public void OnAzanTestRequested() { Raise(AzanTestRequested); }
        public void OnAzanStopRequested() { Raise(AzanStopRequested); }
        public void OnExitRequested() { Raise(ExitRequested); }

        static void Raise(Action handler)
        {
            if (handler != null) handler();
        }
    }
}
