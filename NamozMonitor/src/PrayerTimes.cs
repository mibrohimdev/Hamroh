using System;

namespace NamozMonitor
{
    public sealed class City
    {
        public readonly string Name;
        public readonly double Lat, Lon;
        public City(string name, double lat, double lon) { Name = name; Lat = lat; Lon = lon; }
        public override string ToString() { return Name; }

        public static readonly City[] All =
        {
            new City("Toshkent", 41.2995, 69.2401),
            new City("Andijon", 40.7821, 72.3442),
            new City("Namangan", 40.9983, 71.6726),
            new City("Farg'ona", 40.3864, 71.7864),
            new City("Qo'qon", 40.5286, 70.9425),
            new City("Guliston", 40.4897, 68.7842),
            new City("Jizzax", 40.1158, 67.8422),
            new City("Samarqand", 39.6542, 66.9597),
            new City("Buxoro", 39.7747, 64.4286),
            new City("Navoiy", 40.0844, 65.3792),
            new City("Qarshi", 38.8606, 65.7891),
            new City("Termiz", 37.2242, 67.2783),
            new City("Urganch", 41.5500, 60.6333),
            new City("Nukus", 42.4531, 59.6103)
        };

        public static City Find(string name)
        {
            foreach (var c in All) if (c.Name == name) return c;
            return All[0];
        }
    }

    /// <summary>
    /// Namoz vaqtlari astronomik formula bo'yicha, internetsiz hisoblanadi.
    /// Standart parametrlar islom.uz Toshkent taqvimiga moslangan.
    /// </summary>
    public static class PrayerCalculator
    {
        public static readonly string[] Names = { "Bomdod", "Quyosh", "Peshin", "Asr", "Shom", "Xufton" };
        public const int Fajr = 0, Sunrise = 1, Maghrib = 4;

        const double FajrAngle = 15.5, IshaAngle = 15.5, HorizonAngle = 0.833, AsrShadow = 2; // Hanafiy
        static readonly int[] BaseMinutes = { 0, 0, 0, 0, 4, 0 };

        public static DateTime[] Calculate(DateTime date, double lat, double lon, double utcOffsetHours, int[] userOffsets)
        {
            double jd = Julian(date.Year, date.Month, date.Day) - lon / 360.0;
            double[] t =
            {
                AngleTime(jd, lat, FajrAngle, 5, true),
                AngleTime(jd, lat, HorizonAngle, 6, true),
                MidDay(jd, 12),
                AsrTime(jd, lat, 13),
                AngleTime(jd, lat, HorizonAngle, 18, false),
                AngleTime(jd, lat, IshaAngle, 18, false)
            };
            var result = new DateTime[t.Length];
            for (int i = 0; i < t.Length; i++)
            {
                double minutes = (t[i] + utcOffsetHours - lon / 15.0) * 60 + BaseMinutes[i];
                if (userOffsets != null) minutes += userOffsets[i];
                result[i] = date.Date.AddMinutes(Math.Round(minutes));
            }
            return result;
        }

        static double Julian(int y, int m, int d)
        {
            if (m <= 2) { y--; m += 12; }
            int a = y / 100, b = 2 - a + a / 4;
            return Math.Floor(365.25 * (y + 4716)) + Math.Floor(30.6001 * (m + 1)) + d + b - 1524.5;
        }

        static double Rad(double d) { return d * Math.PI / 180; }
        static double Deg(double r) { return r * 180 / Math.PI; }
        static double Wrap(double v, double max) { v %= max; return v < 0 ? v + max : v; }

        static void Sun(double jd, out double declination, out double equation)
        {
            double days = jd - 2451545.0;
            double g = Rad(Wrap(357.529 + 0.98560028 * days, 360));
            double q = Wrap(280.459 + 0.98564736 * days, 360);
            double l = Rad(Wrap(q + 1.915 * Math.Sin(g) + 0.020 * Math.Sin(2 * g), 360));
            double e = Rad(23.439 - 0.00000036 * days);
            double ra = Wrap(Deg(Math.Atan2(Math.Cos(e) * Math.Sin(l), Math.Cos(l))) / 15, 24);
            equation = q / 15 - ra;
            declination = Deg(Math.Asin(Math.Sin(e) * Math.Sin(l)));
        }

        static double MidDay(double jd, double hour)
        {
            double d, eq;
            Sun(jd + hour / 24, out d, out eq);
            return Wrap(12 - eq, 24);
        }

        static double AngleTime(double jd, double lat, double angle, double hour, bool beforeNoon)
        {
            double d, eq;
            Sun(jd + hour / 24, out d, out eq);
            double cos = (-Math.Sin(Rad(angle)) - Math.Sin(Rad(d)) * Math.Sin(Rad(lat))) /
                         (Math.Cos(Rad(d)) * Math.Cos(Rad(lat)));
            double span = Deg(Math.Acos(Math.Max(-1, Math.Min(1, cos)))) / 15;
            return MidDay(jd, hour) + (beforeNoon ? -span : span);
        }

        static double AsrTime(double jd, double lat, double hour)
        {
            double d, eq;
            Sun(jd + hour / 24, out d, out eq);
            double angle = -Deg(Math.Atan(1 / (AsrShadow + Math.Tan(Rad(Math.Abs(lat - d))))));
            return AngleTime(jd, lat, angle, hour, false);
        }
    }

    public sealed class PrayerStatus
    {
        public int Current;      // -1: hozir farz namoz vaqti emas (Quyosh — Peshin oralig'i)
        public int Next;
        public DateTime NextTime;
        public double Progress;  // joriy oraliqning o'tgan qismi, 0..1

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
