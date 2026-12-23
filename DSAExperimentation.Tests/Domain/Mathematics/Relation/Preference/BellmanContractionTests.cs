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
}
