using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// Lyapunov stability checks.
public sealed class LyapunovFunctionTests
{
    [Fact]
    public void Lyapunov_AcceptsAContractingMapAndRejectsAnExpandingOne()
    {
        double[] states = [-2.0, -0.5, 0.0, 0.5, 2.0];

        Assert.True(LyapunovFunction.IsLyapunov(state => 0.5 * state, state => state * state, states));
        Assert.False(LyapunovFunction.IsLyapunov(state => 1.1 * state, state => state * state, states));
    }
}
