using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class OrbitsTests
{
    private static readonly Quantity<GravitationalParameter, double> Sun =
        MeasuredConstants.Gravitation.Quantity * MeasuredConstants.SolarMass.Quantity;

    private static readonly Quantity<GravitationalParameter, double> Earth = new(3.986004418e14);

    [Fact]
    public void Period_OfTheEarthAndMars_IsTheirYear()
    {
        Assert.Equal(1.0, Orbits.Period(Sun, Units.AstronomicalUnit) / Units.JulianYear, 4);
        Assert.InRange(Orbits.Period(Sun, 1.524 * Units.AstronomicalUnit) / Units.JulianYear, 1.87, 1.89);
    }

    [Fact]
    public void CircularSpeed_OfTheEarthAndASatellite_IsWhatIsMeasured()
    {
        Assert.InRange(Orbits.CircularSpeed(Sun, Units.AstronomicalUnit) / Units.MetrePerSecond, 29_700.0, 29_900.0);
        Assert.InRange(Orbits.CircularSpeed(Earth, 6678.0 * Units.Kilometre) / Units.MetrePerSecond, 7700.0, 7800.0);
    }

    [Fact]
    public void SpeedAt_TheTwoEndsOfAnOrbit_KeepsTheAngularMomentum()
    {
        var (near, far) = (7000.0 * Units.Kilometre, 42_000.0 * Units.Kilometre);
        var axis = 0.5 * (near + far);

        var (fast, slow) = (Orbits.SpeedAt(Earth, near, axis), Orbits.SpeedAt(Earth, far, axis));

        Assert.Equal(1.0, near * fast / (far * slow), 12);
        Assert.Throws<ArgumentException>(() => Orbits.SpeedAt(Earth, 3.0 * near, near));
    }

    [Fact]
    public void TransferSpeed_FromLowToGeostationary_IsNearFourKilometresASecond()
    {
        var speed = Orbits.TransferSpeed(Earth, 6678.0 * Units.Kilometre, 42_164.0 * Units.Kilometre);

        Assert.InRange(speed / Units.MetrePerSecond, 3800.0, 4100.0);
        Assert.Equal(0.0, Orbits.TransferSpeed(Earth, Units.Kilometre, Units.Kilometre) / Units.MetrePerSecond, 6);
        Assert.Throws<ArgumentException>(() => Orbits.TransferSpeed(Earth, 2.0 * Units.Kilometre, Units.Kilometre));
    }
}
