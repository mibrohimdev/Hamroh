using System;
using System.Runtime.InteropServices;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace NamozMonitor
{
    /// <summary>The tray icon next to the clock and its menu.</summary>
    sealed class TrayIcon : IDisposable
    {
        [DllImport("user32.dll")]
        static extern bool DestroyIcon(IntPtr handle);

        public readonly Forms.NotifyIcon Icon = new Forms.NotifyIcon();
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

            Icon.Icon = image;
            Icon.Text = "Namoz Monitor";
            Icon.ContextMenuStrip = menu;
            ApplyLanguage();
            Icon.MouseClick += (s, e) => { if (e.Button == Forms.MouseButtons.Left) open(); };
            Icon.BalloonTipClicked += delegate { open(); };
            Icon.Visible = true;
        }

        /// <summary>Menu items are named in the order they were added.</summary>
        public void ApplyLanguage()
        {
            string[] keys = { "Open", "ToggleWidget", "StopAzan", "Exit" };
            for (int i = 0; i < keys.Length; i++) Icon.ContextMenuStrip.Items[i].Text = L.T(keys[i]);
        }

        public bool AzanPlaying { set { stopAzan.Visible = value; } }

        public string Tooltip
        {
            set { if (Icon.Text != value) Icon.Text = value; }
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
            Icon.Visible = false;
            Icon.Dispose();
            image.Dispose();
        }
    }
}
