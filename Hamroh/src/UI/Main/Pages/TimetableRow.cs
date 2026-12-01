using System;
using System.Windows;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>One line of a table on the prayer page.</summary>
    public sealed class TimetableRow
    {
        public DateTime Date;
        public string First { get; set; }
        public string Second { get; set; }
        public string Third { get; set; }
        /// <summary>Up to six columns of times.</summary>
        public string[] Times { get; set; }
        /// <summary>The name of an important day, or null.</summary>
        public string Note { get; set; }
        /// <summary>Today is shown in bold.</summary>
        public FontWeight Weight { get; set; }

        public TimetableRow()
        {
            Weight = FontWeights.Normal;
        }
    }
}
