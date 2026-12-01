using System.Runtime.InteropServices;

namespace NamozMonitor.Infrastructure.Monitoring
{
    /// <summary>Physical memory usage.</summary>
    sealed class MemoryMeter
    {
        [StructLayout(LayoutKind.Sequential)]
        struct MEMORYSTATUSEX
        {
            public uint Length, MemoryLoad;
            public ulong TotalPhys, AvailPhys, TotalPageFile, AvailPageFile, TotalVirtual, AvailVirtual, AvailExtendedVirtual;
        }

        [DllImport("kernel32.dll")]
        static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

        public double Percent { get; private set; }
        public double UsedGb { get; private set; }
        public double TotalGb { get; private set; }

        public void Sample()
        {
            var m = new MEMORYSTATUSEX();
            m.Length = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            if (!GlobalMemoryStatusEx(ref m)) return;
            const double Gb = 1024.0 * 1024 * 1024;
            Percent = m.MemoryLoad;
            TotalGb = m.TotalPhys / Gb;
            UsedGb = (m.TotalPhys - m.AvailPhys) / Gb;
        }
    }
}
