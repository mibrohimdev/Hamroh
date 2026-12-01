using NamozMonitor.UI.Widget;

namespace NamozMonitor.Tests
{
    static class WidgetTests
    {
        [Test]
        static void PartsAreDroppedAsFreeSpaceShrinks()
        {
            // Full width 300: speed 90, load 70, prayer 140
            Assert.Equal(WidgetLevel.Full, TaskbarSpace.Fit(300, 300, 90, 70));
            Assert.Equal(WidgetLevel.NoSpeed, TaskbarSpace.Fit(299, 300, 90, 70));
            Assert.Equal(WidgetLevel.NoSpeed, TaskbarSpace.Fit(210, 300, 90, 70));
            Assert.Equal(WidgetLevel.PrayerOnly, TaskbarSpace.Fit(209, 300, 90, 70));
            Assert.Equal(WidgetLevel.PrayerOnly, TaskbarSpace.Fit(140, 300, 90, 70));
            Assert.Equal(WidgetLevel.Hidden, TaskbarSpace.Fit(139, 300, 90, 70));
            Assert.Equal(WidgetLevel.Hidden, TaskbarSpace.Fit(-50, 300, 90, 70));
        }
    }
}
