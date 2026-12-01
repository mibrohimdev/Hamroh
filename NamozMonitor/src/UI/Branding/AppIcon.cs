using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace NamozMonitor.UI.Branding
{
    /// <summary>
    /// Single source of the app icon: a white crescent and a gold star on green.
    /// make-icon.ps1 generates app.ico from this code.
    /// </summary>
    static class AppIcon
    {
        internal static Bitmap Draw(int size)
        {
            // Shapes are enlarged at small sizes, otherwise the star disappears
            bool small = size <= 24;
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            using (var tile = RoundedSquare(8, 8, 240, small ? 52 : 60))
            using (var back = new LinearGradientBrush(new Point(0, 0), new Point(256, 256),
                Color.FromArgb(28, 166, 116), Color.FromArgb(6, 78, 62)))
            using (var gold = new SolidBrush(Color.FromArgb(255, 205, 84)))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.ScaleTransform(size / 256f, size / 256f);
                g.FillPath(back, tile);

                // Crescent: a white circle with an offset circle in the background color on top
                if (small)
                {
                    g.FillEllipse(Brushes.White, 30, 42, 172, 172);
                    g.FillEllipse(back, 84, 30, 150, 150);
                    g.FillPolygon(gold, Star(172, 100, 54));
                }
                else
                {
                    g.FillEllipse(Brushes.White, 44, 48, 160, 160);
                    g.FillEllipse(back, 90, 36, 142, 142);
                    g.FillPolygon(gold, Star(171, 99, 38));
                }
            }
            return bmp;
        }

        static GraphicsPath RoundedSquare(float x, float y, float side, float radius)
        {
            float d = radius * 2, far = side - d;
            var path = new GraphicsPath();
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + far, y, d, d, 270, 90);
            path.AddArc(x + far, y + far, d, d, 0, 90);
            path.AddArc(x, y + far, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        static PointF[] Star(float cx, float cy, float radius)
        {
            var points = new PointF[10];
            for (int i = 0; i < points.Length; i++)
            {
                double angle = -Math.PI / 2 + i * Math.PI / 5;
                double r = i % 2 == 0 ? radius : radius * 0.45;
                points[i] = new PointF((float)(cx + r * Math.Cos(angle)), (float)(cy + r * Math.Sin(angle)));
            }
            return points;
        }
    }
}
