using System.Net;

namespace Hamroh.Core.Network
{
    /// <summary>One TCP connection, listening port or UDP socket and the process that owns it.</summary>
    public sealed class Connection
    {
        public bool Udp;
        public IPAddress LocalAddress;
        public int LocalPort;
        /// <summary>Null for a listening port and for UDP: Windows doesn't report it.</summary>
        public IPAddress RemoteAddress;
        public int RemotePort;
        public ConnectionState State;
        public int ProcessId;
        /// <summary>
        /// Who opened a TCP connection, as Windows reports it. None for an open port, and
        /// when Windows gave no answer.
        /// </summary>
        public ConnectionDirection ReportedDirection;
        /// <summary>The bytes Windows identifies a TCP connection with; null without a direction.</summary>
        public byte[] WindowsRow;

        /// <summary>Waiting for others to connect or send.</summary>
        public bool IsOpenPort { get { return Udp || State == ConnectionState.Listening; } }

        public IpScope Scope { get { return IpScopes.Of(RemoteAddress); } }

        /// <summary>Identifies the same connection in the next snapshot.</summary>
        public string Key
        {
            get
            {
                return (Udp ? "U|" : "T|") + ProcessId + "|" + LocalAddress + "|" + LocalPort + "|" +
                       RemoteAddress + "|" + RemotePort;
            }
        }
    }
}
