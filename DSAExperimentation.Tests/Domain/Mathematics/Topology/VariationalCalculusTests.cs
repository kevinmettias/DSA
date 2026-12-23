using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// Euler-Lagrange stationarity for the discrete kinetic Lagrangian and Lyapunov stability checks.
public sealed class VariationalCalculusTests
{
    [Fact]
    public void EulerLagrange_IsZeroOnTheStraightFreeParticlePath()
    {
        static double Lagrangian(double previous, double next)
        {
            var velocity = next - previous;
            return 0.5 * velocity * velocity;
        }

        Assert.True(VariationalCalculus.IsStationary(Lagrangian, [0.0, 1.0, 2.0, 3.0]));
        Assert.False(VariationalCalculus.IsStationary(Lagrangian, [0.0, 1.0, 3.0]));
    }

    [Fact]
    public void Lyapunov_AcceptsAContractingMapAndRejectsAnExpandingOne()
    {
        double[] states = [-2.0, -0.5, 0.0, 0.5, 2.0];

        Assert.True(VariationalCalculus.IsLyapunov(state => 0.5 * state, state => state * state, states));
        Assert.False(VariationalCalculus.IsLyapunov(state => 1.1 * state, state => state * state, states));
    }
}
