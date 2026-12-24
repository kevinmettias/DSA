using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class LargeDeviationsTests
{
    [Fact]
    public void CramerLegendreRate_MatchesBernoulliRateFunction()
    {
        var legendre = LargeDeviations.LegendreRate(0.3, 0.5);
        var closedForm = LargeDeviations.RateFunction(0.3, 0.5);
        Assert.Equal(closedForm, legendre, 3);
        Assert.True(closedForm > 0);
    }

    // The best tilt lies between the points of any fixed grid, or beyond its end.
    [Theory]
    [InlineData(0.505, 0.5)]
    [InlineData(0.102, 0.1)]
    [InlineData(0.5, 1e-14)]
    [InlineData(0.5, 1e-300)]
    [InlineData(0.999999, 0.001)]
    public void LegendreRate_FindsTheBestTilt(double mean, double probability)
    {
        var expected = (mean * Math.Log(mean / probability)) + ((1 - mean) * Math.Log((1 - mean) / (1 - probability)));

        Assert.Equal(1.0, LargeDeviations.LegendreRate(mean, probability) / expected, 9);
    }

    [Fact]
    public void LogMomentGenerator_StaysFiniteForALargeTilt() =>
        Assert.Equal(800 - Math.Log(2), LargeDeviations.LogMomentGenerator(800, 0.5), 9);
}
