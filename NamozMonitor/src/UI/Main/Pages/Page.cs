using System.Windows;
using System.Windows.Controls;
using NamozMonitor.Infrastructure.Monitoring;

namespace NamozMonitor.UI.Main.Pages
{
    /// <summary>
    /// One page of the main window: its XAML and the code that fills it.
    /// To add a page, derive from this class and register it in MainView.
    /// </summary>
    abstract class Page : ILocalized
    {
        public readonly FrameworkElement Root;
        /// <summary>x:Name of the menu button that opens this page.</summary>
        public readonly string NavButton;

        protected Page(string xamlFile, string navButton)
        {
            Root = XamlResources.Load<FrameworkElement>(xamlFile);
            NavButton = navButton;
        }

        public bool Shown
        {
            get { return Root.Visibility == Visibility.Visible; }
            set { Root.Visibility = value ? Visibility.Visible : Visibility.Collapsed; }
        }

        protected T Find<T>(string name) where T : class { return (T)Root.FindName(name); }
        protected TextBlock Text(string name) { return Find<TextBlock>(name); }

        public virtual void ApplyLanguage() { }

        /// <summary>Called every second, only while the page is visible.</summary>
        public virtual void Render(DashboardState state, SystemStats stats) { }
    }
}
