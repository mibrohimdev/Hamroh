using System;
using Hamroh.Core.Prayers;
using Hamroh.Core.Ramadan;

namespace Hamroh.UI.Main
{
    /// <summary>What changes every second.</summary>
    public sealed class DashboardState
    {
        public DateTime Now;
        public DateTime[] Today;
        public PrayerStatus Status;
        public Fast Fast;           // null outside Ramadan
    }
}
