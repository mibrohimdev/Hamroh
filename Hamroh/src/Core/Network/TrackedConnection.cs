using System;

namespace Hamroh.Core.Network
{
    /// <summary>A connection together with what was learned from watching it.</summary>
    public sealed class TrackedConnection
    {
        public Connection Connection;
        public ConnectionDirection Direction;
        public DateTime FirstSeen;
    }
}
