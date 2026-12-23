using DSAExperimentation.Domain.Science.Engineering;

namespace DSAExperimentation.Tests.Domain.Science.Engineering;

public sealed class AerospaceModelsTests
{
    [Fact]
    public void Aerodynamics_ThinAirfoilLiftAndForceRelationHold()
    {
        Assert.Equal(2 * Math.PI, Aerodynamics.LiftSlope, 12);
        Assert.Equal(Math.PI / 2, Aerodynamics.LiftCoefficient(0.25), 12);
        Assert.Equal(0.5 * 1.225 * 100 * 20 * 0.5, Aerodynamics.Lift(1.225, 10, 20, 0.5), 9);
    }

    [Fact]
    public void OrbitalMechanics_CircularVisVivaAndHohmannValuesHold()
    {
        const double mu = 3.986004418e14;
        var circular = OrbitalMechanics.CircularSpeed(mu, 6.678e6);
        Assert.InRange(circular, 7700, 7800);
        Assert.Equal(circular, OrbitalMechanics.VisVivaSpeed(mu, 6.678e6, 6.678e6), 6);

        var hohmann = OrbitalMechanics.HohmannDeltaV(mu, 6.678e6, 4.2164e7);
        Assert.InRange(hohmann, 3800, 4100);
    }
}
