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
            // Windows doesn't say who started a connection. If its process is listening on the
            // same local port, the other side most likely did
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
                    tracked = new TrackedConnection
                    {
                        FirstSeen = now,
                        Direction = c.IsOpenPort ? ConnectionDirection.None
                            : listening.Contains(c.ProcessId + "|" + c.LocalPort) ? ConnectionDirection.Incoming
                            : ConnectionDirection.Outgoing
                    };
                }
                // The state may have changed since the previous snapshot
                tracked.Connection = c;
                next.Add(key, tracked);
                result.Add(tracked);
            }
            known = next;
            return result;
        }
    }
}
