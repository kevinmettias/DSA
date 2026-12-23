using DSAExperimentation.Domain.Science.Physics;

namespace DSAExperimentation.Tests.Domain.Science.Physics;

// Classical thermodynamics, optics, waves and mechanics relations.
public sealed class ClassicalPhysicsTests
{
    [Fact]
    public void ThermodynamicsAndOptics_HoldTheKnownRelations()
    {
        Assert.Equal(8.314462618 * 300.0, ClassicalPhysics.IdealGasPressure(1.0, 300.0, 1.0), 9);
        Assert.Equal(0.5, ClassicalPhysics.CarnotEfficiency(600.0, 300.0), 12);
        Assert.Equal(Math.PI / 6.0, ClassicalPhysics.SnellTransmittedAngle(1.0, Math.PI / 6.0, 1.0), 12);
        Assert.Equal(20.0, ClassicalPhysics.ThinLensImageDistance(10.0, 20.0), 12);
        Assert.Equal(343.0, ClassicalPhysics.WaveSpeed(343.0, 1.0), 12);
        Assert.Equal(2.0 * Math.PI, ClassicalPhysics.HarmonicPeriod(1.0, 1.0), 12);
    }
}
