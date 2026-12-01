using System;

namespace Hamroh.Core.Reminders
{
    /// <summary>One time a reminder comes due.</summary>
    public struct Occurrence
    {
        /// <summary>The date it belongs to. With an offset, Due can fall on the day next to it.</summary>
        public DateTime Date;
        public DateTime Due;
    }
}
