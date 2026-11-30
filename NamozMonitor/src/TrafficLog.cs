using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace NamozMonitor
{
    public struct Traffic
    {
        public long Down, Up;
    }

    /// <summary>
    /// Kunlik internet sarfi. Faqat dastur ishlab turgan paytdagi trafik sanaladi.
    /// Diskka daqiqada bir marta va dastur yopilganda yoziladi.
    /// </summary>
    public sealed class TrafficLog
    {
        const int KeepDays = 400;
        readonly string path;
        readonly SortedDictionary<DateTime, Traffic> days = new SortedDictionary<DateTime, Traffic>();
        bool dirty;

        public TrafficLog(string path)
        {
            this.path = path;
            Load();
        }

        public static string DefaultPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "NamozMonitor", "traffic.txt");
            }
        }

        public void Add(DateTime now, long down, long up)
        {
            if (down <= 0 && up <= 0) return;
            Traffic t;
            days.TryGetValue(now.Date, out t);
            t.Down += down;
            t.Up += up;
            days[now.Date] = t;
            dirty = true;
        }

        public Traffic Day(DateTime date)
        {
            Traffic t;
            days.TryGetValue(date.Date, out t);
            return t;
        }

        public Traffic Month(DateTime date)
        {
            var sum = new Traffic();
            foreach (var pair in days)
            {
                if (pair.Key.Year != date.Year || pair.Key.Month != date.Month) continue;
                sum.Down += pair.Value.Down;
                sum.Up += pair.Value.Up;
            }
            return sum;
        }

        void Load()
        {
            try
            {
                if (!File.Exists(path)) return;
                foreach (var line in File.ReadAllLines(path))
                {
                    var parts = line.Split(';');
                    DateTime date;
                    long down, up;
                    if (parts.Length == 3 &&
                        DateTime.TryParseExact(parts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date) &&
                        long.TryParse(parts[1], out down) && long.TryParse(parts[2], out up))
                        days[date] = new Traffic { Down = down, Up = up };
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public void Save()
        {
            if (!dirty) return;
            var text = new StringBuilder();
            DateTime oldest = DateTime.Today.AddDays(-KeepDays);
            foreach (var pair in days)
                if (pair.Key >= oldest)
                    text.AppendLine(pair.Key.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ";" +
                                    pair.Value.Down + ";" + pair.Value.Up);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                // Avval vaqtinchalik faylga: elektr o'chsa ham eski hisob buzilmaydi
                string temp = path + ".tmp";
                File.WriteAllText(temp, text.ToString());
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
                dirty = false;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
