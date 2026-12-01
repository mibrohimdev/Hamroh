using Hamroh.Core.Monitoring;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Monitoring;
using Hamroh.Infrastructure.Storage;

namespace Hamroh.UI.Main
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
