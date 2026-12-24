using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class BellmanContractionTests
{
    [Fact]
    public void BellmanContraction_ConvergesToItsFixedPoint()
    {
        var bellman = BellmanContraction.Solve(value => 2 + (0.5 * value), 0, 0.5);
        Assert.Equal(4.0, bellman, 9);
    }

    // v = 1 + g v has the solution 1 / (1 - g); v = max(1 + 0.9 v, 5) settles on the same branch at 10.
    [Fact]
    public void Solve_ReachesTheFixedPointWhenTheDiscountIsCloseToOne()
    {
        Assert.Equal(1000, BellmanContraction.Solve(value => 1 + (0.999 * value), 0, 0.999), 8);
        Assert.Equal(10000, BellmanContraction.Solve(value => 1 + (0.9999 * value), 0, 0.9999), 6);
        Assert.Equal(10, BellmanContraction.Solve(value => Math.Max(1 + (0.9 * value), 5), 0, 0.9), 9);
        Assert.Equal(7, BellmanContraction.Solve(_ => 7, 0, 0));
    }

    // Stopping when a step is below the tolerance is not enough: at discount g the error can still be
    // g / (1 - g) times that step.
    [Fact]
    public void Solve_BoundsTheErrorRatherThanTheLastStep() =>
        Assert.InRange(BellmanContraction.Solve(value => 1 + (0.99 * value), 0, 0.99, 1e-3), 100 - 1e-3, 100 + 1e-3);

    [Fact]
    public void Solve_RefusesAnOperatorThatDoesNotContract()
    {
        Assert.Throws<InvalidOperationException>(() => BellmanContraction.Solve(value => 1 + (2 * value), 0, 0.5));
        Assert.Throws<InvalidOperationException>(() => BellmanContraction.Solve(value => 1 - value, 0, 0.5));
    }
}
