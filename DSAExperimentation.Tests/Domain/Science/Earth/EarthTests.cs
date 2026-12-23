using DSAExperimentation.Domain.Science.Earth;
using DSAExperimentation.Domain.Science.Materials;

namespace DSAExperimentation.Tests.Domain.Science.Earth;

// Earth-science and materials crystallography facts.
public sealed class EarthTests
{
    [Fact]
    public void EarthSciences_HaversineAndSeismicEnergy()
    {
        Assert.Equal(0.0, EarthSciences.HaversineKilometres(10.0, 20.0, 10.0, 20.0), 9);
        Assert.InRange(EarthSciences.HaversineKilometres(0.0, 0.0, 0.0, 1.0), 110.0, 112.0);
        Assert.Equal(Math.Pow(10.0, 4.8), EarthSciences.SeismicEnergyJoules(0.0), 6);
    }

    [Fact]
    public void Crystallography_BraggAndCubicSpacing()
    {
        Assert.Equal(Math.PI / 6.0, Crystallography.BraggAngle(1.0, 1.0), 12);
        Assert.Equal(1.0 / Math.Sqrt(3.0), Crystallography.CubicPlaneSpacing(1.0, 1, 1, 1), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => Crystallography.BraggAngle(3.0, 1.0));
    }
}
