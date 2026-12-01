using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Input;

namespace Hamroh.UI.Main.Sections
{
    /// <summary>The data limit controls on the network page.</summary>
    sealed class LimitSection : SettingsSection
    {
        const double MaxGb = 100000;
        readonly TextBox box;

        public LimitSection(SettingsContext context) : base(context)
        {
            box = Find<TextBox>("LimitBox");
            ShowLimit();
            // The value is applied when the user is done typing, not on every key
            box.LostKeyboardFocus += delegate { ApplyLimit(); };
            box.KeyDown += (s, e) => { if (e.Key == Key.Enter) ApplyLimit(); };

            Choice("LimitStartBox",
                () =>
                {
                    var days = new string[31];
                    for (int i = 0; i < days.Length; i++) days[i] = (i + 1).ToString(CultureInfo.InvariantCulture);
                    return days;
                },
                () => Settings.LimitStartDay - 1,
                index => Settings.LimitStartDay = index + 1);
            Toggle("LimitAlertsCheck", Settings.LimitAlerts, v => Settings.LimitAlerts = v);
        }

        /// <summary>Accepts a comma or a point; anything else restores the previous value.</summary>
        void ApplyLimit()
        {
            string text = box.Text.Trim().Replace(',', '.');
            double gb = 0;
            bool valid = text.Length == 0 ||
                         (double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out gb) &&
                          gb <= MaxGb);
            if (valid && gb != Settings.LimitGb)
            {
                Settings.LimitGb = gb;
                Commit();
            }
            ShowLimit();
        }

        void ShowLimit()
        {
            box.Text = Settings.LimitGb.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
