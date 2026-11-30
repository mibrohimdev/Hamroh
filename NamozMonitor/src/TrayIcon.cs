using System;
using System.Runtime.InteropServices;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace NamozMonitor
{
    /// <summary>Soat yonidagi tray belgisi va uning menyusi.</summary>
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
            menu.Items.Add("Ochish", null, delegate { open(); });
            menu.Items.Add("Vidjetni ko'rsatish / yashirish", null, delegate { toggleWidget(); });
            stopAzan = menu.Items.Add("Azonni to'xtatish", null, delegate { stop(); });
            stopAzan.Visible = false;
            menu.Items.Add("Chiqish", null, delegate { exit(); });

            Icon.Icon = image;
            Icon.Text = "Namoz Monitor";
            Icon.ContextMenuStrip = menu;
            Icon.MouseClick += (s, e) => { if (e.Button == Forms.MouseButtons.Left) open(); };
            Icon.BalloonTipClicked += delegate { open(); };
            Icon.Visible = true;
        }

        public bool AzanPlaying { set { stopAzan.Visible = value; } }

        public string Tooltip
        {
            set { if (Icon.Text != value) Icon.Text = value; }
        }

        static Drawing.Icon CreateImage()
        {
            using (var bmp = new Drawing.Bitmap(32, 32))
            {
                using (var g = Drawing.Graphics.FromImage(bmp))
                using (var circle = new Drawing.SolidBrush(Drawing.Color.FromArgb(16, 124, 90)))
                {
                    g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.FillEllipse(circle, 0, 0, 31, 31);
                    // Yarim oy: oq doira ustiga siljitilgan fon doirasi
                    g.FillEllipse(Drawing.Brushes.White, 7, 6, 19, 19);
                    g.FillEllipse(circle, 13, 4, 18, 18);
                }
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
