using System;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// One line of the history: a program and an internet address on one day. Repeated
    /// connections between the same two only move LastSeen.
    /// </summary>
    public sealed class ConnectionRecord
    {
        public DateTime FirstSeen, LastSeen;
        public string Program = "";
        public string Path = "";
        public string Address = "";
        public int Port;
        public bool Incoming;
        /// <summary>Windows has not reported the direction; Incoming is our own guess.</summary>
        public bool DirectionGuessed;
        /// <summary>Empty if it was not in the DNS cache.</summary>
        public string Domain = "";
        /// <summary>Counted TCP data bytes; zero while nothing was counting.</summary>
        public long BytesSent, BytesReceived;

        public string Key
        {
            get
            {
                // An incoming connection is identified by the local port it came to
                return FirstSeen.Date.Ticks + "|" + (Path.Length > 0 ? Path : Program) + "|" + Address + "|" +
                       Port + "|" + Incoming;
            }
        }
    }
}
