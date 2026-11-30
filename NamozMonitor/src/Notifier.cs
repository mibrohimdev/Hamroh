using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace NamozMonitor
{
    /// <summary>Windows 11 toast bildirishnomalari. Ishlamasa, tray balloon ishlatiladi.</summary>
    public sealed class Notifier
    {
        const string AppId = "NamozMonitor.App";

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SetCurrentProcessExplicitAppUserModelID(string appId);

        readonly System.Windows.Forms.NotifyIcon tray;
        public string LastError { get; private set; }

        public Notifier(System.Windows.Forms.NotifyIcon tray)
        {
            this.tray = tray;
        }

        public static void Register()
        {
            SetCurrentProcessExplicitAppUserModelID(AppId);
            using (var k = Registry.CurrentUser.CreateSubKey(@"Software\Classes\AppUserModelId\" + AppId))
                k.SetValue("DisplayName", "Namoz Monitor");
        }

        public void Show(string title, string body, bool sound)
        {
            try
            {
                ShowToast(title, body, sound);
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                tray.ShowBalloonTip(10000, title, body, System.Windows.Forms.ToolTipIcon.Info);
            }
        }

        static void ShowToast(string title, string body, bool sound)
        {
            string xml = "<toast><visual><binding template='ToastGeneric'><text>" + SecurityElement.Escape(title) +
                         "</text><text>" + SecurityElement.Escape(body) + "</text></binding></visual>" +
                         (sound ? "<audio src='ms-winsoundevent:Notification.Reminder'/>" : "<audio silent='true'/>") +
                         "</toast>";
            var doc = new XmlDocument();
            doc.LoadXml(xml);
            ToastNotificationManager.CreateToastNotifier(AppId).Show(new ToastNotification(doc));
        }
    }
}
