using System;
using System.Windows;
using System.Windows.Media;

namespace NamozMonitor.UI.Charts
{
    /// <summary>Lightweight ring gauge: a single OnRender, no extra elements.</summary>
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
}
