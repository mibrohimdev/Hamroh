using System.Windows;
using System.Windows.Controls;

namespace Hamroh.UI.Main
{
    /// <summary>
    /// Tabs inside a page. A tab called X is a RadioButton named "TabX" that shows the element
    /// named "PanelX". In XAML, check the first button and collapse the other panels.
    /// </summary>
    static class Tabs
    {
        public static void Wire(FrameworkElement root, params string[] names)
        {
            foreach (var name in names)
            {
                var button = (RadioButton)root.FindName("Tab" + name);
                var panel = (FrameworkElement)root.FindName("Panel" + name);
                button.Checked += delegate { panel.Visibility = Visibility.Visible; };
                button.Unchecked += delegate { panel.Visibility = Visibility.Collapsed; };
            }
            // A scrolling page or panel keeps its position, which would hide the top of the next tab
            var page = root as ScrollViewer;
            foreach (var name in names)
            {
                var scroll = page ?? root.FindName("Panel" + name) as ScrollViewer;
                if (scroll != null)
                    ((RadioButton)root.FindName("Tab" + name)).Checked += delegate { scroll.ScrollToTop(); };
            }
        }
    }
}
