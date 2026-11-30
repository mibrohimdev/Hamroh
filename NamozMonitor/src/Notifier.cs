using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Threading;
using Microsoft.Win32;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace NamozMonitor
{
    /// <summary>Windows 11 toast notifications. Falls back to a tray balloon if they fail.</summary>
    public sealed class Notifier
    {
        const string AppId = "NamozMonitor.App";
        // Recent toasts are kept in memory so that their click events arrive
        const int KeptToasts = 8;

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SetCurrentProcessExplicitAppUserModelID(string appId);

        readonly System.Windows.Forms.NotifyIcon tray;
        readonly Action open;
        readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        readonly Queue<ToastNotification> shown = new Queue<ToastNotification>();

        public Notifier(System.Windows.Forms.NotifyIcon tray, Action open)
        {
            this.tray = tray;
            this.open = open;
        }

        public static void Register()
        {
            SetCurrentProcessExplicitAppUserModelID(AppId);
            using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Classes\AppUserModelId\" + AppId))
            {
                k.SetValue("DisplayName", "Namoz Monitor");
                k.SetValue("IconUri", SaveIcon());
            }
        }

        /// <summary>The icon in the toast header can only be read from a file on disk.</summary>
        static string SaveIcon()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NamozMonitor");
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, "icon.png");
            // Rewritten every time, so an old file does not remain after the icon changes
            using (var image = AppIcon.Draw(64))
                image.Save(file, System.Drawing.Imaging.ImageFormat.Png);
            return file;
        }

        /// <summary>The reason Windows will not show the notification; null if it will.</summary>
        public string BlockedReason()
        {
            try
            {
                switch (ToastNotificationManager.CreateToastNotifier(AppId).Setting)
                {
                    case NotificationSetting.DisabledForApplication:
                        return L.T("BlockedApp");
                    case NotificationSetting.DisabledForUser:
                        return L.T("BlockedUser");
                    case NotificationSetting.DisabledByGroupPolicy:
                        return L.T("BlockedPolicy");
                    default:
                        return null;
                }
            }
            catch (Exception ex)
            {
                // If the state cannot be read, it is not treated as blocked
                ErrorLog.Write(ex);
                return null;
            }
        }

        /// <param name="tag">A new notification with the same tag replaces the old one.</param>
        /// <param name="expires">After this time the notification is removed from the notification center.</param>
        public void Show(string title, string body, bool sound,
                         bool longer = false, string tag = null, DateTime? expires = null)
        {
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(BuildXml(title, body, sound, longer));
                var toast = new ToastNotification(doc);
                if (tag != null) toast.Tag = tag;
                if (expires != null) toast.ExpirationTime = new DateTimeOffset(expires.Value);
                // WinRT events arrive on another thread
                toast.Activated += (s, e) => dispatcher.BeginInvoke(open);
                toast.Failed += (s, e) =>
                {
                    var error = e.ErrorCode;
                    dispatcher.BeginInvoke(new Action(() => { ErrorLog.Write(error); Balloon(title, body); }));
                };
                shown.Enqueue(toast);
                if (shown.Count > KeptToasts) shown.Dequeue();
                ToastNotificationManager.CreateToastNotifier(AppId).Show(toast);
            }
            catch (Exception ex)
            {
                ErrorLog.Write(ex);
                Balloon(title, body);
            }
        }

        void Balloon(string title, string body)
        {
            tray.ShowBalloonTip(10000, title, body, System.Windows.Forms.ToolTipIcon.Info);
        }

        public static string BuildXml(string title, string body, bool sound, bool longer)
        {
            return (longer ? "<toast duration='long'>" : "<toast>") +
                   "<visual><binding template='ToastGeneric'><text>" + SecurityElement.Escape(title) +
                   "</text><text>" + SecurityElement.Escape(body) + "</text></binding></visual>" +
                   (sound ? "<audio src='ms-winsoundevent:Notification.Reminder'/>" : "<audio silent='true'/>") +
                   "</toast>";
        }
    }
}
