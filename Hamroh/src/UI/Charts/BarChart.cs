using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Hamroh.UI.Charts
{
    /// <summary>
    /// Stacked bars with two parts: the first at the bottom, the second on top of it.
    /// Pointing at a bar shows its description.
    /// </summary>
    public sealed class BarChart : FrameworkElement
    {
        public static readonly DependencyProperty FirstBrushProperty = Register("FirstBrush");
        public static readonly DependencyProperty SecondBrushProperty = Register("SecondBrush");
        public static readonly DependencyProperty GridBrushProperty = Register("GridBrush");

        static DependencyProperty Register(string name)
        {
            return DependencyProperty.Register(name, typeof(Brush), typeof(BarChart),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
        }

        long[] first = new long[0], second = new long[0];
        string[] descriptions = new string[0];

        public BarChart()
        {
            ClipToBounds = true;
            SetResourceReference(FirstBrushProperty, "Accent");
            SetResourceReference(SecondBrushProperty, "Second");
            SetResourceReference(GridBrushProperty, "CardBorder");
        }

        /// <summary>The three arrays have one item per bar.</summary>
        public void SetBars(long[] lower, long[] upper, string[] texts)
        {
            first = lower;
            second = upper;
            descriptions = texts;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;
            // Without a background the gaps would not receive the mouse
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));
            var grid = new Pen((Brush)GetValue(GridBrushProperty), 1);
            for (int i = 1; i <= 4; i++)
                dc.DrawLine(grid, new Point(0, Math.Round(h * i / 4) - 0.5), new Point(w, Math.Round(h * i / 4) - 0.5));

            long max = 0;
            for (int i = 0; i < first.Length; i++) max = Math.Max(max, first[i] + second[i]);
            if (max <= 0) return;

            double slot = w / first.Length, width = Math.Max(1, slot * 0.7);
            for (int i = 0; i < first.Length; i++)
            {
                double x = i * slot + (slot - width) / 2;
                double lower = (h - 2) * first[i] / max;
                double upper = (h - 2) * second[i] / max;
                dc.DrawRectangle((Brush)GetValue(FirstBrushProperty), null, new Rect(x, h - lower, width, lower));
                dc.DrawRectangle((Brush)GetValue(SecondBrushProperty), null, new Rect(x, h - lower - upper, width, upper));
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (descriptions.Length == 0 || ActualWidth <= 0) return;
            int index = (int)(e.GetPosition(this).X / ActualWidth * descriptions.Length);
            string text = descriptions[Math.Max(0, Math.Min(descriptions.Length - 1, index))];
            if (!object.Equals(ToolTip, text)) ToolTip = text;
        }
    }
}
