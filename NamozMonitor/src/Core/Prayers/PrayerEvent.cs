using System;

namespace NamozMonitor.Core.Prayers
{
    /// <summary>Something that is due now: a prayer time has begun, or a reminder.</summary>
    public struct PrayerEvent
    {
        public int Prayer;
        public DateTime Time;   // prayer time
        public bool Reminder;   // true: advance reminder, false: the time has begun
        public bool Sahar;      // true: wake-up reminder for sahar
        public bool Fasting;    // fasting day: texts refer to sahar and iftar
    }
}
