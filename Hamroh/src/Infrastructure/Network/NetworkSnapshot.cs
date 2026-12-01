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

        public static NetworkSnapshot Read(bool readDns)
        {
            var connections = ConnectionReader.Read();
            var ids = new List<int>();
            foreach (var c in connections) ids.Add(c.ProcessId);
            return new NetworkSnapshot
            {
                Connections = connections,
                Programs = ProgramReader.Read(ids),
                Names = readDns ? DnsCacheReader.Read() : null
            };
        }
    }
}
