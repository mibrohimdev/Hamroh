using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace NamozMonitor.Infrastructure.Monitoring
{
    /// <summary>Traffic and speed of the internet-facing adapter.</summary>
    sealed class NetworkMeter : IDisposable
    {
        [DllImport("iphlpapi.dll")]
        static extern uint GetBestInterface(uint destAddr, out uint index);
        [DllImport("iphlpapi.dll")]
        static extern uint GetIfEntry2(IntPtr row);

        // Offsets of the needed fields in the MIB_IF_ROW2 structure
        const int RowSize = 1352, IndexOffset = 8, InOctetsOffset = 1208, OutOctetsOffset = 1280;

        static readonly byte[] Zero = new byte[RowSize];
        readonly IntPtr row = Marshal.AllocHGlobal(RowSize);
        readonly Stopwatch clock = Stopwatch.StartNew();
        uint lastInterface;
        long lastIn, lastOut, lastTick;

        public bool Online { get; private set; }
        public double DownBytesPerSec { get; private set; }
        public double UpBytesPerSec { get; private set; }
        /// <summary>Bytes since the last sample (for traffic totals).</summary>
        public long DownDelta { get; private set; }
        public long UpDelta { get; private set; }

        public void Sample()
        {
            DownDelta = UpDelta = 0;
            // Only the internet-facing adapter is measured (virtual adapters are not counted twice).
            // GetBestInterface only reads the routing table; it sends no packets.
            uint index;
            long now = clock.ElapsedMilliseconds;
            if (GetBestInterface(0x08080808, out index) != 0 || !Read(index))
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

        bool Read(uint index)
        {
            Marshal.Copy(Zero, 0, row, RowSize);
            Marshal.WriteInt32(row, IndexOffset, (int)index);
            return GetIfEntry2(row) == 0;
        }

        public void Dispose()
        {
            Marshal.FreeHGlobal(row);
        }
    }
}
