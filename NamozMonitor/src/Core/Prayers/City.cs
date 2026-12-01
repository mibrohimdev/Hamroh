namespace NamozMonitor.Core.Prayers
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
}
