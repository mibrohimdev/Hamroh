namespace NamozMonitor.UI.Main
{
    /// <summary>A part of the window with texts that are set from code.</summary>
    public interface ILocalized
    {
        /// <summary>Texts bound with DynamicResource in XAML are updated by the window itself.</summary>
        void ApplyLanguage();
    }
}
