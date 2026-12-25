using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class MatterWavesTests
{
    [Fact]
    public void PhotonEnergy_OfGreenLight_IsAFewElectronVolts()
    {
        Assert.InRange(MatterWaves.PhotonEnergy(500.0 * Units.Nanometre) / Units.Joule, 3.9e-19, 4.0e-19);
        Assert.InRange(MatterWaves.PhotonEnergy(500.0 * Units.Nanometre) / Units.ElectronVolt, 2.4, 2.5);
    }

    [Fact]
    public void ConfinedEnergy_OfAnElectron_GrowsWithTheSquareOfTheLevel()
    {
        var ground = MatterWaves.ConfinedEnergy(1, 9.109e-31 * Units.Kilogram, Units.Nanometre);
        var excited = MatterWaves.ConfinedEnergy(2, 9.109e-31 * Units.Kilogram, Units.Nanometre);

        AssertRelative(6.0247e-20, ground / Units.Joule);
        Assert.Equal(4.0, excited / ground, 9);
    }

    [Fact]
    public void HydrogenEnergy_OfTheFirstLevels_IsWhatTheSpectrumShows()
    {
        Assert.Equal(-13.6, MatterWaves.HydrogenEnergy(1, 13.6 * Units.ElectronVolt) / Units.ElectronVolt, 12);
        Assert.Equal(-3.4, MatterWaves.HydrogenEnergy(2, 13.6 * Units.ElectronVolt) / Units.ElectronVolt, 12);

        // The red line of hydrogen is the fall from the third level to the second.
        var binding = MeasuredConstants.RydbergEnergy.Quantity;
        var red = MatterWaves.HydrogenEnergy(3, binding) - MatterWaves.HydrogenEnergy(2, binding);
        AssertRelative(656.11, DefinedConstants.SpeedOfLight / MatterWaves.FrequencyOf(red) / Units.Nanometre);
    }

    [Fact]
    public void FrequencyOf_AnElectronVolt_IsTheKnownOne()
    {
        AssertRelative(2.417989e14, MatterWaves.FrequencyOf(Units.ElectronVolt) / Units.Hertz);
        AssertRelative(2 * 2.417989e14, MatterWaves.FrequencyOf(2.0 * Units.ElectronVolt) / Units.Hertz);
    }

    // An electron that has fallen through 100 volts, the wave that Davisson and Germer saw bent by a crystal.
    [Fact]
    public void WavelengthOf_AFastElectron_MatchesElectronDiffraction()
    {
        var mass = MeasuredConstants.ElectronMass.Quantity;
        var speed = (2.0 * (DefinedConstants.ElementaryCharge * (100.0 * Units.Volt)) / mass).SquareRoot();

        AssertRelative(1.2264e-10, MatterWaves.WavelengthOf(mass * speed) / Units.Metre);
        AssertRelative(2.4529e-10, MatterWaves.WavelengthOf(mass * speed / 2.0) / Units.Metre);
    }

    [Fact]
    public void RestEnergy_OfAKilogram_IsTheSquareOfTheSpeedOfLight() =>
        Assert.Equal(299_792_458.0 * 299_792_458.0, MatterWaves.RestEnergy(Units.Kilogram) / Units.Joule, 2);

    private static void AssertRelative(double expected, double actual) =>
        Assert.InRange(actual / expected, 0.9999, 1.0001);
}
