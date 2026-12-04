using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Hamroh.Core.Network;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>
    /// Counts the data bytes of internet TCP connections with the extended statistics of
    /// Windows. Switching the counting on needs administrator rights.
    /// </summary>
    public sealed class TcpByteMeter
    {
        [DllImport("iphlpapi.dll")]
        static extern uint GetPerTcpConnectionEStats(byte[] row, int type, [Out] byte[] rw, uint rwVersion, uint rwSize,
            IntPtr ros, uint rosVersion, uint rosSize, [Out] byte[] rod, uint rodVersion, uint rodSize);
        [DllImport("iphlpapi.dll")]
        static extern uint GetPerTcp6ConnectionEStats(byte[] row, int type, [Out] byte[] rw, uint rwVersion, uint rwSize,
            IntPtr ros, uint rosVersion, uint rosSize, [Out] byte[] rod, uint rodVersion, uint rodSize);
        [DllImport("iphlpapi.dll")]
        static extern uint SetPerTcpConnectionEStats(byte[] row, int type, byte[] rw, uint rwVersion, uint rwSize, uint offset);
        [DllImport("iphlpapi.dll")]
        static extern uint SetPerTcp6ConnectionEStats(byte[] row, int type, byte[] rw, uint rwVersion, uint rwSize, uint offset);

        // TCP_ESTATS_TYPE.TcpConnectionEstatsData. TCP_ESTATS_DATA_ROD_v0 is 96 bytes with
        // DataBytesOut at 0 and DataBytesIn at 16; TCP_ESTATS_DATA_RW_v0 is one BOOLEAN
        const int Data = 1, RodSize = 96, BytesOut = 0, BytesIn = 16;
        const int Tcp4RowSize = 20;
        const uint Success = 0;

        Dictionary<string, long[]> last = new Dictionary<string, long[]>();

        /// <summary>One line for each connection that moved data since the previous call.</summary>
        public List<string> Read(IList<Connection> connections)
        {
            var lines = new List<string>();
            var next = new Dictionary<string, long[]>();
            foreach (var c in connections)
            {
                if (c.Udp || c.WindowsRow == null || !ConnectionViews.Includes(ConnectionView.Internet, c)) continue;
                string key = ByteCounts.Key(c);
                long[] before, now;
                bool enabled;
                if (!Query(c.WindowsRow, out enabled, out now)) continue;
                if (!last.TryGetValue(key, out before))
                {
                    // Counting that was already on includes bytes from before we started
                    if (enabled) before = now;
                    else if (Enable(c.WindowsRow)) before = new long[2];
                    else continue;
                }
                next[key] = now;
                long sent = Math.Max(0, now[0] - before[0]), received = Math.Max(0, now[1] - before[1]);
                if (sent > 0 || received > 0) lines.Add(ByteCounts.Line(c, sent, received));
            }
            last = next;
            return lines;
        }

        static bool Query(byte[] row, out bool enabled, out long[] bytes)
        {
            var rw = new byte[1];
            var rod = new byte[RodSize];
            uint result = row.Length == Tcp4RowSize
                ? GetPerTcpConnectionEStats(row, Data, rw, 0, 1, IntPtr.Zero, 0, 0, rod, 0, RodSize)
                : GetPerTcp6ConnectionEStats(row, Data, rw, 0, 1, IntPtr.Zero, 0, 0, rod, 0, RodSize);
            enabled = rw[0] == 1;
            // The values mean nothing while counting is off
            bytes = enabled
                ? new[] { BitConverter.ToInt64(rod, BytesOut), BitConverter.ToInt64(rod, BytesIn) }
                : new long[2];
            return result == Success;
        }

        static bool Enable(byte[] row)
        {
            var on = new byte[] { 1 };
            return (row.Length == Tcp4RowSize
                ? SetPerTcpConnectionEStats(row, Data, on, 0, 1, 0)
                : SetPerTcp6ConnectionEStats(row, Data, on, 0, 1, 0)) == Success;
        }
    }
}
