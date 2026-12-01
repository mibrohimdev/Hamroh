using System;

namespace NamozMonitor.Core.Monitoring
{
    /// <summary>Detects CPU or RAM staying high for a long time.</summary>
    public sealed class ResourceWatcher
    {
        const double Limit = 90;
        const int SustainSamples = 30;   // one sample per second
        const int CooldownMinutes = 10;

        int highCpu, highRam;
        DateTime lastAlert = DateTime.MinValue;

        /// <summary>If true, an alert should be shown.</summary>
        public bool Observe(DateTime now, double cpu, double ram, bool enabled)
        {
            highCpu = cpu >= Limit ? highCpu + 1 : 0;
            highRam = ram >= Limit ? highRam + 1 : 0;
            if (!enabled || (now - lastAlert).TotalMinutes < CooldownMinutes) return false;
            if (highCpu < SustainSamples && highRam < SustainSamples) return false;
            lastAlert = now;
            return true;
        }
    }
}
