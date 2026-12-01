using System;

namespace NamozMonitor.Core.Prayers
{
    /// <summary>
    /// The sun's movement over one day (J. Meeus formulas, ported from adhan-js).
    /// Results are in UTC hours.
    /// </summary>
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

        public static double Rad(double d) { return d * Math.PI / 180; }
        public static double Deg(double r) { return r * 180 / Math.PI; }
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
    }
}
