using System;
using System.Runtime.InteropServices;
using NamozMonitor.Localization;
using NamozMonitor.UI.Branding;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace NamozMonitor.UI.Tray
{
    /// <summary>The tray icon next to the clock and its menu.</summary>
    public sealed class TrayIcon : IDisposable
    {
        [DllImport("user32.dll")]
        static extern bool DestroyIcon(IntPtr handle);

        readonly Forms.NotifyIcon icon = new Forms.NotifyIcon();
        readonly Drawing.Icon image = CreateImage();
        readonly Forms.ToolStripItem stopAzan;

        public TrayIcon(Action open, Action toggleWidget, Action stop, Action exit)
        {
            var menu = new Forms.ContextMenuStrip();
            menu.Items.Add("", null, delegate { open(); });
            menu.Items.Add("", null, delegate { toggleWidget(); });
            stopAzan = menu.Items.Add("", null, delegate { stop(); });
            stopAzan.Visible = false;
            menu.Items.Add("", null, delegate { exit(); });

            icon.Icon = image;
            icon.Text = "Namoz Monitor";
            icon.ContextMenuStrip = menu;
            ApplyLanguage();
            icon.MouseClick += (s, e) => { if (e.Button == Forms.MouseButtons.Left) open(); };
            icon.BalloonTipClicked += delegate { open(); };
            icon.Visible = true;
        }

        /// <summary>Menu items are named in the order they were added.</summary>
        public void ApplyLanguage()
        {
            string[] keys = { "Open", "ToggleWidget", "StopAzan", "Exit" };
            for (int i = 0; i < keys.Length; i++) icon.ContextMenuStrip.Items[i].Text = L.T(keys[i]);
        }

        public bool AzanPlaying { set { stopAzan.Visible = value; } }

        public string Tooltip
        {
            set { if (icon.Text != value) icon.Text = value; }
        }

        static Drawing.Icon CreateImage()
        {
            // Drawn at the size matching the system scale, otherwise the icon looks blurry
            using (var bmp = AppIcon.Draw(Forms.SystemInformation.SmallIconSize.Width))
            {
                IntPtr h = bmp.GetHicon();
                var result = (Drawing.Icon)Drawing.Icon.FromHandle(h).Clone();
                DestroyIcon(h);
                return result;
            }
        }

        public void Dispose()
        {
            icon.Visible = false;
            icon.Dispose();
            image.Dispose();
        }
    }
}
