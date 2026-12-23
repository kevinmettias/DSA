using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class LimitTheoremsTests
{
    [Fact]
    public void LimitTheorems_SimulatedMeansConverge()
    {
        Assert.True(
            LimitTheorems.BernoulliStandardError(0.5, 100) < LimitTheorems.BernoulliStandardError(0.5, 10));
        Assert.InRange(LimitTheorems.SimulateBernoulliMean(0.3, 10_000), 0.28, 0.32);
        var (mean, variance) = LimitTheorems.SimulateStandardizedBinomial(40, 0.5, 2000);
        Assert.InRange(mean, -0.12, 0.12);
        Assert.InRange(variance, 0.8, 1.2);
    }
}
