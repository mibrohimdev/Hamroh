using System;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// Groups daily totals into periods. The periods are returned oldest first, and the last
    /// one contains today. "day" gives the traffic of one date.
    /// </summary>
    public static class TrafficHistory
    {
        public static TrafficPeriod[] Daily(Func<DateTime, Traffic> day, DateTime today, int count)
        {
            return Build(day, count, back => today.Date.AddDays(-back), first => first);
        }

        /// <summary>Weeks start on Monday.</summary>
        public static TrafficPeriod[] Weekly(Func<DateTime, Traffic> day, DateTime today, int count)
        {
            DateTime monday = today.Date.AddDays(-(((int)today.DayOfWeek + 6) % 7));
            return Build(day, count, back => monday.AddDays(-7 * back), first => first.AddDays(6));
        }

        public static TrafficPeriod[] Monthly(Func<DateTime, Traffic> day, DateTime today, int count)
        {
            var month = new DateTime(today.Year, today.Month, 1);
            return Build(day, count, back => month.AddMonths(-back), first => first.AddMonths(1).AddDays(-1));
        }

        /// <summary>The sum of all days from first to last, both included.</summary>
        public static Traffic Sum(Func<DateTime, Traffic> day, DateTime first, DateTime last)
        {
            var sum = new Traffic();
            for (DateTime date = first.Date; date <= last.Date; date = date.AddDays(1))
            {
                Traffic t = day(date);
                sum.Down += t.Down;
                sum.Up += t.Up;
            }
            return sum;
        }

        static TrafficPeriod[] Build(Func<DateTime, Traffic> day, int count,
            Func<int, DateTime> firstDay, Func<DateTime, DateTime> lastDay)
        {
            var periods = new TrafficPeriod[count];
            for (int i = 0; i < count; i++)
            {
                DateTime first = firstDay(count - 1 - i);
                DateTime last = lastDay(first);
                periods[i] = new TrafficPeriod { First = first, Last = last, Traffic = Sum(day, first, last) };
            }
            return periods;
        }
    }
}
