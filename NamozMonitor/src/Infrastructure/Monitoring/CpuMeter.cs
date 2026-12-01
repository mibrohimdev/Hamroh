using System;
using System.Runtime.InteropServices;

namespace NamozMonitor.Infrastructure.Monitoring
{
    /// <summary>CPU load since the previous sample.</summary>
    sealed class CpuMeter
    {
        [DllImport("kernel32.dll")]
        static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

        long lastIdle, lastTotal;

        public double Percent { get; private set; }

        public void Sample()
        {
            long idle, kernel, user;
            if (!GetSystemTimes(out idle, out kernel, out user)) return;
            long total = kernel + user; // kernel time includes idle time
            long dt = total - lastTotal, di = idle - lastIdle;
            if (lastTotal != 0 && dt > 0)
                Percent = Math.Max(0, Math.Min(100, 100.0 * (dt - di) / dt));
            lastTotal = total;
            lastIdle = idle;
        }
    }
}
