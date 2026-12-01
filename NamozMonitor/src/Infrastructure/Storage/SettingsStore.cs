using System;
using System.IO;
using NamozMonitor.Core.Configuration;

namespace NamozMonitor.Infrastructure.Storage
{
    /// <summary>Loads the settings from a file and saves them back to it.</summary>
    public sealed class SettingsStore
    {
        readonly string path;

        public Settings Settings { get; private set; }

        public SettingsStore(string path)
        {
            this.path = path;
            Settings = new Settings();
            try
            {
                if (File.Exists(path)) SettingsFormat.Read(File.ReadAllLines(path), Settings);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public void Save()
        {
            try
            {
                SafeFile.WriteAllText(path, SettingsFormat.Write(Settings));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
