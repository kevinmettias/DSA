using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// Euler-Lagrange stationarity for the discrete kinetic Lagrangian.
public sealed class EulerLagrangeTests
{
    [Fact]
    public void EulerLagrange_IsZeroOnTheStraightFreeParticlePath()
    {
        static double Lagrangian(double previous, double next)
        {
            var velocity = next - previous;
            return 0.5 * velocity * velocity;
        }

        Assert.True(EulerLagrange.IsStationary(Lagrangian, [0.0, 1.0, 2.0, 3.0]));
        Assert.False(EulerLagrange.IsStationary(Lagrangian, [0.0, 1.0, 3.0]));
    }
}
