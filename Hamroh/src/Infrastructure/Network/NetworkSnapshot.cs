using System.Collections.Generic;
using System.Net;
using Hamroh.Core.Network;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>The connections at one moment with their programs. Reading it takes a while.</summary>
    public sealed class NetworkSnapshot
    {
        public List<Connection> Connections;
        public Dictionary<int, ProgramInfo> Programs;
        /// <summary>Null when the DNS cache was not read this time.</summary>
        public Dictionary<IPAddress, string> Names;

        /// <summary>
        /// The DNS cache is read when asked, and also when there is an internet address that is
        /// not in "lookedUp": a cache entry can expire before the next regular read.
        /// </summary>
        public static NetworkSnapshot Read(bool readDns, ICollection<IPAddress> lookedUp = null)
        {
            var connections = ConnectionReader.Read();
            readDns = readDns || (lookedUp != null && HasNewAddress(connections, lookedUp));
            var ids = new List<int>();
            foreach (var c in connections) ids.Add(c.ProcessId);
            return new NetworkSnapshot
            {
                Connections = connections,
                Programs = ProgramReader.Read(ids),
                Names = readDns ? DnsCacheReader.Read() : null
            };
        }

        public static bool HasNewAddress(IList<Connection> connections, ICollection<IPAddress> lookedUp)
        {
            foreach (var c in connections)
                if (ConnectionViews.Includes(ConnectionView.Internet, c) && !lookedUp.Contains(c.RemoteAddress))
                    return true;
            return false;
        }
    }
}
