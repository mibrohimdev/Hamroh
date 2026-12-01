using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace NamozMonitor.Infrastructure.Monitoring
{
    public sealed class ProcessUsage
    {
        public string Name;
        public int Count;
        public double Cpu;      // percent of the whole processor
        public long Memory;     // private working set, bytes
    }

    /// <summary>
    /// All processes are read with a single NtQuerySystemInformation call:
    /// no handle is opened per process and no administrator rights are needed.
    /// Processes with the same name (such as browser windows) are summed.
    /// </summary>
    public sealed class ProcessMonitor : IDisposable
    {
        [DllImport("ntdll.dll")]
        static extern int NtQuerySystemInformation(int infoClass, IntPtr buffer, int length, out int returned);

        const int SystemProcessInformation = 5;
        const int LengthMismatch = unchecked((int)0xC0000004);

        // SYSTEM_PROCESS_INFORMATION field offsets (x64)
        const int WorkingSetPrivateOffset = 8, CreateTimeOffset = 32, UserTimeOffset = 40, KernelTimeOffset = 48,
                  NameLengthOffset = 56, NamePointerOffset = 64, ProcessIdOffset = 80;

        IntPtr buffer;
        int size = 512 * 1024;
        Dictionary<string, long> previous = new Dictionary<string, long>();
        readonly Stopwatch clock = new Stopwatch();

        /// <summary>If false, CPU percentages are not calculated yet (first sample).</summary>
        public bool HasCpu { get; private set; }

        public List<ProcessUsage> Sample()
        {
            if (!Query()) return new List<ProcessUsage>();

            double elapsed = clock.Elapsed.TotalMilliseconds;
            // An average taken over a long pause would be misleading
            HasCpu = clock.IsRunning && elapsed > 200 && elapsed < 10000;
            clock.Restart();

            var current = new Dictionary<string, long>(previous.Count);
            var groups = new Dictionary<string, ProcessUsage>(StringComparer.OrdinalIgnoreCase);
            int offset = 0;
            while (true)
            {
                IntPtr entry = IntPtr.Add(buffer, offset);
                long pid = Marshal.ReadInt64(entry, ProcessIdOffset);
                if (pid != 0) // 0 = "Idle"
                {
                    long time = Marshal.ReadInt64(entry, UserTimeOffset) + Marshal.ReadInt64(entry, KernelTimeOffset);
                    // PIDs can be reused, so the creation time is part of the key too
                    string key = pid + ":" + Marshal.ReadInt64(entry, CreateTimeOffset);
                    current[key] = time;

                    string name = ReadName(entry);
                    ProcessUsage usage;
                    if (!groups.TryGetValue(name, out usage))
                        groups[name] = usage = new ProcessUsage { Name = name };
                    usage.Count++;
                    usage.Memory += Marshal.ReadInt64(entry, WorkingSetPrivateOffset);

                    long before;
                    if (HasCpu && previous.TryGetValue(key, out before))
                        usage.Cpu += Math.Max(0, time - before) / (elapsed * 10000 * Environment.ProcessorCount) * 100;
                }
                int next = Marshal.ReadInt32(entry, 0);
                if (next == 0) break;
                offset += next;
            }
            previous = current;
            return new List<ProcessUsage>(groups.Values);
        }

        bool Query()
        {
            for (int attempt = 0; attempt < 5; attempt++)
            {
                if (buffer == IntPtr.Zero) buffer = Marshal.AllocHGlobal(size);
                int needed;
                int status = NtQuerySystemInformation(SystemProcessInformation, buffer, size, out needed);
                if (status == 0) return true;
                if (status != LengthMismatch) return false;
                Marshal.FreeHGlobal(buffer);
                buffer = IntPtr.Zero;
                size = Math.Max(size * 2, needed + 64 * 1024);
            }
            return false;
        }

        static string ReadName(IntPtr entry)
        {
            int bytes = (ushort)Marshal.ReadInt16(entry, NameLengthOffset);
            IntPtr pointer = Marshal.ReadIntPtr(entry, NamePointerOffset);
            if (bytes == 0 || pointer == IntPtr.Zero) return "System";
            string name = Marshal.PtrToStringUni(pointer, bytes / 2);
            return name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? name.Substring(0, name.Length - 4) : name;
        }

        public void Dispose()
        {
            if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
            buffer = IntPtr.Zero;
        }
    }
}
