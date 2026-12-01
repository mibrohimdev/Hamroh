using NamozMonitor.Core.Monitoring;
using NamozMonitor.Infrastructure.Monitoring;

namespace NamozMonitor.UI.Main
{
    /// <summary>
    /// Graph data shared by the pages. It is collected even while the window is hidden (very cheap).
    /// </summary>
    sealed class UsageHistory
    {
        public readonly History Cpu = new History(), Ram = new History();
        public readonly History Down = new History(), Up = new History();

        public void Push(SystemStats stats)
        {
            Cpu.Push(stats.Cpu);
            Ram.Push(stats.RamPercent);
            Down.Push(stats.DownBytesPerSec);
            Up.Push(stats.UpBytesPerSec);
        }
    }
}
