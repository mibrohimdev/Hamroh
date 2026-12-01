using System;
using System.Collections.Generic;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// Follows connections from one snapshot to the next. A connection that is gone is
    /// forgotten; nothing is stored on disk.
    /// </summary>
    public sealed class ConnectionTracker
    {
        Dictionary<string, TrackedConnection> known = new Dictionary<string, TrackedConnection>();

        public List<TrackedConnection> Update(IList<Connection> snapshot, DateTime now)
        {
            // Only for connections whose direction Windows has not reported: if the process is
            // listening on the same local port, the other side most likely started it
            var listening = new HashSet<string>();
            foreach (var c in snapshot)
                if (!c.Udp && c.State == ConnectionState.Listening) listening.Add(c.ProcessId + "|" + c.LocalPort);

            var next = new Dictionary<string, TrackedConnection>();
            var result = new List<TrackedConnection>();
            foreach (var c in snapshot)
            {
                string key = c.Key;
                if (next.ContainsKey(key)) continue;
                TrackedConnection tracked;
                if (!known.TryGetValue(key, out tracked))
                {
                    tracked = new TrackedConnection { FirstSeen = now };
                    if (!c.IsOpenPort)
                    {
                        tracked.Direction = listening.Contains(c.ProcessId + "|" + c.LocalPort)
                            ? ConnectionDirection.Incoming
                            : ConnectionDirection.Outgoing;
                        tracked.DirectionGuessed = true;
                    }
                }
                // The state may have changed since the previous snapshot
                tracked.Connection = c;
                // A known answer replaces a guess and stays when Windows stops answering
                var certain = Certain(c);
                if (certain != ConnectionDirection.None)
                {
                    tracked.Direction = certain;
                    tracked.DirectionGuessed = false;
                }
                next.Add(key, tracked);
                result.Add(tracked);
            }
            known = next;
            return result;
        }

        /// <summary>None if the direction can only be guessed.</summary>
        static ConnectionDirection Certain(Connection c)
        {
            if (c.IsOpenPort) return ConnectionDirection.None;
            // These two states exist on one side only
            if (c.State == ConnectionState.SynSent) return ConnectionDirection.Outgoing;
            if (c.State == ConnectionState.SynReceived) return ConnectionDirection.Incoming;
            return c.ReportedDirection;
        }
    }
}
