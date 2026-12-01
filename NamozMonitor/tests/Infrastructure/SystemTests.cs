using System;
using System.Diagnostics;
using System.Threading;
using NamozMonitor.Core.Monitoring;
using NamozMonitor.Infrastructure.Monitoring;

namespace NamozMonitor.Tests
{
    static class SystemTests
    {
        static int Alerts(ResourceWatcher watcher, DateTime start, int seconds, double cpu, bool enabled)
        {
            int alerts = 0;
            for (int i = 0; i < seconds; i++)
                if (watcher.Observe(start.AddSeconds(i), cpu, 10, enabled)) alerts++;
            return alerts;
        }

        [Test]
        static void AlertNeedsSustainedLoad()
        {
            var start = new DateTime(2026, 11, 30, 10, 0, 0);
            Assert.Equal(0, Alerts(new ResourceWatcher(), start, 29, 99, true), "29 soniya");
            Assert.Equal(1, Alerts(new ResourceWatcher(), start, 30, 99, true), "30 soniya");
            Assert.Equal(0, Alerts(new ResourceWatcher(), start, 60, 99, false), "o'chirilgan");
        }

        [Test]
        static void AlertHasCooldown()
        {
            var start = new DateTime(2026, 11, 30, 10, 0, 0);
            Assert.Equal(1, Alerts(new ResourceWatcher(), start, 600, 99, true));
            Assert.Equal(2, Alerts(new ResourceWatcher(), start, 660, 99, true));
        }

        [Test]
        static void SpeedAndSizeFormatting()
        {
            Assert.Equal("0.0 KB/s", ByteFormat.Speed(0, false));
            Assert.Equal("1.5 MB/s", ByteFormat.Speed(1.5 * 1024 * 1024, false));
            Assert.Equal("8.0 Mbit/s", ByteFormat.Speed(1000000, true));
            Assert.Equal("1.40 GB", ByteFormat.Size(1503238553));
        }

        [Test]
        static void SystemStatsReturnSaneValues()
        {
            using (var stats = new SystemStats())
            {
                stats.Sample();
                Thread.Sleep(300);
                stats.Sample();
                Assert.True(stats.Cpu >= 0 && stats.Cpu <= 100, "CPU: " + stats.Cpu);
                Assert.True(stats.RamUsedGb > 0 && stats.RamUsedGb <= stats.RamTotalGb, "RAM");
                Assert.True(stats.DownDelta >= 0 && stats.UpDelta >= 0, "trafik manfiy");
            }
        }

        [Test]
        static void ProcessListContainsThisProcess()
        {
            using (var monitor = new ProcessMonitor())
            using (var self = Process.GetCurrentProcess())
            {
                monitor.Sample();
                Thread.Sleep(300);
                var list = monitor.Sample();
                Assert.True(monitor.HasCpu, "CPU hisoblanmadi");
                var own = list.Find(p => p.Name == self.ProcessName);
                Assert.True(own != null && own.Memory > 1024 * 1024, "o'z jarayoni topilmadi");
            }
        }
    }
}
