namespace NamozMonitor.Core.Notifications
{
    public interface IAudioPlayer
    {
        /// <summary>Returns false if there is nothing to play.</summary>
        bool Play(string file);
    }
}
