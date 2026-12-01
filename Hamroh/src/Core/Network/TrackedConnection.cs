using System;

namespace Hamroh.Core.Network
{
    /// <summary>A connection together with what was learned from watching it.</summary>
    public sealed class TrackedConnection
    {
        public Connection Connection;
        public ConnectionDirection Direction;
        /// <summary>The direction is our own guess, because Windows has not reported it.</summary>
        public bool DirectionGuessed;
        public DateTime FirstSeen;
    }
}
