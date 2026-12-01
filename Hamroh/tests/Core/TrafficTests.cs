using System;
using Hamroh.Core.Configuration;
using Hamroh.Core.Network;

namespace Hamroh.Tests
{
    static class TrafficTests
    {
        /// <summary>Every day has 3 bytes down and 1 up.</summary>
        static Traffic Flat(DateTime date)
        {
            return new Traffic { Down = 3, Up = 1 };
        }

        static void Cycle(string date, int startDay, string first, string last)
        {
            var cycle = BillingCycle.Containing(DateTime.Parse(date), startDay);
            Assert.Equal(DateTime.Parse(first), cycle.First, date);
            Assert.Equal(DateTime.Parse(last), cycle.Last, date);
        }

        [Test]
        static void BillingCycleFollowsTheStartDay()
        {
            Cycle("2026-12-01", 1, "2026-12-01", "2026-12-31");
            Cycle("2026-12-04", 5, "2026-11-05", "2026-12-04");
            Cycle("2026-12-05", 5, "2026-12-05", "2027-01-04");
            // Short months: the period starts on their last day
            Cycle("2027-02-27", 31, "2027-01-31", "2027-02-27");
            Cycle("2027-02-28", 31, "2027-02-28", "2027-03-30");
            Cycle("2027-03-31", 31, "2027-03-31", "2027-04-29");
        }

        [Test]
        static void HistoryGroupsDaysIntoPeriods()
        {
            // 2026-12-02 is a Wednesday
            var today = new DateTime(2026, 12, 2);

            var days = TrafficHistory.Daily(Flat, today, 30);
            Assert.Equal(30, days.Length);
            Assert.Equal(today, days[29].First);
            Assert.Equal(4L, days[0].Traffic.Total);

            var weeks = TrafficHistory.Weekly(Flat, today, 12);
            Assert.Equal(new DateTime(2026, 11, 30), weeks[11].First);
            Assert.Equal(new DateTime(2026, 12, 6), weeks[11].Last);
            Assert.Equal(new DateTime(2026, 11, 23), weeks[10].First);
            Assert.Equal(28L, weeks[10].Traffic.Total);
            // A Sunday belongs to the week that started on the Monday before it
            Assert.Equal(new DateTime(2026, 11, 30),
                TrafficHistory.Weekly(Flat, new DateTime(2026, 12, 6), 1)[0].First);

            var months = TrafficHistory.Monthly(Flat, today, 12);
            Assert.Equal(new DateTime(2026, 1, 1), months[0].First);
            Assert.Equal(new DateTime(2026, 11, 30), months[10].Last);
            Assert.Equal(120L, months[10].Traffic.Total);
        }

        [Test]
        static void LimitCountsBothDirectionsAndForecasts()
        {
            double fortyBytes = 40.0 / LimitStatus.BytesPerGb;
            var status = LimitStatus.Compute(Flat, new DateTime(2026, 12, 5), 1, fortyBytes);
            Assert.Equal(20L, status.Used);
            Assert.Equal(40L, status.Limit);
            Assert.Equal(20L, status.Remaining);
            Assert.Equal(50.0, status.Percent);
            Assert.Equal(27, status.DaysLeft);
            Assert.Equal(124L, status.Forecast);

            // Too early to forecast; without a limit there is no percentage
            var early = LimitStatus.Compute(Flat, new DateTime(2026, 12, 2), 1, 0);
            Assert.Equal(0L, early.Forecast);
            Assert.Equal(0.0, early.Percent);
        }

        static LimitStatus Used(long used, int month)
        {
            return new LimitStatus
            {
                Cycle = BillingCycle.Containing(new DateTime(2026, month, 10), 1),
                Used = used,
                Limit = 100
            };
        }

        static void Observe(Settings settings, LimitStatus status, int expected)
        {
            bool changed;
            Assert.Equal(expected, LimitWatcher.Observe(status, settings, out changed), "used " + status.Used);
        }

        [Test]
        static void EachThresholdIsAnnouncedOncePerPeriod()
        {
            var settings = new Settings();
            Observe(settings, Used(79, 11), 0);
            Observe(settings, Used(80, 11), 80);
            Observe(settings, Used(95, 11), 0);
            Observe(settings, Used(100, 11), 100);
            Observe(settings, Used(130, 11), 0);
            // A new period starts over, even when it is already over the limit
            Observe(settings, Used(120, 12), 100);

            // After the limit is raised, the threshold is announced again when crossed
            Observe(settings, Used(50, 12), 0);
            Observe(settings, Used(85, 12), 80);

            settings.LimitAlerts = false;
            Observe(settings, Used(100, 12), 0);
        }
    }
}
