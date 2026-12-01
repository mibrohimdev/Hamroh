using NamozMonitor.Core.Monitoring;
using NamozMonitor.Infrastructure.Monitoring;
using NamozMonitor.Infrastructure.Storage;

namespace NamozMonitor.UI.Main
{
    /// <summary>Values that more than one page shows in the same way.</summary>
    static class DisplayText
    {
        public static string Percent(double value)
        {
            return value.ToString("0") + "%";
        }

        public static string RamUsage(SystemStats stats)
        {
            return stats.RamUsedGb.ToString("0.0") + " / " + stats.RamTotalGb.ToString("0.0") + " GB";
        }

        public static string Traffic(Traffic traffic)
        {
            return "↓ " + ByteFormat.Size(traffic.Down) + "  ↑ " + ByteFormat.Size(traffic.Up);
        }
    }
}
