using System;
using System.Windows.Controls;
using NamozMonitor.Core.Ramadan;
using NamozMonitor.Localization;

namespace NamozMonitor.UI.Main.Sections
{
    /// <summary>Ramadan mode and the Hijri date.</summary>
    sealed class RamadanSection : SettingsSection
    {
        static readonly int[] SaharMinutes = { 0, 30, 45, 60, 90, 120 };

        DateTime infoDate;

        public RamadanSection(SettingsContext context) : base(context)
        {
            Toggle("RamadanCheck", Settings.RamadanMode, v => Settings.RamadanMode = v);
            MinutesChoice("SaharBox", SaharMinutes, () => Settings.SaharRemind, v => Settings.SaharRemind = v);
            Choice("HijriBox",
                OffsetNames,
                () => Settings.HijriOffset + Hijri.MaxOffset,
                index =>
                {
                    Settings.HijriOffset = index - Hijri.MaxOffset;
                    RenderInfo(DateTime.Now);
                });
        }

        public override void ApplyLanguage()
        {
            base.ApplyLanguage();
            RenderInfo(DateTime.Now);
        }

        /// <summary>Updates the text when the date changes.</summary>
        public void Refresh(DateTime now)
        {
            if (infoDate != now.Date) RenderInfo(now);
        }

        static string[] OffsetNames()
        {
            var names = new string[2 * Hijri.MaxOffset + 1];
            for (int d = -Hijri.MaxOffset; d <= Hijri.MaxOffset; d++)
                names[d + Hijri.MaxOffset] = d == 0 ? L.T("NoAdjustment") : L.F("DaysOffset", d.ToString("+0;-0"));
            return names;
        }

        /// <summary>Today's date and the start of Ramadan, so the user can verify the adjustment.</summary>
        void RenderInfo(DateTime now)
        {
            infoDate = now.Date;
            int offset = Settings.HijriOffset;
            string ramadan = Hijri.Month(now, offset) == Hijri.RamadanMonth
                ? L.T("RamadanNow")
                : L.F("RamadanStarts", Hijri.NextRamadanStart(now, offset).ToString("dd.MM.yyyy"));
            Find<TextBlock>("HijriInfo").Text =
                L.F("HijriToday", PrayerMessages.HijriDate(now, offset)) + " " + ramadan + " " + L.T("HijriHint");
        }
    }
}
