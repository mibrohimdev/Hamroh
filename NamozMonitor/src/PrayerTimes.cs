using System;

namespace NamozMonitor
{
    public sealed class City
    {
        public readonly string Name;
        public readonly double Lat, Lon;
        public City(string name, double lat, double lon) { Name = name; Lat = lat; Lon = lon; }
        public override string ToString() { return Name; }

        // Coordinates from the islom.uz region list: new.islom.uz/api/v1/regions
        public static readonly City[] All =
        {
            new City("Toshkent", 41.300872, 69.241813),
            new City("Andijon", 40.786215, 72.328205),
            new City("Namangan", 41.005175, 71.643583),
            new City("Farg'ona", 40.376952, 71.793129),
            new City("Qo'qon", 40.535509, 70.937948),
            new City("Guliston", 40.492550, 68.777611),
            new City("Jizzax", 40.122196, 67.873275),
            new City("Samarqand", 39.650650, 66.976460),
            new City("Buxoro", 39.772300, 64.423324),
            new City("Navoiy", 40.102403, 65.367579),
            new City("Qarshi", 38.830248, 65.778764),
            new City("Termiz", 37.258528, 67.308346),
            new City("Urganch", 41.553823, 60.620611),
            new City("Nukus", 42.471325, 59.616820)
        };

        public static City Find(string name)
        {
            foreach (var c in All) if (c.Name == name) return c;
            return All[0];
        }
    }

    /// <summary>
    /// The same calculation as islom.uz. The site does not fetch times from a server; it computes
    /// them in the browser with adhan-js (Fajr and Isha 15.5°, Maghrib +4 minutes, Asr: Hanafi).
    /// Below is a C# port of that algorithm (adhan-js, MIT, Batoul Apps; J. Meeus formulas),
    /// so no internet is needed. Choosing Shafi'i changes only Asr.
    /// </summary>
    public static class PrayerCalculator
    {
        public static readonly string[] Names = { "Bomdod", "Quyosh", "Peshin", "Asr", "Shom", "Xufton" };
        public const int Fajr = 0, Sunrise = 1, Maghrib = 4;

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
            double shadow = (shafi ? 1 : 2) + Math.Tan(Rad(Math.Abs(lat - day.Declination)));
            double asr = day.TimeAt(Deg(Math.Atan(1 / shadow)), true);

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

        static double Rad(double d) { return d * Math.PI / 180; }
        static double Deg(double r) { return r * 180 / Math.PI; }
        static double Wrap(double v, double max) { return v - max * Math.Floor(v / max); }

        static double HalfTurn(double angle)
        {
            return angle >= -180 && angle <= 180 ? angle : angle - 360 * Math.Round(angle / 360);
        }

        static double Interpolate(double value, double a, double b, double n)
        {
            return value + n / 2 * (a + b + n * (b - a));
        }

        /// <summary>The sun's position on the given Julian day.</summary>
        sealed class Sun
        {
            public readonly double Declination, RightAscension, SiderealTime;

            public Sun(double jd)
            {
                double c = (jd - 2451545.0) / 36525;
                double meanLongitude = Wrap(280.4664567 + 36000.76983 * c + 0.0003032 * c * c, 360);
                double moonLongitude = Wrap(218.3165 + 481267.8813 * c, 360);
                double node = Wrap(125.04452 - 1934.136261 * c + 0.0020708 * c * c + c * c * c / 450000, 360);
                double anomaly = Rad(Wrap(357.52911 + 35999.05029 * c - 0.0001537 * c * c, 360));
                double center = (1.914602 - 0.004817 * c - 0.000014 * c * c) * Math.Sin(anomaly) +
                                (0.019993 - 0.000101 * c) * Math.Sin(2 * anomaly) +
                                0.000289 * Math.Sin(3 * anomaly);
                double correction = Rad(125.04 - 1934.136 * c);
                double longitude = Rad(Wrap(meanLongitude + center - 0.00569 - 0.00478 * Math.Sin(correction), 360));

                double meanSidereal = Wrap(280.46061837 + 360.98564736629 * (jd - 2451545.0) +
                                           0.000387933 * c * c - c * c * c / 38710000, 360);
                double nutation = (-17.2 * Math.Sin(Rad(node)) - 1.32 * Math.Sin(2 * Rad(meanLongitude)) -
                                   0.23 * Math.Sin(2 * Rad(moonLongitude)) + 0.21 * Math.Sin(2 * Rad(node))) / 3600;
                double obliquityNutation = (9.2 * Math.Cos(Rad(node)) + 0.57 * Math.Cos(2 * Rad(meanLongitude)) +
                                            0.10 * Math.Cos(2 * Rad(moonLongitude)) - 0.09 * Math.Cos(2 * Rad(node))) / 3600;
                double meanObliquity = 23.439291 - 0.013004167 * c - 0.0000001639 * c * c + 0.0000005036 * c * c * c;
                double obliquity = Rad(meanObliquity + 0.00256 * Math.Cos(correction));

                Declination = Deg(Math.Asin(Math.Sin(obliquity) * Math.Sin(longitude)));
                RightAscension = Wrap(Deg(Math.Atan2(Math.Cos(obliquity) * Math.Sin(longitude), Math.Cos(longitude))), 360);
                SiderealTime = meanSidereal + nutation * Math.Cos(Rad(meanObliquity + obliquityNutation));
            }
        }

        /// <summary>The sun's movement over one day. Results are in UTC hours.</summary>
        sealed class SolarDay
        {
            readonly Sun today, previous, next;
            readonly double lat, lon, approximateTransit;

            public SolarDay(DateTime date, double lat, double lon)
            {
                // The Julian day of 2000-01-01 00:00 UTC is 2451544.5
                double jd = 2451544.5 + (date - new DateTime(2000, 1, 1)).TotalDays;
                today = new Sun(jd);
                previous = new Sun(jd - 1);
                next = new Sun(jd + 1);
                this.lat = lat;
                this.lon = lon;
                approximateTransit = Wrap((today.RightAscension - lon - today.SiderealTime) / 360, 1);
            }

            public double Declination { get { return today.Declination; } }

            public double Transit
            {
                get
                {
                    double m = approximateTransit;
                    return (m - HalfTurn(LocalHourAngle(m)) / 360) * 24;
                }
            }

            double LocalHourAngle(double m)
            {
                // Differences must stay positive even when right ascension passes 360°
                double ascension = Interpolate(today.RightAscension,
                    Wrap(today.RightAscension - previous.RightAscension, 360),
                    Wrap(next.RightAscension - today.RightAscension, 360), m);
                return Wrap(today.SiderealTime + 360.985647 * m, 360) + lon - Wrap(ascension, 360);
            }

            /// <summary>The time when the sun is at the given altitude relative to the horizon.</summary>
            public double TimeAt(double altitude, bool afterTransit)
            {
                double cos = (Math.Sin(Rad(altitude)) - Math.Sin(Rad(lat)) * Math.Sin(Rad(today.Declination))) /
                             (Math.Cos(Rad(lat)) * Math.Cos(Rad(today.Declination)));
                double span = Deg(Math.Acos(cos)) / 360;
                double m = approximateTransit + (afterTransit ? span : -span);

                double hour = Rad(LocalHourAngle(m));
                double declination = Rad(Interpolate(today.Declination,
                    today.Declination - previous.Declination, next.Declination - today.Declination, m));
                double actual = Deg(Math.Asin(Math.Sin(Rad(lat)) * Math.Sin(declination) +
                                              Math.Cos(Rad(lat)) * Math.Cos(declination) * Math.Cos(hour)));
                double delta = (actual - altitude) /
                               (360 * Math.Cos(declination) * Math.Cos(Rad(lat)) * Math.Sin(hour));
                return (m + delta) * 24;
            }
        }
    }

    public sealed class PrayerStatus
    {
        public int Current;      // -1: not an obligatory prayer time now (between Sunrise and Dhuhr)
        public int Next;
        public DateTime NextTime;
        public double Progress;  // elapsed share of the current interval, 0..1

        public static PrayerStatus Get(DateTime now, DateTime[] yesterday, DateTime[] today, DateTime[] tomorrow)
        {
            var s = new PrayerStatus();
            DateTime start;
            int next = -1;
            for (int i = 0; i < today.Length; i++)
                if (now < today[i]) { next = i; break; }

            if (next == 0) { s.Current = 5; s.Next = 0; s.NextTime = today[0]; start = yesterday[5]; }
            else if (next < 0) { s.Current = 5; s.Next = 0; s.NextTime = tomorrow[0]; start = today[5]; }
            else
            {
                s.Current = next - 1 == PrayerCalculator.Sunrise ? -1 : next - 1;
                s.Next = next;
                s.NextTime = today[next];
                start = today[next - 1];
            }
            double total = (s.NextTime - start).TotalSeconds;
            s.Progress = total > 0 ? Math.Max(0, Math.Min(1, (now - start).TotalSeconds / total)) : 0;
            return s;
        }
    }
}
