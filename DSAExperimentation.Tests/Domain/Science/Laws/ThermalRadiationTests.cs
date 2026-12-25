using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class ThermalRadiationTests
{
    // What CODATA lists for the constants of Stefan and Boltzmann and of Wien, which nothing in the library types in.
    [Fact]
    public void FluxAndPeak_OfOneKelvin_AreTheKnownConstants()
    {
        Assert.Equal(1.0, ThermalRadiation.Flux(Units.Kelvin).Value / 5.670374419e-8, 9);
        Assert.Equal(1.0, ThermalRadiation.PeakWavelength(Units.Kelvin).Value / 2.897771955e-3, 9);
    }

    [Fact]
    public void Luminosity_OfTheSun_IsWhatIsMeasured()
    {
        Assert.InRange(ThermalRadiation.Luminosity(6.96e8 * Units.Metre, 5778.0 * Units.Kelvin) / Units.Watt, 3.7e26, 3.95e26);
        Assert.InRange(ThermalRadiation.PeakWavelength(5778.0 * Units.Kelvin) / Units.Nanometre, 500.0, 502.0);
        Assert.Throws<ArgumentOutOfRangeException>(() => ThermalRadiation.PeakWavelength(0.0 * Units.Kelvin));
    }

    [Fact]
    public void TemperatureOf_AFlux_GivesTheTemperatureBack() =>
        Assert.Equal(300.0, ThermalRadiation.TemperatureOf(ThermalRadiation.Flux(300.0 * Units.Kelvin)) / Units.Kelvin, 9);

    [Fact]
    public void EquilibriumTemperature_OfTheEarth_IsBelowFreezing()
    {
        var sunlight = MeasuredConstants.SolarFlux.Quantity;

        Assert.InRange(ThermalRadiation.EquilibriumTemperature(sunlight, 0.3) / Units.Kelvin, 254.0, 256.0);
        Assert.InRange(Units.Celsius.Read(ThermalRadiation.EquilibriumTemperature(sunlight, 0.3)), -20.0, -17.0);
        Assert.Throws<ArgumentOutOfRangeException>(() => ThermalRadiation.EquilibriumTemperature(sunlight, 1.0));
    }
}
