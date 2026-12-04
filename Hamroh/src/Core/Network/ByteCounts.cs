using System.Collections.Generic;
using System.Globalization;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// Bytes per TCP connection that the traffic helper has reported and the history has not
    /// taken yet. A line is "local|port|remote|port|sent|received". Safe to use from two threads.
    /// </summary>
    public sealed class ByteCounts
    {
        // Connections that are never taken must not pile up
        const int MaxPending = 5000;

        readonly Dictionary<string, long[]> pending = new Dictionary<string, long[]>();

        /// <summary>Unlike Connection.Key it has no process id, only the two ends.</summary>
        public static string Key(Connection c)
        {
            return c.LocalAddress + "|" + c.LocalPort + "|" + c.RemoteAddress + "|" + c.RemotePort;
        }

        public static string Line(Connection c, long sent, long received)
        {
            return Key(c) + "|" + sent.ToString(CultureInfo.InvariantCulture) + "|" +
                   received.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>False for anything that is not a line.</summary>
        public bool Add(string line)
        {
            var parts = line.Split('|');
            long sent, received;
            if (parts.Length != 6 ||
                !long.TryParse(parts[4], NumberStyles.None, CultureInfo.InvariantCulture, out sent) ||
                !long.TryParse(parts[5], NumberStyles.None, CultureInfo.InvariantCulture, out received)) return false;
            string key = string.Join("|", parts, 0, 4);
            lock (pending)
            {
                long[] sum;
                if (!pending.TryGetValue(key, out sum))
                {
                    if (pending.Count >= MaxPending) pending.Clear();
                    pending.Add(key, sum = new long[2]);
                }
                sum[0] += sent;
                sum[1] += received;
            }
            return true;
        }

        /// <summary>Returns and forgets what was counted for a connection.</summary>
        public bool Take(string key, out long sent, out long received)
        {
            lock (pending)
            {
                long[] sum;
                bool found = pending.TryGetValue(key, out sum);
                sent = found ? sum[0] : 0;
                received = found ? sum[1] : 0;
                if (found) pending.Remove(key);
                return found;
            }
        }
    }
}
