using System;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Core.Ramadan;

namespace NamozMonitor.UI.Main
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
