using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class SampleMeanEstimatorTests
{
    [Fact]
    public void Estimate_AveragesUniformDrawsWithSmallError()
    {
        var estimate = SampleMeanEstimator.Estimate(
            (ref DSAExperimentation.Domain.Computing.Pseudorandom.Pcg32 generator) =>
                generator.NextUInt32() / (double)uint.MaxValue,
            20_000,
            seed: 7);

        Assert.InRange(estimate.Mean, 0.48, 0.52);
        Assert.True(estimate.StandardError < 0.01);
    }
}
