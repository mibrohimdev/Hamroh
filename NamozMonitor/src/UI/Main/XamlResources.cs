using System.Reflection;
using System.Windows.Markup;

namespace NamozMonitor.UI.Main
{
    /// <summary>Loads the XAML files embedded in the executable. They are named after the file.</summary>
    static class XamlResources
    {
        public static T Load<T>(string fileName)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(fileName))
                return (T)XamlReader.Load(stream);
        }
    }
}
