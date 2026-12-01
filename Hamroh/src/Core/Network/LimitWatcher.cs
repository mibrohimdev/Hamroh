using System.Globalization;
using Hamroh.Core.Configuration;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// Reports when the data plan crosses 80% or 100%, once per period. What was already
    /// reported is kept in the settings, so a restart doesn't repeat it.
    /// </summary>
    public static class LimitWatcher
    {
        public const int Warning = 80, Reached = 100;

        /// <summary>
        /// Returns the threshold to announce, or 0. "changed" tells whether the settings
        /// need to be saved.
        /// </summary>
        public static int Observe(LimitStatus status, Settings settings, out bool changed)
        {
            changed = false;
            if (!settings.LimitAlerts || status.Limit <= 0) return 0;

            string cycle = status.Cycle.First.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            int level = status.Percent >= Reached ? Reached : status.Percent >= Warning ? Warning : 0;
            int reported = settings.LimitAlertCycle == cycle ? settings.LimitAlertLevel : 0;
            if (level == reported) return 0;

            // The level also goes down, for example after the limit is raised, so that
            // crossing the new threshold is announced again
            settings.LimitAlertCycle = cycle;
            settings.LimitAlertLevel = level;
            changed = true;
            return level > reported ? level : 0;
        }
    }
}
