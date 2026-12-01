using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Infrastructure.Storage;
using NamozMonitor.Localization;

namespace NamozMonitor.Tests
{
    static class LocalizationTests
    {
        static string Placeholders(string text)
        {
            var found = new System.Collections.Generic.SortedSet<string>();
            foreach (Match m in Regex.Matches(text, @"\{\d\}")) found.Add(m.Value);
            return string.Join("", found);
        }

        [Test]
        static void EveryTextExistsInAllLanguagesWithSamePlaceholders()
        {
            foreach (var pair in L.Table)
            {
                Assert.Equal(L.Codes.Length, pair.Value.Length, pair.Key);
                foreach (var text in pair.Value)
                {
                    Assert.True(!string.IsNullOrWhiteSpace(text), pair.Key + " bo'sh");
                    Assert.Equal(Placeholders(pair.Value[0]), Placeholders(text), pair.Key);
                }
            }
        }

        [Test]
        static void XamlUsesOnlyKnownKeys()
        {
            var assembly = Assembly.GetExecutingAssembly();
            int found = 0;
            foreach (var name in assembly.GetManifestResourceNames())
            {
                if (!name.EndsWith(".xaml")) continue;
                using (var reader = new StreamReader(assembly.GetManifestResourceStream(name)))
                {
                    foreach (Match m in Regex.Matches(reader.ReadToEnd(), @"\{DynamicResource L\.(\w+)\}"))
                    {
                        found++;
                        Assert.True(L.Table.ContainsKey(m.Groups[1].Value), name + ": noma'lum kalit: " + m.Groups[1].Value);
                    }
                }
            }
            Assert.True(found > 0, "kalit topilmadi");
        }

        [Test]
        static void LanguageSwitchesPrayerAndCityNames()
        {
            try
            {
                L.Language = "uz-Cyrl";
                Assert.Equal("Бомдод", L.Prayer(0));
                Assert.Equal("Фарғона", L.CityName("Farg'ona"));
                L.Language = "ru";
                Assert.Equal("Магриб", L.Prayer(4));
                Assert.Equal("Ташкент", L.CityName("Toshkent"));
                foreach (var city in City.All)
                    Assert.True(L.CityName(city.Name) != city.Name, "tarjima yo'q: " + city.Name);
                L.Language = "xx";
                Assert.Equal("uz", L.Language);
                Assert.Equal("Bomdod", L.Prayer(0));
            }
            finally { L.Language = "uz"; }
        }

        [Test]
        static void LanguageSettingIsSavedAndValidated()
        {
            using (var temp = new TempFolder())
            {
                string path = temp.File("settings.txt");
                var store = new SettingsStore(path);
                var s = store.Settings;
                Assert.Equal("uz", s.Language);
                s.Language = "uz-Cyrl";
                store.Save();
                Assert.Equal("uz-Cyrl", new SettingsStore(path).Settings.Language);
                File.WriteAllText(path, "Language=de");
                Assert.Equal("uz", new SettingsStore(path).Settings.Language);
            }
        }
    }
}
