using DSAExperimentation.Domain.Science.Physics;

namespace DSAExperimentation.Tests.Domain.Science.Physics;

// Optics relations and basic quantum models.
public sealed class QuantumModelsTests
{
    [Fact]
    public void Optics_GeometricAndWaveFacts()
    {
        Assert.Equal(Math.Asin(1.0 / 1.5), Optics.CriticalAngle(1.5, 1.0), 12);
        Assert.Equal(20.0, Optics.MirrorImageDistance(10.0, 20.0), 12);
        Assert.Equal(-1.0, Optics.Magnification(20.0, 20.0), 12);
        Assert.Equal(1.0e-3, Optics.DoubleSlitFringeSpacing(500e-9, 2.0, 1.0e-3), 15);
        Assert.Equal(Math.PI / 6.0, Optics.SingleSlitFirstMinimum(0.5, 1.0), 12);
        Assert.Equal(Math.PI / 6.0, Optics.GratingAngle(0.5, 1.0, 1), 12);
        Assert.Equal(1.22e-3, Optics.RayleighAngle(1.0e-3, 1.0), 12);
        Assert.InRange(Optics.PhotonEnergy(500e-9), 3.9e-19, 4.0e-19);
    }

    [Fact]
    public void QuantumModels_KnownEnergyAndWaveRelations()
    {
        var ground = QuantumModels.InfiniteWellEnergy(1, 9.109e-31, 1.0e-9);
        var excited = QuantumModels.InfiniteWellEnergy(2, 9.109e-31, 1.0e-9);
        AssertRelative(6.0247e-20, ground);
        Assert.Equal(4.0, excited / ground, 9);
        Assert.Equal(-13.6, QuantumModels.HydrogenEnergyEv(1), 12);
        Assert.Equal(-3.4, QuantumModels.HydrogenEnergyEv(2), 12);
        AssertRelative(2.417989e14, QuantumModels.ThresholdFrequency(1.0));
        AssertRelative(2 * 2.417989e14, QuantumModels.ThresholdFrequency(2.0));
    }

    // An electron that crossed 100 volts has the wavelength 1.2264e-10 m (12.264 Å over the root of the voltage).
    [Fact]
    public void DeBroglieWavelength_MatchesElectronDiffraction()
    {
        var momentum = Math.Sqrt(2 * 9.1093837e-31 * 100 * 1.602176634e-19);

        AssertRelative(1.2264e-10, QuantumModels.DeBroglieWavelength(momentum));
        AssertRelative(2.4529e-10, QuantumModels.DeBroglieWavelength(momentum / 2));
    }

    // Such small and large numbers have to be compared by their ratio.
    private static void AssertRelative(double expected, double actual) =>
        Assert.InRange(actual / expected, 0.9999, 1.0001);
}
