namespace DSAExperimentation.Domain.Science.Earth;

/// <summary>Earth-science and planetary facts: great-circle distance and seismic energy.</summary>
public static class EarthSciences
{
    /// <summary>The mean Earth radius in kilometres.</summary>
    public static double EarthRadiusKilometres => 6371.0;

    /// <summary>The great-circle distance in kilometres by the haversine formula.</summary>
    /// <param name="latitude1">The first latitude in degrees.</param>
    /// <param name="longitude1">The first longitude in degrees.</param>
    /// <param name="latitude2">The second latitude in degrees.</param>
    /// <param name="longitude2">The second longitude in degrees.</param>
    /// <returns>The surface distance in kilometres.</returns>
    public static double HaversineKilometres(
        double latitude1, double longitude1, double latitude2, double longitude2)
    {
        var radians1 = latitude1 * Math.PI / 180.0;
        var radians2 = latitude2 * Math.PI / 180.0;
        var deltaLatitude = radians2 - radians1;
        var deltaLongitude = (longitude2 - longitude1) * Math.PI / 180.0;
        var haversine = (Math.Sin(deltaLatitude / 2.0) * Math.Sin(deltaLatitude / 2.0))
            + (Math.Cos(radians1) * Math.Cos(radians2) * Math.Sin(deltaLongitude / 2.0) * Math.Sin(deltaLongitude / 2.0));
        return 2.0 * EarthRadiusKilometres * Math.Asin(Math.Min(1.0, Math.Sqrt(haversine)));
    }

    /// <summary>The radiated seismic energy of a moment magnitude: 10^(1.5 M + 4.8) joules.</summary>
    /// <param name="magnitude">The moment magnitude M.</param>
    /// <returns>The energy in joules.</returns>
    public static double SeismicEnergyJoules(double magnitude) =>
        Math.Pow(10.0, (1.5 * magnitude) + 4.8);
}
