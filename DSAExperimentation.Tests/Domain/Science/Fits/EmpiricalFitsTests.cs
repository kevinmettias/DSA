using DSAExperimentation.Domain.Science.Fits;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Fits;

public sealed class EmpiricalFitsTests
{
    [Fact]
    public void SeismicEnergy_OfTwoMoreInMagnitude_IsAThousandTimesAsMuch()
    {
        Assert.Equal(Math.Pow(10.0, 4.8), EmpiricalFits.SeismicEnergy(0.0) / Units.Joule, 6);
        Assert.Equal(1000.0, EmpiricalFits.SeismicEnergy(7.0) / EmpiricalFits.SeismicEnergy(5.0), 6);
    }

    [Fact]
    public void CarbonDioxideForcing_OfTwiceAsMuch_IsNearFourWattsForEachSquareMetre()
    {
        var unit = Units.Watt / Units.SquareMetre;

        Assert.Equal(0.0, EmpiricalFits.CarbonDioxideForcing(278.0 / 278.0) / unit, 12);
        Assert.InRange(EmpiricalFits.CarbonDioxideForcing(556.0 / 278.0) / unit, 3.6, 3.8);
    }

    [Fact]
    public void BodySurface_OfAnAdult_IsAboutTwoSquareMetres() => Assert.Equal(
        0.007184 * Math.Pow(180.0, 0.725) * Math.Pow(75.0, 0.425),
        EmpiricalFits.BodySurface(1.8 * Units.Metre, 75.0 * Units.Kilogram) / Units.SquareMetre,
        9);
}
