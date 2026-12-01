using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Hamroh.Core.Configuration;
using Hamroh.Core.Prayers;
using Hamroh.Core.Ramadan;
using Hamroh.Localization;

namespace Hamroh.Infrastructure.Storage
{
    /// <summary>
    /// The "Key=value" text format of settings.txt. A new setting needs one field in Settings
    /// and one line in the Fields table.
    /// </summary>
    static class SettingsFormat
    {
        sealed class Field
        {
            public string Key;
            public Func<Settings, object> Get;
            public Action<Settings, string> Set;
        }

        static readonly Field[] Fields =
        {
            Of("Language", s => s.Language, (s, v) => { if (Array.IndexOf(L.Codes, v) >= 0) s.Language = v; }),
            Text("City", s => s.City, (s, v) => s.City = v),
            Flag("Shafi", s => s.Shafi, (s, v) => s.Shafi = v),
            Number("RemindBefore", s => s.RemindBefore, (s, v) => s.RemindBefore = v),
            Flag("Notifications", s => s.Notifications, (s, v) => s.Notifications = v),
            Flag("Sound", s => s.Sound, (s, v) => s.Sound = v),
            Flag("Widget", s => s.Widget, (s, v) => s.Widget = v),
            Flag("Bits", s => s.Bits, (s, v) => s.Bits = v),
            Flag("ResourceAlerts", s => s.ResourceAlerts, (s, v) => s.ResourceAlerts = v),
            Number("WidgetOffset", s => s.WidgetOffset, (s, v) => s.WidgetOffset = v),
            Flag("AutoStartInitialized", s => s.AutoStartInitialized, (s, v) => s.AutoStartInitialized = v),
            Flag("BackgroundHintShown", s => s.BackgroundHintShown, (s, v) => s.BackgroundHintShown = v),
            Of("Offsets", s => string.Join(",", s.Offsets), ReadOffsets),
            Flag("Azan", s => s.Azan, (s, v) => s.Azan = v),
            Text("AzanFile", s => s.AzanFile, (s, v) => s.AzanFile = v),
            Text("FajrAzanFile", s => s.FajrAzanFile, (s, v) => s.FajrAzanFile = v),
            Flag("FajrSilent", s => s.FajrSilent, (s, v) => s.FajrSilent = v),
            Flag("RamadanMode", s => s.RamadanMode, (s, v) => s.RamadanMode = v),
            Number("SaharRemind", s => s.SaharRemind, (s, v) => s.SaharRemind = v),
            Number("HijriOffset", s => s.HijriOffset,
                (s, v) => s.HijriOffset = Math.Max(-Hijri.MaxOffset, Math.Min(Hijri.MaxOffset, v))),
            // A broken value keeps the default instead of muting the azan
            Of("AzanVolume", s => s.AzanVolume, ReadVolume),
            Of("LimitGb", s => s.LimitGb.ToString(CultureInfo.InvariantCulture), ReadLimit),
            Number("LimitStartDay", s => s.LimitStartDay,
                (s, v) => s.LimitStartDay = Math.Max(1, Math.Min(31, v))),
            Flag("LimitAlerts", s => s.LimitAlerts, (s, v) => s.LimitAlerts = v),
            Text("LimitAlertCycle", s => s.LimitAlertCycle, (s, v) => s.LimitAlertCycle = v),
            Number("LimitAlertLevel", s => s.LimitAlertLevel, (s, v) => s.LimitAlertLevel = v),
            Flag("ConnectionHistory", s => s.ConnectionHistory, (s, v) => s.ConnectionHistory = v),
            Number("HistoryDays", s => s.HistoryDays, (s, v) => s.HistoryDays = v == 30 ? 30 : 7),
            Flag("NewProgramAlerts", s => s.NewProgramAlerts, (s, v) => s.NewProgramAlerts = v),
            Flag("HidePrayers", s => s.HidePrayers, (s, v) => s.HidePrayers = v),
            Flag("HidePlans", s => s.HidePlans, (s, v) => s.HidePlans = v),
            Flag("HideNetwork", s => s.HideNetwork, (s, v) => s.HideNetwork = v),
            Flag("HideSystem", s => s.HideSystem, (s, v) => s.HideSystem = v),
            Flag("HideHomePlans", s => s.HideHomePlans, (s, v) => s.HideHomePlans = v),
            Flag("HideHomeSystem", s => s.HideHomeSystem, (s, v) => s.HideHomeSystem = v)
        };

        static Field Of(string key, Func<Settings, object> get, Action<Settings, string> set)
        {
            return new Field { Key = key, Get = get, Set = set };
        }

        static Field Text(string key, Func<Settings, string> get, Action<Settings, string> set)
        {
            return Of(key, s => get(s), set);
        }

        static Field Flag(string key, Func<Settings, bool> get, Action<Settings, bool> set)
        {
            return Of(key, s => get(s), (s, v) => set(s, v == "True"));
        }

        /// <summary>A value that is not a number is read as 0.</summary>
        static Field Number(string key, Func<Settings, int> get, Action<Settings, int> set)
        {
            return Of(key, s => get(s), (s, v) =>
            {
                int n;
                int.TryParse(v, out n);
                set(s, n);
            });
        }

        static void ReadOffsets(Settings settings, string value)
        {
            var parts = value.Split(',');
            for (int i = 0; i < parts.Length && i < PrayerSlot.Count; i++) int.TryParse(parts[i], out settings.Offsets[i]);
        }

        static void ReadVolume(Settings settings, string value)
        {
            int volume;
            if (int.TryParse(value, out volume)) settings.AzanVolume = Math.Max(0, Math.Min(100, volume));
        }

        static void ReadLimit(Settings settings, string value)
        {
            double gb;
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out gb) && gb > 0 && gb <= 100000)
                settings.LimitGb = gb;
        }

        /// <summary>Unknown keys and broken lines are skipped.</summary>
        public static void Read(IEnumerable<string> lines, Settings settings)
        {
            var byKey = new Dictionary<string, Field>();
            foreach (var field in Fields) byKey.Add(field.Key, field);
            foreach (var line in lines)
            {
                int eq = line.IndexOf('=');
                Field known;
                if (eq >= 0 && byKey.TryGetValue(line.Substring(0, eq), out known))
                    known.Set(settings, line.Substring(eq + 1));
            }
        }

        public static string Write(Settings settings)
        {
            var text = new StringBuilder();
            foreach (var field in Fields) text.AppendLine(field.Key + "=" + field.Get(settings));
            return text.ToString();
        }
    }
}
