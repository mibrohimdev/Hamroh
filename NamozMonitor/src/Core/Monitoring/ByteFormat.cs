namespace NamozMonitor.Core.Monitoring
{
    /// <summary>Human-readable data sizes and speeds.</summary>
    public static class ByteFormat
    {
        public static string Speed(double bytesPerSec, bool bits)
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

        public static string Size(long bytes)
        {
            string[] units = { "KB", "MB", "GB", "TB" };
            double v = bytes / 1024.0;
            int i = 0;
            while (v >= 1000 && i < units.Length - 1) { v /= 1024; i++; }
            return (v >= 100 || i == 0 ? v.ToString("0") : i >= 2 ? v.ToString("0.00") : v.ToString("0.0")) + " " + units[i];
        }
    }
}
