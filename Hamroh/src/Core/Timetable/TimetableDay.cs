using System;
using Hamroh.Core.Ramadan;

namespace Hamroh.Core.Timetable
{
    /// <summary>One day of a timetable.</summary>
    public sealed class TimetableDay
    {
        public DateTime Date;
        public HijriDay Hijri;
        public ImportantDay Important;
        /// <summary>Indexed by PrayerSlot; null when the times were not asked for.</summary>
        public DateTime[] Times;
    }
}
