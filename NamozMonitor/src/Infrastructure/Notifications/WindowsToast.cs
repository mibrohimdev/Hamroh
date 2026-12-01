using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Threading;
using Microsoft.Win32;
using NamozMonitor.Infrastructure.Diagnostics;
using NamozMonitor.Infrastructure.Storage;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;
// WinRT has a type with the same name
using Notification = NamozMonitor.Core.Notifications.Notification;

namespace NamozMonitor.Infrastructure.Notifications
{
    /// <summary>Files a Windows toast, without a banner, in the notification center.</summary>
    public sealed class WindowsToast
    {
        const string AppId = "NamozMonitor.App";
        // Recent toasts are kept in memory so that their click events arrive
        const int KeptToasts = 8;

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SetCurrentProcessExplicitAppUserModelID(string appId);

        readonly Action clicked;
        readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        readonly Queue<ToastNotification> shown = new Queue<ToastNotification>();

        public WindowsToast(Action clicked)
        {
            this.clicked = clicked;
        }

        /// <summary>Registers the app name and icon shown on its notifications.</summary>
        public static void Register(System.Drawing.Bitmap icon)
        {
            SetCurrentProcessExplicitAppUserModelID(AppId);
            using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Classes\AppUserModelId\" + AppId))
            {
                k.SetValue("DisplayName", "Namoz Monitor");
                k.SetValue("IconUri", SaveIcon(icon));
            }
        }

        /// <summary>The icon in the toast header can only be read from a file on disk.</summary>
        static string SaveIcon(System.Drawing.Bitmap icon)
        {
            Directory.CreateDirectory(AppPaths.DataFolder);
            // Rewritten every time, so an old file does not remain after the icon changes
            icon.Save(AppPaths.NotificationIcon, System.Drawing.Imaging.ImageFormat.Png);
            return AppPaths.NotificationIcon;
        }

        public void Show(Notification notification)
        {
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(BuildXml(notification.Title, notification.Body));
                var toast = new ToastNotification(doc);
                toast.SuppressPopup = true;
                if (notification.Tag != null) toast.Tag = notification.Tag;
                if (notification.Expires != null)
                    toast.ExpirationTime = new DateTimeOffset(notification.Expires.Value);
                // WinRT events arrive on another thread
                toast.Activated += (s, e) => dispatcher.BeginInvoke(clicked);
                toast.Failed += (s, e) =>
                {
                    var error = e.ErrorCode;
                    dispatcher.BeginInvoke(new Action(() => ErrorLog.Write(error)));
                };
                shown.Enqueue(toast);
                if (shown.Count > KeptToasts) shown.Dequeue();
                ToastNotificationManager.CreateToastNotifier(AppId).Show(toast);
            }
            catch (Exception ex)
            {
                // The banner is already on screen; only the notification center entry is lost
                ErrorLog.Write(ex);
            }
        }

        public static string BuildXml(string title, string body)
        {
            // The toast is silent: the sound comes from Chime
            return "<toast><visual><binding template='ToastGeneric'><text>" + SecurityElement.Escape(title) +
                   "</text><text>" + SecurityElement.Escape(body) + "</text></binding></visual>" +
                   "<audio silent='true'/></toast>";
        }
    }
}
