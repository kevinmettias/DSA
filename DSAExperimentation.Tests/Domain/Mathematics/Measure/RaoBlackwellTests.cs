using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class RaoBlackwellTests
{
    [Fact]
    public void RaoBlackwell_ConditioningDoesNotIncreaseVariance()
    {
        var (original, conditioned) = RaoBlackwell.Variances(
            2, 0.5, sample => sample[0]);
        Assert.True(conditioned < original);
        Assert.Equal(0.125, conditioned, 12);

        var conditional = RaoBlackwell.ConditionalExpectations(2, 0.5, sample => sample[0]);
        Assert.Equal([0.0, 0.5, 1.0], conditional);
    }
}
