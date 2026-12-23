using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class BiasVarianceTests
{
    [Fact]
    public void BiasVariance_SplitsTheSquaredError()
    {
        var (squaredBias, variance, total) = BiasVariance.Decompose([1.0, 3.0, 5.0], 2.0);

        Assert.Equal(1.0, squaredBias, 12);
        Assert.Equal(8.0 / 3.0, variance, 12);
        Assert.Equal(squaredBias + variance, total, 12);
    }
}
