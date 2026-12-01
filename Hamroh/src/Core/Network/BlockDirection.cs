using System;

namespace Hamroh.Core.Network
{
    /// <summary>Which traffic a block stops.</summary>
    [Flags]
    public enum BlockDirection
    {
        In = 1,
        Out = 2,
        Both = In | Out
    }
}
