namespace IslemGozu.Application.Rules;

public static class CountryTravelTime
{
    private const double AverageFlightSpeedKmh = 800.0;
    private const double AirportOverheadHours = 0.5;
    private const double MinimumTravelHours = 1.0;
    private const double EarthRadiusKm = 6371.0;

    // Ulke merkezlerinin yaklasik koordinatlari (enlem, boylam)
    private static readonly Dictionary<string, (double Lat, double Lon)> Coordinates = new()
    {
        ["TR"] = (39.0, 35.0),
        ["DE"] = (51.0, 10.0),
        ["FR"] = (46.0, 2.0),
        ["GB"] = (54.0, -2.0),
        ["NL"] = (52.0, 5.5),
        ["IT"] = (42.8, 12.8),
        ["ES"] = (40.0, -4.0),
        ["GR"] = (39.0, 22.0),
        ["RU"] = (61.5, 105.3),
        ["AE"] = (24.0, 54.0),
        ["US"] = (39.8, -98.6),
        ["CN"] = (35.0, 105.0),
        ["JP"] = (36.0, 138.0)
    };

    // Iki ulke arasinda en hizli varis suresi (saat).
    // Ulkelerden biri tabloda yoksa null doner.
    public static double? GetMinimumTravelHours(string fromCountry, string toCountry)
    {
        if (!Coordinates.TryGetValue(fromCountry, out var from) ||
            !Coordinates.TryGetValue(toCountry, out var to))
        {
            return null;
        }

        var distanceKm = CalculateDistanceKm(from, to);
        var hours = (distanceKm / AverageFlightSpeedKmh) + AirportOverheadHours;

        return Math.Max(hours, MinimumTravelHours);
    }

    // Haversine: kure uzerinde iki nokta arasi mesafe
    private static double CalculateDistanceKm(
        (double Lat, double Lon) a,
        (double Lat, double Lon) b)
    {
        var dLat = ToRadians(b.Lat - a.Lat);
        var dLon = ToRadians(b.Lon - a.Lon);

        var h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(a.Lat)) * Math.Cos(ToRadians(b.Lat)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(h));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}