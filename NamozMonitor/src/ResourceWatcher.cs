using System;

namespace NamozMonitor
{
    /// <summary>CPU yoki RAM uzoq vaqt yuqori turganini aniqlaydi.</summary>
    public sealed class ResourceWatcher
    {
        const double Limit = 90;
        const int SustainSamples = 30;   // har soniyada bitta o'lchov
        const int CooldownMinutes = 10;

        int highCpu, highRam;
        DateTime lastAlert = DateTime.MinValue;

        /// <summary>true bo'lsa ogohlantirish ko'rsatish kerak.</summary>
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
