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
        Assert.True(ground > 0.0);
        Assert.Equal(4.0, excited / ground, 9);
        Assert.Equal(-13.6, QuantumModels.HydrogenEnergyEv(1), 12);
        Assert.Equal(-3.4, QuantumModels.HydrogenEnergyEv(2), 12);
        Assert.Equal(6.62607015e-34, QuantumModels.DeBroglieWavelength(1.0), 15);
        Assert.True(QuantumModels.ThresholdFrequency(1.0) > 0.0);
    }
}
