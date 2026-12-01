using System;

namespace NamozMonitor.Core.Notifications
{
    public sealed class Notification
    {
        public string Title;
        public string Body;
        public bool Sound;
        public bool Stay;           // the banner stays on screen until the user closes it
        public string Tag;          // a new notification with the same tag replaces the old one
        public DateTime? Expires;   // after this time it is removed from the notification center

        public Notification(string title, string body, bool sound)
        {
            Title = title;
            Body = body;
            Sound = sound;
        }
    }
}
