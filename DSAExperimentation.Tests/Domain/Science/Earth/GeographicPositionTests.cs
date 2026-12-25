using DSAExperimentation.Domain.Science.Earth;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Earth;

public sealed class GeographicPositionTests
{
    private static GeographicPosition At(double latitude, double longitude) => new(latitude * Units.Degree, longitude * Units.Degree);

    [Fact]
    public void AngleTo_ADegreeAlongTheEquator_IsAbout111Kilometres()
    {
        var radius = MeasuredConstants.EarthRadius.Quantity / Units.Radian;

        Assert.InRange(At(0.0, 0.0).AngleTo(At(0.0, 1.0)) * radius / Units.Kilometre, 110.0, 112.0);
        Assert.Equal(0.0, At(10.0, 20.0).AngleTo(At(10.0, 20.0)) * radius / Units.Kilometre, 9);
    }

    [Fact]
    public void AngleTo_KnownPlaces_IsTheAngleBetweenThem()
    {
        Assert.Equal(180.0, At(90.0, 0.0).AngleTo(At(-90.0, 77.0)) / Units.Degree, 9);
        Assert.Equal(90.0, At(0.0, 10.0).AngleTo(At(90.0, 200.0)) / Units.Degree, 9);
        Assert.Equal(60.0, At(45.0, 0.0).AngleTo(At(45.0, 90.0)) / Units.Degree, 9);
    }

    // A metre is far below what the cosine of the angle could still tell apart.
    [Fact]
    public void AngleTo_APlaceAMetreAway_KeepsItsDigits() =>
        Assert.Equal(1.0, At(0.0, 0.0).AngleTo(At(1e-5, 0.0)) / (1e-5 * Units.Degree), 12);
}
