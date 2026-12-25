using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class ThermalEquilibriumTests
{
    private static readonly Quantity<Temperature, double> Body = Units.Celsius.At(37.0);

    [Fact]
    public void GasPressure_OfOneMole_IsTheGasConstantTimesTheTemperature() => Assert.Equal(
        8.314462618 * 300.0, ThermalEquilibrium.GasPressure(Units.Mole, 300.0 * Units.Kelvin, Units.CubicMetre) / Units.Pascal, 6);

    [Fact]
    public void EngineEfficiency_BetweenATemperatureAndHalfOfIt_IsHalf()
    {
        Assert.Equal(0.5, ThermalEquilibrium.EngineEfficiency(600.0 * Units.Kelvin, 300.0 * Units.Kelvin), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => ThermalEquilibrium.EngineEfficiency(300.0 * Units.Kelvin, 600.0 * Units.Kelvin));
    }

    [Fact]
    public void ShareOver_ABarrier_GrowsWithTheTemperature()
    {
        var barrier = 50_000.0 * (Units.Joule / Units.Mole);

        var (low, high) = (ThermalEquilibrium.ShareOver(barrier, 300.0 * Units.Kelvin), ThermalEquilibrium.ShareOver(barrier, 400.0 * Units.Kelvin));

        Assert.Equal(1.0, low / Math.Exp(-50_000.0 / (8.314462618 * 300.0)), 6);
        Assert.True(high > low);
        Assert.Equal(1.0, ThermalEquilibrium.ShareOver(0.0 * barrier, 300.0 * Units.Kelvin));
    }

    [Fact]
    public void MembraneVoltage_OfOneIon_IsThatOfTheLivingCell()
    {
        Assert.InRange(ThermalEquilibrium.MembraneVoltage(Body, 1, 5.0 * Units.Millimolar, 140.0 * Units.Millimolar) / Units.Millivolt, -90.0, -88.0);
        Assert.True(ThermalEquilibrium.MembraneVoltage(Body, 1, 145.0 * Units.Millimolar, 12.0 * Units.Millimolar) > 60.0 * Units.Millivolt);
        Assert.Throws<ArgumentOutOfRangeException>(() => ThermalEquilibrium.MembraneVoltage(Body, 0, Units.Millimolar, Units.Millimolar));
    }

    [Fact]
    public void MembraneVoltage_OfSeveralIons_LiesBetweenTheirOwn()
    {
        MembraneIon potassium = new(1.0, 5.0 * Units.Millimolar, 140.0 * Units.Millimolar);
        MembraneIon sodium = new(0.05, 145.0 * Units.Millimolar, 12.0 * Units.Millimolar);
        MembraneIon chloride = new(0.45, 110.0 * Units.Millimolar, 10.0 * Units.Millimolar, IsNegative: true);

        Assert.InRange(ThermalEquilibrium.MembraneVoltage(Body, [potassium, sodium, chloride]) / Units.Millivolt, -90.0, -20.0);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, -1)]
    public void MembraneVoltage_OfOneIonInAList_IsThatOfTheIonAlone(bool isNegative, int charges)
    {
        MembraneIon only = new(0.3, 110.0 * Units.Millimolar, 10.0 * Units.Millimolar, isNegative);

        Assert.Equal(
            ThermalEquilibrium.MembraneVoltage(Body, charges, only.Outside, only.Inside) / Units.Millivolt,
            ThermalEquilibrium.MembraneVoltage(Body, [only]) / Units.Millivolt,
            9);
    }
}
