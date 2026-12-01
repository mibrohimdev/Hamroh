using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Hamroh.UI.Branding
{
    /// <summary>
    /// Single source of the app icon: the letter H made of two companions, white pillars joined
    /// by an arch, with a gold dot above it, on green.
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

                using (var pen = new Pen(Color.White, small ? 42 : 34))
                {
                    pen.StartCap = pen.EndCap = LineCap.Round;
                    float left = small ? 74 : 80, right = 256 - left;
                    g.DrawLine(pen, left, 66, left, 190);
                    g.DrawLine(pen, right, 66, right, 190);
                    g.DrawBezier(pen, left, 154, left + 16, 108, right - 16, 108, right, 154);
                }
                float dot = small ? 23 : 18;
                g.FillEllipse(gold, 128 - dot, 76 - dot, 2 * dot, 2 * dot);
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
    }
}
