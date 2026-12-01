using System;

namespace Hamroh.Core.Network
{
    /// <summary>How much of the data plan is used in the current period.</summary>
    public struct LimitStatus
    {
        public const long BytesPerGb = 1024L * 1024 * 1024;
        /// <summary>A forecast from fewer days than this would be mostly guesswork.</summary>
        const int ForecastFromDay = 3;

        public BillingCycle Cycle;
        /// <summary>Downloads and uploads together.</summary>
        public long Used;
        /// <summary>0: no limit is set.</summary>
        public long Limit;
        /// <summary>Today and the days after it, until the period ends.</summary>
        public int DaysLeft;
        /// <summary>The expected total at the end of the period; 0: too early to tell.</summary>
        public long Forecast;

        public long Remaining { get { return Math.Max(0, Limit - Used); } }
        public double Percent { get { return Limit > 0 ? 100.0 * Used / Limit : 0; } }

        public static LimitStatus Compute(Func<DateTime, Traffic> day, DateTime today, int startDay, double limitGb)
        {
            var cycle = BillingCycle.Containing(today, startDay);
            long used = TrafficHistory.Sum(day, cycle.First, today).Total;
            int elapsed = (today.Date - cycle.First).Days + 1;
            return new LimitStatus
            {
                Cycle = cycle,
                Used = used,
                Limit = limitGb > 0 ? (long)(limitGb * BytesPerGb) : 0,
                DaysLeft = cycle.Days - elapsed + 1,
                Forecast = elapsed >= ForecastFromDay ? (long)((double)used / elapsed * cycle.Days) : 0
            };
        }
    }
}
