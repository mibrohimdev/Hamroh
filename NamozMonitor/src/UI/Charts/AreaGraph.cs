using System;
using System.Windows;
using System.Windows.Media;
using NamozMonitor.Core.Monitoring;

namespace NamozMonitor.UI.Charts
{
    /// <summary>Filled line graph with one or two series.</summary>
    public sealed class AreaGraph : FrameworkElement
    {
        public static readonly DependencyProperty StrokeProperty = Register("Stroke");
        public static readonly DependencyProperty SecondStrokeProperty = Register("SecondStroke");
        public static readonly DependencyProperty GridBrushProperty = Register("GridBrush");

        static DependencyProperty Register(string name)
        {
            return DependencyProperty.Register(name, typeof(Brush), typeof(AreaGraph),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        }

        readonly History first, second;
        /// <summary>If 0, the scale is chosen from the data.</summary>
        public double FixedMax;
        public double MinimumMax = 100 * 1024;

        public AreaGraph(History first, History second)
        {
            this.first = first;
            this.second = second;
            ClipToBounds = true;
            SetResourceReference(StrokeProperty, "Accent");
            SetResourceReference(SecondStrokeProperty, "Second");
            SetResourceReference(GridBrushProperty, "CardBorder");
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;
            var grid = new Pen((Brush)GetValue(GridBrushProperty), 1);
            for (int i = 1; i <= 3; i++)
                dc.DrawLine(grid, new Point(0, Math.Round(h * i / 4) + 0.5), new Point(w, Math.Round(h * i / 4) + 0.5));

            double max = FixedMax;
            if (max <= 0) max = Math.Max(MinimumMax, Math.Max(first.Max, second == null ? 0 : second.Max));
            Draw(dc, first, (Brush)GetValue(StrokeProperty), max, w, h);
            if (second != null) Draw(dc, second, (Brush)GetValue(SecondStrokeProperty), max, w, h);
        }

        static void Draw(DrawingContext dc, History data, Brush brush, double max, double w, double h)
        {
            var points = new Point[History.Length];
            for (int i = 0; i < points.Length; i++)
                points[i] = new Point(i * w / (points.Length - 1), h - 1 - data.Values[i] / max * (h - 3));

            var area = new StreamGeometry();
            using (var g = area.Open())
            {
                g.BeginFigure(new Point(0, h), true, true);
                g.PolyLineTo(points, false, false);
                g.LineTo(new Point(w, h), false, false);
            }
            var line = new StreamGeometry();
            using (var g = line.Open())
            {
                g.BeginFigure(points[0], false, false);
                g.PolyLineTo(points, true, true);
            }
            dc.PushOpacity(0.16);
            dc.DrawGeometry(brush, null, area);
            dc.Pop();
            dc.DrawGeometry(null, new Pen(brush, 1.6) { LineJoin = PenLineJoin.Round }, line);
        }
    }
}
