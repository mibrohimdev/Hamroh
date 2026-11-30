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
    /// <summary>
    /// Shows a notification as the app's own banner and also files a Windows toast, without a
    /// second banner, in the notification center.
    /// </summary>
    public sealed class Notifier
    {
        const string AppId = "NamozMonitor.App";
        // Recent toasts are kept in memory so that their click events arrive
        const int KeptToasts = 8;

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SetCurrentProcessExplicitAppUserModelID(string appId);

        readonly Action open;
        readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        readonly Queue<ToastNotification> shown = new Queue<ToastNotification>();

        public Notifier(Action open)
        {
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

        /// <param name="stay">The banner stays on screen until the user closes it.</param>
        /// <param name="tag">A new notification with the same tag replaces the old one.</param>
        /// <param name="expires">After this time the notification is removed from the notification center.</param>
        public void Show(string title, string body, bool sound,
                         bool stay = false, string tag = null, DateTime? expires = null)
        {
            // Played here, so it is heard even if Windows does not show the banner
            if (sound) Chime.Play();
            PopupWindow.Display(title, body, stay, tag, expires, open);
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(BuildXml(title, body));
                var toast = new ToastNotification(doc);
                toast.SuppressPopup = true;
                if (tag != null) toast.Tag = tag;
                if (expires != null) toast.ExpirationTime = new DateTimeOffset(expires.Value);
                // WinRT events arrive on another thread
                toast.Activated += (s, e) => dispatcher.BeginInvoke(open);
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
