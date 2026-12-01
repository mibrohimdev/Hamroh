using System;

namespace NamozMonitor.Core.Prayers
{
    /// <summary>
    /// The same calculation as islom.uz. The site does not fetch times from a server; it computes
    /// them in the browser with adhan-js (Fajr and Isha 15.5°, Maghrib +4 minutes, Asr: Hanafi).
    /// This and SolarDay are a C# port of that algorithm (adhan-js, MIT, Batoul Apps),
    /// so no internet is needed. Choosing Shafi'i changes only Asr.
    /// </summary>
    public static class PrayerCalculator
    {
        const double FajrAngle = 15.5, IshaAngle = 15.5, SunAltitude = -50.0 / 60;
        static readonly int[] BaseMinutes = { 0, 0, 0, 0, 4, 0 };

        public static DateTime[] Calculate(DateTime date, double lat, double lon, double utcOffsetHours, int[] userOffsets,
                                           bool shafi = false)
        {
            var day = new SolarDay(date.Date, lat, lon);
            double sunrise = day.TimeAt(SunAltitude, false);
            double sunset = day.TimeAt(SunAltitude, true);
            double fajr = day.TimeAt(-FajrAngle, false);
            double isha = day.TimeAt(-IshaAngle, true);

            // Limit for far northern latitudes: half of the night
            double night = new SolarDay(date.Date.AddDays(1), lat, lon).TimeAt(SunAltitude, false) + 24 - sunset;
            if (double.IsNaN(fajr) || fajr < sunrise - night / 2) fajr = sunrise - night / 2;
            if (double.IsNaN(isha) || isha > sunset + night / 2) isha = sunset + night / 2;

            // Asr: the extra shadow length equals the object's height for Shafi'i, twice that for Hanafi
            double shadow = (shafi ? 1 : 2) + Math.Tan(SolarDay.Rad(Math.Abs(lat - day.Declination)));
            double asr = day.TimeAt(SolarDay.Deg(Math.Atan(1 / shadow)), true);

            double[] t = { fajr, sunrise, day.Transit, asr, sunset, isha };
            var result = new DateTime[t.Length];
            for (int i = 0; i < t.Length; i++)
            {
                // t is in UTC hours. Truncated to seconds first, then rounded to the nearest minute
                double minutes = Math.Floor((Math.Floor(t[i] * 3600) + 30) / 60);
                minutes += Math.Round(utcOffsetHours * 60) + BaseMinutes[i];
                if (userOffsets != null) minutes += userOffsets[i];
                result[i] = date.Date.AddMinutes(minutes);
            }
            return result;
        }
    }
}
