using System;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace NamozMonitor
{
    public sealed class Settings
    {
        public string Language = "uz";      // one of L.Codes
        public string City = "Toshkent";
        public bool Shafi = false;          // Asr: false = Hanafi, true = Shafi'i
        public int RemindBefore = 10;
        public bool Notifications = true;
        public bool Sound = true;
        public bool Widget = true;
        public bool Bits = false;
        public bool ResourceAlerts = false;
        public int WidgetOffset = 0;
        public bool AutoStartInitialized = false;
        public bool BackgroundHintShown = false;
        public int[] Offsets = new int[6];
        public bool Azan = true;            // nothing plays until a file is selected
        public string AzanFile = "";
        public string FajrAzanFile = "";
        public bool FajrSilent = false;
        public bool RamadanMode = true;     // has an effect only during Ramadan
        public int SaharRemind = 45;        // sahar wake-up, minutes before Fajr; 0: off
        public int HijriOffset = 0;         // Hijri date adjustment in days
        public int AzanVolume = 50;         // percent; 50 is the MediaPlayer default

        string path = DefaultPath;

        public static string DefaultPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "NamozMonitor", "settings.txt");
            }
        }

        public static Settings Load()
        {
            return Load(DefaultPath);
        }

        public static Settings Load(string path)
        {
            var s = new Settings { path = path };
            try
            {
                if (!File.Exists(path)) return s;
                foreach (var line in File.ReadAllLines(path))
                {
                    int eq = line.IndexOf('=');
                    if (eq < 0) continue;
                    string key = line.Substring(0, eq), v = line.Substring(eq + 1);
                    int n;
                    bool b = v == "True";
                    int.TryParse(v, out n);
                    switch (key)
                    {
                        case "Language": if (Array.IndexOf(L.Codes, v) >= 0) s.Language = v; break;
                        case "City": s.City = v; break;
                        case "Shafi": s.Shafi = b; break;
                        case "RemindBefore": s.RemindBefore = n; break;
                        case "Notifications": s.Notifications = b; break;
                        case "Sound": s.Sound = b; break;
                        case "Widget": s.Widget = b; break;
                        case "Bits": s.Bits = b; break;
                        case "ResourceAlerts": s.ResourceAlerts = b; break;
                        case "WidgetOffset": s.WidgetOffset = n; break;
                        case "AutoStartInitialized": s.AutoStartInitialized = b; break;
                        case "BackgroundHintShown": s.BackgroundHintShown = b; break;
                        case "Azan": s.Azan = b; break;
                        case "AzanFile": s.AzanFile = v; break;
                        case "FajrAzanFile": s.FajrAzanFile = v; break;
                        case "FajrSilent": s.FajrSilent = b; break;
                        case "RamadanMode": s.RamadanMode = b; break;
                        case "SaharRemind": s.SaharRemind = n; break;
                        case "HijriOffset": s.HijriOffset = Math.Max(-Hijri.MaxOffset, Math.Min(Hijri.MaxOffset, n)); break;
                        case "AzanVolume":
                            // A broken value keeps the default instead of muting the azan
                            int volume;
                            if (int.TryParse(v, out volume)) s.AzanVolume = Math.Max(0, Math.Min(100, volume));
                            break;
                        case "Offsets":
                            var parts = v.Split(',');
                            for (int i = 0; i < parts.Length && i < 6; i++) int.TryParse(parts[i], out s.Offsets[i]);
                            break;
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return s;
        }

        public void Save()
        {
            var b = new StringBuilder();
            b.AppendLine("Language=" + Language);
            b.AppendLine("City=" + City);
            b.AppendLine("Shafi=" + Shafi);
            b.AppendLine("RemindBefore=" + RemindBefore);
            b.AppendLine("Notifications=" + Notifications);
            b.AppendLine("Sound=" + Sound);
            b.AppendLine("Widget=" + Widget);
            b.AppendLine("Bits=" + Bits);
            b.AppendLine("ResourceAlerts=" + ResourceAlerts);
            b.AppendLine("WidgetOffset=" + WidgetOffset);
            b.AppendLine("AutoStartInitialized=" + AutoStartInitialized);
            b.AppendLine("BackgroundHintShown=" + BackgroundHintShown);
            b.AppendLine("Offsets=" + string.Join(",", Offsets));
            b.AppendLine("Azan=" + Azan);
            b.AppendLine("AzanFile=" + AzanFile);
            b.AppendLine("FajrAzanFile=" + FajrAzanFile);
            b.AppendLine("FajrSilent=" + FajrSilent);
            b.AppendLine("RamadanMode=" + RamadanMode);
            b.AppendLine("SaharRemind=" + SaharRemind);
            b.AppendLine("HijriOffset=" + HijriOffset);
            b.AppendLine("AzanVolume=" + AzanVolume);
            try
            {
                SafeFile.WriteAllText(path, b.ToString());
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    /// <summary>Start with Windows (current user only).</summary>
    public static class AutoStart
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string ValueName = "NamozMonitor";

        public static bool Enabled
        {
            get
            {
                using (var k = Registry.CurrentUser.OpenSubKey(RunKey))
                    return k != null && k.GetValue(ValueName) != null;
            }
            set
            {
                using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (value)
                        k.SetValue(ValueName, "\"" + System.Reflection.Assembly.GetExecutingAssembly().Location + "\" --tray");
                    else
                        k.DeleteValue(ValueName, false);
                }
            }
        }
    }
}
