using System;
using System.IO;
using System.Windows.Media;
using NamozMonitor.Core.Configuration;
using NamozMonitor.Core.Notifications;
using NamozMonitor.Core.Prayers;

namespace NamozMonitor.Infrastructure.Audio
{
    /// <summary>Plays the audio file chosen by the user (mp3, wav, m4a, wma).</summary>
    public sealed class AzanPlayer : IAudioPlayer
    {
        MediaPlayer player;
        double volume = 0.5;

        /// <summary>Volume in percent (0-100). Also applies to the azan that is already playing.</summary>
        public int Volume
        {
            set
            {
                volume = Math.Max(0, Math.Min(100, value)) / 100.0;
                if (player != null) player.Volume = volume;
            }
        }

        public bool IsPlaying { get { return player != null; } }
        public event Action StateChanged;
        public event Action<string> Failed;

        /// <summary>The file to play for the current prayer time; null if nothing should play.</summary>
        public static string FileFor(Settings settings, int prayer)
        {
            if (!settings.Azan || prayer == PrayerSlot.Sunrise) return null;
            string file = settings.AzanFile;
            if (prayer == PrayerSlot.Fajr)
            {
                if (settings.FajrSilent) return null;
                if (!string.IsNullOrEmpty(settings.FajrAzanFile)) file = settings.FajrAzanFile;
            }
            return !string.IsNullOrEmpty(file) && File.Exists(file) ? file : null;
        }

        public bool Play(string file)
        {
            Stop();
            if (string.IsNullOrEmpty(file) || !File.Exists(file)) return false;
            var created = new MediaPlayer { Volume = volume };
            created.MediaEnded += delegate { if (player == created) Stop(); };
            created.MediaFailed += (s, e) =>
            {
                if (player != created) return;
                Stop();
                if (Failed != null) Failed(e.ErrorException.Message);
            };
            player = created;
            created.Open(new Uri(Path.GetFullPath(file)));
            created.Play();
            Notify();
            return true;
        }

        public void Stop()
        {
            if (player == null) return;
            player.Stop();
            player.Close();
            player = null;
            Notify();
        }

        void Notify()
        {
            if (StateChanged != null) StateChanged();
        }
    }
}
