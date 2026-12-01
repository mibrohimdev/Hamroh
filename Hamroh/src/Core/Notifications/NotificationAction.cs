using System;

namespace Hamroh.Core.Notifications
{
    /// <summary>A button on the app's banner. Pressing it also closes the banner.</summary>
    public sealed class NotificationAction
    {
        public string Label;
        public Action Run;

        public NotificationAction(string label, Action run)
        {
            Label = label;
            Run = run;
        }
    }
}
