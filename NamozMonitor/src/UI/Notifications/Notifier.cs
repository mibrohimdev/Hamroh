using System;
using NamozMonitor.Core.Notifications;
using NamozMonitor.Infrastructure.Audio;
using NamozMonitor.Infrastructure.Notifications;

namespace NamozMonitor.UI.Notifications
{
    /// <summary>
    /// Shows a notification as the app's own banner and also files a Windows toast, without a
    /// second banner, in the notification center.
    /// </summary>
    public sealed class Notifier : INotifier
    {
        readonly Action open;
        readonly WindowsToast toast;

        public Notifier(Action open)
        {
            this.open = open;
            toast = new WindowsToast(open);
        }

        public void Show(Notification notification)
        {
            // Played here, so it is heard even if Windows does not show the banner
            if (notification.Sound) Chime.Play();
            PopupWindow.Display(notification, open);
            toast.Show(notification);
        }
    }
}
