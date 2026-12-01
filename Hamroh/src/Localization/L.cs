using System;
using System.Collections.Generic;

namespace Hamroh.Localization
{
    /// <summary>
    /// Interface and notification texts in three languages.
    /// Each row follows the order of Codes: Uzbek (Latin), Uzbek (Cyrillic), Russian.
    /// The texts are grouped by area in the L.Texts.*.cs files.
    /// </summary>
    public static partial class L
    {
        public static readonly string[] Codes = { "uz", "uz-Cyrl", "ru" };
        /// <summary>Language names are always shown in their own script.</summary>
        public static readonly string[] LanguageNames = { "O'zbekcha", "Ўзбекча", "Русский" };

        static int current;

        /// <summary>All texts by key. A key that appears in two groups throws at startup.</summary>
        public static readonly Dictionary<string, string[]> Table =
            Merge(PageTexts(), SettingsTexts(), RamadanTexts(), AlertTexts(), NetworkTexts(),
                PlanTexts(), TimetableTexts());

        static Dictionary<string, string[]> Merge(params Dictionary<string, string[]>[] groups)
        {
            var all = new Dictionary<string, string[]>();
            foreach (var group in groups)
                foreach (var pair in group) all.Add(pair.Key, pair.Value);
            return all;
        }

        public static string Language
        {
            get { return Codes[current]; }
            set { current = Math.Max(0, Array.IndexOf(Codes, value)); }
        }

        public static string T(string key)
        {
            return Table[key][current];
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        public static string Prayer(int index)
        {
            return PrayerNames[current][index];
        }

        /// <summary>Hijri month name; months are numbered from 1.</summary>
        public static string HijriMonth(int month)
        {
            return HijriMonths[current][month - 1];
        }

        /// <summary>Settings store the Latin city name; this is for display only.</summary>
        public static string CityName(string name)
        {
            string[] translated;
            return current > 0 && Cities.TryGetValue(name, out translated) ? translated[current - 1] : name;
        }
    }
}
