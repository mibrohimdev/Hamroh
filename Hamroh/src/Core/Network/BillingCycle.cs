using System;

namespace Hamroh.Core.Network
{
    /// <summary>A monthly data plan period that starts on a chosen day of the month.</summary>
    public struct BillingCycle
    {
        public DateTime First, Last;

        public int Days { get { return (Last - First).Days + 1; } }

        /// <summary>
        /// The period that contains the date. In a month shorter than startDay, the period
        /// starts on the month's last day.
        /// </summary>
        public static BillingCycle Containing(DateTime date, int startDay)
        {
            var month = new DateTime(date.Year, date.Month, 1);
            if (date.Date < StartIn(month, startDay)) month = month.AddMonths(-1);
            return new BillingCycle
            {
                First = StartIn(month, startDay),
                Last = StartIn(month.AddMonths(1), startDay).AddDays(-1)
            };
        }

        static DateTime StartIn(DateTime month, int startDay)
        {
            int day = Math.Max(1, Math.Min(startDay, DateTime.DaysInMonth(month.Year, month.Month)));
            return new DateTime(month.Year, month.Month, day);
        }
    }
}
