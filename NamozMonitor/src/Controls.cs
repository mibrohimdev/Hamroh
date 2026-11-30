using System;
using System.Windows;
using System.Windows.Media;

namespace NamozMonitor
{
    /// <summary>Yengil doira ko'rsatkich: bitta OnRender, ortiqcha elementlarsiz.</summary>
    public sealed class Ring : FrameworkElement
    {
        public static readonly DependencyProperty ValueProperty = Register<double>("Value");
        public static readonly DependencyProperty StrokeProperty = Register<Brush>("Stroke");
        public static readonly DependencyProperty TrackProperty = Register<Brush>("Track");

        static DependencyProperty Register<T>(string name)
        {
            return DependencyProperty.Register(name, typeof(T), typeof(Ring),
                new FrameworkPropertyMetadata(default(T), FrameworkPropertyMetadataOptions.AffectsRender));
        }

        public double Thickness = 7;

        /// <summary>0..1</summary>
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, Math.Round(value, 3)); }
        }

        protected override void OnRender(DrawingContext dc)
        {
            double radius = (Math.Min(ActualWidth, ActualHeight) - Thickness) / 2;
            if (radius <= 0) return;
            var center = new Point(ActualWidth / 2, ActualHeight / 2);
            dc.DrawEllipse(null, new Pen((Brush)GetValue(TrackProperty), Thickness), center, radius, radius);

            double value = Math.Max(0, Math.Min(0.9999, Value));
            if (value <= 0.001) return;
            double angle = value * 2 * Math.PI;
            var start = new Point(center.X, center.Y - radius);
            var end = new Point(center.X + radius * Math.Sin(angle), center.Y - radius * Math.Cos(angle));
            var arc = new StreamGeometry();
            using (var g = arc.Open())
            {
                g.BeginFigure(start, false, false);
                g.ArcTo(end, new Size(radius, radius), 0, value > 0.5, SweepDirection.Clockwise, true, false);
            }
            var pen = new Pen((Brush)GetValue(StrokeProperty), Thickness)
            {
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round
            };
            dc.DrawGeometry(null, pen, arc);
        }
    }

    /// <summary>Oxirgi 60 soniyalik ma'lumot.</summary>
    public sealed class History
    {
        public const int Length = 60;
        public readonly double[] Values = new double[Length];

        public void Push(double value)
        {
            Array.Copy(Values, 1, Values, 0, Length - 1);
            Values[Length - 1] = value;
        }

        public double Max
        {
            get
            {
                double m = 0;
                foreach (double v in Values) m = Math.Max(m, v);
                return m;
            }
        }
    }

    /// <summary>To'ldirilgan chiziqli grafik. Bir yoki ikki qator.</summary>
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
        /// <summary>0 bo'lsa shkala ma'lumotga qarab tanlanadi.</summary>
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
