using System.Windows.Media;

namespace NamozMonitor.UI.Theming
{
    static class Paint
    {
        /// <summary>A frozen brush: cheaper to render and safe to share.</summary>
        public static SolidColorBrush Brush(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
