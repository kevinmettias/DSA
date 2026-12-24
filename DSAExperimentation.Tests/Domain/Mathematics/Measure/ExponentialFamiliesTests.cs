using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ExponentialFamiliesTests
{
    [Fact]
    public void ExponentialFamilyMean_IsGradientOfLogPartition()
    {
        var theta = 0.7;
        var step = 1e-6;
        var derivative = (ExponentialFamilies.BernoulliLogPartition(theta + step)
            - ExponentialFamilies.BernoulliLogPartition(theta - step)) / (2 * step);
        Assert.Equal(ExponentialFamilies.BernoulliMean(theta), derivative, 8);
        Assert.Equal(Math.Log(2), -ExponentialFamilies.LegendreConjugate(0.5), 12);
    }

    [Fact]
    public void LogPartition_StaysFiniteForALargeParameter() =>
        Assert.Equal(1000.0, ExponentialFamilies.BernoulliLogPartition(1000.0), 9);
}
