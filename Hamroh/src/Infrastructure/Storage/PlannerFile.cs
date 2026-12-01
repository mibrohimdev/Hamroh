using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Hamroh.Core.Prayers;
using Hamroh.Core.Reminders;
using Hamroh.Infrastructure.Diagnostics;

namespace Hamroh.Infrastructure.Storage
{
    /// <summary>
    /// planner.txt: one reminder or task per line, fields separated by tabs. This is text the
    /// user typed, so the file is never overwritten if it could not be read.
    /// </summary>
    public sealed class PlannerFile
    {
        const string TimeFormat = "yyyy-MM-dd HH:mm:ss";
        const int ReminderFields = 17, TaskFields = 6;

        readonly string path;
        // Lines this version can't read are written back unchanged
        readonly List<string> unknown = new List<string>();
        bool unreadable;
        int savedVersion;

        public PlannerFile(string path)
        {
            this.path = path;
        }

        public void Load(Planner planner)
        {
            try
            {
                if (File.Exists(path))
                    foreach (var line in File.ReadAllLines(path))
                    {
                        if (line.Length == 0) continue;
                        if (!Read(planner, line.Split('\t'))) unknown.Add(line);
                    }
            }
            catch (IOException ex) { Block(ex); }
            catch (UnauthorizedAccessException ex) { Block(ex); }
            savedVersion = planner.Version;
        }

        void Block(Exception ex)
        {
            unreadable = true;
            ErrorLog.Write(ex);
        }

        /// <summary>Writes the file if the planner changed. A failed write is tried again later.</summary>
        public void Save(Planner planner)
        {
            if (unreadable || planner.Version == savedVersion) return;
            var text = new StringBuilder();
            foreach (var r in planner.Reminders)
                text.AppendLine(Line("R", r.Id, r.Title, r.Note, Time(r.Date), r.Time.Ticks.ToString(CultureInfo.InvariantCulture),
                    Number(r.Prayer), Number(r.OffsetMinutes), Number((int)r.Repeat), Number(r.Days), Flag(r.Sound),
                    Flag(r.Enabled), Time(r.Since), Time(r.DoneDate), Time(r.NotifiedDate), Time(r.SnoozedUntil),
                    Time(r.SnoozedDate)));
            foreach (var t in planner.Tasks)
                text.AppendLine(Line("T", t.Id, t.Title, Number((int)t.Priority), Time(t.Created), Time(t.DoneAt)));
            foreach (var line in unknown) text.AppendLine(line);
            try
            {
                int version = planner.Version;
                SafeFile.WriteAllText(path, text.ToString());
                savedVersion = version;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        static bool Read(Planner planner, string[] f)
        {
            if (f[0] == "R" && f.Length == ReminderFields)
            {
                var r = new Reminder { Id = f[1], Title = Unescape(f[2]), Note = Unescape(f[3]) };
                long ticks;
                int repeat;
                bool ok = Time(f[4], out r.Date) &&
                    long.TryParse(f[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out ticks) &&
                    ticks >= 0 && ticks < TimeSpan.TicksPerDay &&
                    Number(f[6], out r.Prayer) && r.Prayer >= Reminder.NoPrayer && r.Prayer < PrayerSlot.Count &&
                    Number(f[7], out r.OffsetMinutes) && Math.Abs(r.OffsetMinutes) <= 24 * 60 &&
                    Number(f[8], out repeat) && repeat >= 0 && repeat <= (int)Repeat.Yearly &&
                    Number(f[9], out r.Days) &&
                    Time(f[12], out r.Since) && Time(f[13], out r.DoneDate) && Time(f[14], out r.NotifiedDate) &&
                    Time(f[15], out r.SnoozedUntil) && Time(f[16], out r.SnoozedDate);
                if (!ok) return false;
                r.Time = new TimeSpan(long.Parse(f[5], CultureInfo.InvariantCulture));
                r.Repeat = (Repeat)int.Parse(f[8], CultureInfo.InvariantCulture);
                r.Sound = f[10] == "1";
                r.Enabled = f[11] == "1";
                planner.Reminders.Add(r);
                return true;
            }
            if (f[0] == "T" && f.Length == TaskFields)
            {
                var t = new TaskItem { Id = f[1], Title = Unescape(f[2]) };
                int priority;
                if (!Number(f[3], out priority) || priority < 0 || priority > (int)TaskPriority.High ||
                    !Time(f[4], out t.Created) || !Time(f[5], out t.DoneAt)) return false;
                t.Priority = (TaskPriority)priority;
                planner.Tasks.Add(t);
                return true;
            }
            return false;
        }

        static string Line(string kind, string id, params string[] fields)
        {
            var line = new StringBuilder(kind).Append('\t').Append(id);
            foreach (var field in fields) line.Append('\t').Append(Escape(field));
            return line.ToString();
        }

        // Titles and notes may contain tabs and line breaks
        static string Escape(string value)
        {
            return value.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\r", "\\r").Replace("\n", "\\n");
        }

        static string Unescape(string value)
        {
            var text = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == '\\' && i + 1 < value.Length)
                {
                    char next = value[++i];
                    c = next == 't' ? '\t' : next == 'r' ? '\r' : next == 'n' ? '\n' : next;
                }
                text.Append(c);
            }
            return text.ToString();
        }

        static string Number(int value) { return value.ToString(CultureInfo.InvariantCulture); }

        static bool Number(string text, out int value)
        {
            return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
        }

        static string Flag(bool value) { return value ? "1" : "0"; }

        static string Time(DateTime value) { return value.ToString(TimeFormat, CultureInfo.InvariantCulture); }

        static bool Time(string text, out DateTime value)
        {
            return DateTime.TryParseExact(text, TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
        }
    }
}
