using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// Lyapunov stability checks.
public sealed class LyapunovFunctionTests
{
    private static readonly double[] States = [-2.0, -0.5, 0.0, 0.5, 2.0];

    [Fact]
    public void Lyapunov_AcceptsAContractingMapAndRejectsAnExpandingOne()
    {
        Assert.True(LyapunovFunction.IsLyapunov(state => 0.5 * state, state => state * state, 0, States));
        Assert.True(LyapunovFunction.IsLyapunov(state => -state, Math.Abs, 0, States));
        Assert.False(LyapunovFunction.IsLyapunov(state => 1.1 * state, state => state * state, 0, States));
    }

    // Constants never increase, so they would show the expanding map to be stable. So would a function that is
    // positive on one side only.
    [Fact]
    public void Lyapunov_HasToBePositiveAwayFromTheEquilibrium()
    {
        Assert.False(LyapunovFunction.IsLyapunov(state => 1.1 * state, _ => 0, 0, States));
        Assert.False(LyapunovFunction.IsLyapunov(state => 1.1 * state, _ => 1, 0, States));
        Assert.False(LyapunovFunction.IsLyapunov(state => 1.1 * state, state => state < 0 ? -state : 0, 0, [0.5, 2]));
        Assert.False(LyapunovFunction.IsLyapunov(state => 0.5 * state, state => (state * state) - 1, 0, States));
    }

    // The map x/2 + 3/2 moves everything towards 3 and nothing towards 0.
    [Fact]
    public void Lyapunov_BelongsToOneEquilibrium()
    {
        static double Step(double state) => (0.5 * state) + 1.5;

        Assert.True(LyapunovFunction.IsLyapunov(Step, state => Math.Pow(state - 3, 2), 3, States));
        Assert.False(LyapunovFunction.IsLyapunov(Step, state => state * state, 0, States));
        Assert.False(LyapunovFunction.IsLyapunov(Step, state => Math.Pow(state - 3, 2), 0, States));

        // Everything but 0 itself comes closer to 0, which is therefore no equilibrium.
        Assert.False(LyapunovFunction.IsLyapunov(
            state => state == 0 ? 1 : 0.5 * state, state => state * state, 0, States));
    }
}
