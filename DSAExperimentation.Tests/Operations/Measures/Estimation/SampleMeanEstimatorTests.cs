using DSAExperimentation.Operations.Measures.Estimation;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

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

    // Fifty draws at each of two values one apart: the variance is 25/99, however large the values are.
    [Fact]
    public void StandardError_SurvivesALargeMean()
    {
        var draws = 0;
        var estimate = SampleMeanEstimator.Estimate(
            (ref DSAExperimentation.Domain.Computing.Pseudorandom.Pcg32 _) => 1e8 + (draws++ % 2), 100);

        Assert.Equal(1e8 + 0.5, estimate.Mean, 6);
        Assert.Equal(Math.Sqrt(25.0 / 99.0 / 100.0), estimate.StandardError, 9);
    }

    [Fact]
    public void OneDraw_SaysNothingAboutTheError() =>
        Assert.True(double.IsNaN(SampleMeanEstimator.Estimate(
            (ref DSAExperimentation.Domain.Computing.Pseudorandom.Pcg32 _) => 3.0, 1).StandardError));
}
