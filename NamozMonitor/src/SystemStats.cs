using System;
using System.Runtime.InteropServices;

namespace NamozMonitor
{
    /// <summary>
    /// CPU, RAM and network speed are read directly through the Win32 API.
    /// PerformanceCounter / WMI are not used — they are much heavier.
    /// </summary>
    public sealed class SystemStats : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)]
        struct MEMORYSTATUSEX
        {
            public uint Length, MemoryLoad;
            public ulong TotalPhys, AvailPhys, TotalPageFile, AvailPageFile, TotalVirtual, AvailVirtual, AvailExtendedVirtual;
        }

        [DllImport("kernel32.dll")]
        static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
        [DllImport("kernel32.dll")]
        static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);
        [DllImport("iphlpapi.dll")]
        static extern uint GetBestInterface(uint destAddr, out uint index);
        [DllImport("iphlpapi.dll")]
        static extern uint GetIfEntry2(IntPtr row);

        // Offsets of the needed fields in the MIB_IF_ROW2 structure
        const int RowSize = 1352, IndexOffset = 8, InOctetsOffset = 1208, OutOctetsOffset = 1280;

        readonly IntPtr row = Marshal.AllocHGlobal(RowSize);
        static readonly byte[] Zero = new byte[RowSize];

        long lastIdle, lastTotal;
        uint lastInterface;
        long lastIn, lastOut, lastTick;
        readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();

        public double Cpu { get; private set; }
        public double RamPercent { get; private set; }
        public double RamUsedGb { get; private set; }
        public double RamTotalGb { get; private set; }
        public double DownBytesPerSec { get; private set; }
        public double UpBytesPerSec { get; private set; }
        public bool Online { get; private set; }
        /// <summary>Bytes since the last sample (for traffic totals).</summary>
        public long DownDelta { get; private set; }
        public long UpDelta { get; private set; }

        public void Sample()
        {
            DownDelta = UpDelta = 0;
            SampleCpu();
            SampleRam();
            SampleNetwork();
        }

        void SampleCpu()
        {
            long idle, kernel, user;
            if (!GetSystemTimes(out idle, out kernel, out user)) return;
            long total = kernel + user; // kernel time includes idle time
            long dt = total - lastTotal, di = idle - lastIdle;
            if (lastTotal != 0 && dt > 0)
                Cpu = Math.Max(0, Math.Min(100, 100.0 * (dt - di) / dt));
            lastTotal = total;
            lastIdle = idle;
        }

        void SampleRam()
        {
            var m = new MEMORYSTATUSEX();
            m.Length = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            if (!GlobalMemoryStatusEx(ref m)) return;
            const double Gb = 1024.0 * 1024 * 1024;
            RamPercent = m.MemoryLoad;
            RamTotalGb = m.TotalPhys / Gb;
            RamUsedGb = (m.TotalPhys - m.AvailPhys) / Gb;
        }

        void SampleNetwork()
        {
            // Only the internet-facing adapter is measured (virtual adapters are not counted twice).
            // GetBestInterface only reads the routing table; it sends no packets.
            uint index;
            long now = clock.ElapsedMilliseconds;
            if (GetBestInterface(0x08080808, out index) != 0)
            {
                Online = false;
                DownBytesPerSec = UpBytesPerSec = 0;
                lastInterface = 0;
                return;
            }

            Marshal.Copy(Zero, 0, row, RowSize);
            Marshal.WriteInt32(row, IndexOffset, (int)index);
            if (GetIfEntry2(row) != 0)
            {
                Online = false;
                DownBytesPerSec = UpBytesPerSec = 0;
                lastInterface = 0;
                return;
            }

            Online = true;
            long input = Marshal.ReadInt64(row, InOctetsOffset);
            long output = Marshal.ReadInt64(row, OutOctetsOffset);
            double seconds = (now - lastTick) / 1000.0;
            if (index == lastInterface && seconds > 0)
            {
                DownDelta = Math.Max(0, input - lastIn);
                UpDelta = Math.Max(0, output - lastOut);
                DownBytesPerSec = DownDelta / seconds;
                UpBytesPerSec = UpDelta / seconds;
            }
            else
            {
                DownBytesPerSec = UpBytesPerSec = 0;
            }
            lastInterface = index;
            lastIn = input;
            lastOut = output;
            lastTick = now;
        }

        public static string FormatSpeed(double bytesPerSec, bool bits)
        {
            double v = bits ? bytesPerSec * 8 : bytesPerSec;
            double k = bits ? 1000 : 1024;
            string[] units = bits ? new[] { "Kbit/s", "Mbit/s", "Gbit/s" } : new[] { "KB/s", "MB/s", "GB/s" };
            v /= k;
            int i = 0;
            while (v >= 1000 && i < units.Length - 1) { v /= k; i++; }
            string number = v >= 100 || (i == 0 && v >= 10) ? v.ToString("0") : v.ToString("0.0");
            return number + " " + units[i];
        }

        public static string FormatBytes(long bytes)
        {
            string[] units = { "KB", "MB", "GB", "TB" };
            double v = bytes / 1024.0;
            int i = 0;
            while (v >= 1000 && i < units.Length - 1) { v /= 1024; i++; }
            return (v >= 100 || i == 0 ? v.ToString("0") : i >= 2 ? v.ToString("0.00") : v.ToString("0.0")) + " " + units[i];
        }

        public void Dispose()
        {
            Marshal.FreeHGlobal(row);
        }
    }
}
