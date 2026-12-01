using System;

namespace Hamroh.Core.Network
{
    /// <summary>The traffic of a day, a week or a month. Both dates are included.</summary>
    public struct TrafficPeriod
    {
        public DateTime First, Last;
        public Traffic Traffic;
    }
}
