using System;
using System.Globalization;
using System.IO;
using System.Text;
using Hamroh.Core.Network;

namespace Hamroh.Infrastructure.Storage
{
    /// <summary>The history file: one record per line, with tabs between the fields.</summary>
    public static class ConnectionHistoryFile
    {
        const string TimeFormat = "yyyy-MM-dd HH:mm:ss";
        const int Fields = 8;
        // Lines of connections with counted bytes have two more fields: sent and received
        const int FieldsWithBytes = 10;
        // A direction that Windows reported has this mark. Without it the direction is a guess,
        // as in every file saved before Windows was asked
        const string Reported = "+";

        /// <summary>Adds the saved records. Broken lines and unreadable files are skipped.</summary>
        public static void Load(string path, ConnectionHistory history)
        {
            try
            {
                if (!File.Exists(path)) return;
                foreach (var line in File.ReadAllLines(path))
                {
                    var parts = line.Split('\t');
                    DateTime first, last;
                    int port;
                    long sent = 0, received = 0;
                    if ((parts.Length != Fields && parts.Length != FieldsWithBytes) || !Time(parts[0], out first) || !Time(parts[1], out last) ||
                        !int.TryParse(parts[5], out port)) continue;
                    if (parts.Length == FieldsWithBytes &&
                        (!long.TryParse(parts[8], out sent) || !long.TryParse(parts[9], out received))) continue;
                    history.Add(new ConnectionRecord
                    {
                        FirstSeen = first, LastSeen = last, Program = parts[2], Path = parts[3],
                        Address = parts[4], Port = port, Incoming = parts[6].TrimEnd(Reported[0]) == "in",
                        DirectionGuessed = !parts[6].EndsWith(Reported, StringComparison.Ordinal), Domain = parts[7],
                        BytesSent = sent, BytesReceived = received
                    });
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        /// <summary>An empty history removes the file. False if it could not be written.</summary>
        public static bool Save(string path, ConnectionHistory history)
        {
            try
            {
                if (history.Count == 0)
                {
                    File.Delete(path);
                    File.Delete(path + ".tmp");
                    return true;
                }
                var text = new StringBuilder();
                foreach (var r in history.Find(null))
                {
                    text.Append(string.Join("\t", new[]
                    {
                        Time(r.FirstSeen), Time(r.LastSeen), Clean(r.Program), Clean(r.Path), Clean(r.Address),
                        r.Port.ToString(CultureInfo.InvariantCulture),
                        (r.Incoming ? "in" : "out") + (r.DirectionGuessed ? "" : Reported), Clean(r.Domain)
                    }));
                    if (r.BytesSent > 0 || r.BytesReceived > 0)
                        text.Append("\t" + r.BytesSent.ToString(CultureInfo.InvariantCulture) +
                                    "\t" + r.BytesReceived.ToString(CultureInfo.InvariantCulture));
                    text.AppendLine();
                }
                SafeFile.WriteAllText(path, text.ToString());
                return true;
            }
            // The folder doesn't exist yet: there is nothing to delete
            catch (DirectoryNotFoundException) { return history.Count == 0; }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }

        static string Time(DateTime time)
        {
            return time.ToString(TimeFormat, CultureInfo.InvariantCulture);
        }

        static bool Time(string text, out DateTime time)
        {
            return DateTime.TryParseExact(text, TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);
        }

        /// <summary>A domain name comes from outside, so it must not break the line format.</summary>
        static string Clean(string value)
        {
            return value.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }
    }
}
