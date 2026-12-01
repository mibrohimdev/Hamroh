using System;

namespace NamozMonitor.Infrastructure.Monitoring
{
    /// <summary>
    /// CPU, RAM and network speed, read directly through the Win32 API.
    /// PerformanceCounter / WMI are not used — they are much heavier.
    /// </summary>
    public sealed class SystemStats : IDisposable
    {
        readonly CpuMeter cpu = new CpuMeter();
        readonly MemoryMeter memory = new MemoryMeter();
        readonly NetworkMeter network = new NetworkMeter();

        public double Cpu { get { return cpu.Percent; } }
        public double RamPercent { get { return memory.Percent; } }
        public double RamUsedGb { get { return memory.UsedGb; } }
        public double RamTotalGb { get { return memory.TotalGb; } }
        public double DownBytesPerSec { get { return network.DownBytesPerSec; } }
        public double UpBytesPerSec { get { return network.UpBytesPerSec; } }
        public bool Online { get { return network.Online; } }
        /// <summary>Bytes since the last sample (for traffic totals).</summary>
        public long DownDelta { get { return network.DownDelta; } }
        public long UpDelta { get { return network.UpDelta; } }

        public void Sample()
        {
            cpu.Sample();
            memory.Sample();
            network.Sample();
        }

        public void Dispose()
        {
            network.Dispose();
        }
    }
}
