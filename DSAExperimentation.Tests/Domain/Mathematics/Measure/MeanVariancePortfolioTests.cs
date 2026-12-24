using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class MeanVariancePortfolioTests
{
    private static readonly double[] Means = [0.05, 0.10, 0.12];

    private static readonly double[][] Covariance = [[0.04, 0.01, 0.0], [0.01, 0.09, 0.03], [0.0, 0.03, 0.16]];

    // The equations of the stationary point solved in fractions.
    [Theory]
    [InlineData(0.0, 61.0 / 92.0, 9.0 / 46.0, 13.0 / 92.0)]
    [InlineData(0.25, 383.0 / 736.0, 101.0 / 368.0, 151.0 / 736.0)]
    [InlineData(1.0, 17.0 / 184.0, 47.0 / 92.0, 73.0 / 184.0)]
    public void ThreeAssets_HaveTheWeightsOfTheStationaryPoint(double riskTolerance, double first, double second, double third)
    {
        var weights = MeanVariancePortfolio.Choose(Means, Covariance, riskTolerance);

        Assert.Equal(first, weights[0], 8);
        Assert.Equal(second, weights[1], 8);
        Assert.Equal(third, weights[2], 8);
    }

    // Returns may be written in percent or in millionths; the best mixture is the same.
    [Theory]
    [InlineData(1e-9)]
    [InlineData(1e-6)]
    [InlineData(1e6)]
    [InlineData(1e12)]
    public void TheUnitOfTheReturns_ChangesNothing(double unit)
    {
        var weights = MeanVariancePortfolio.Choose(
            [.. Means.Select(mean => mean * unit)],
            [.. Covariance.Select(row => row.Select(entry => entry * unit * unit).ToArray())],
            riskTolerance: unit);

        Assert.Equal(17.0 / 184.0, weights[0], 8);
        Assert.Equal(47.0 / 92.0, weights[1], 8);
        Assert.Equal(73.0 / 184.0, weights[2], 8);
    }

    [Fact]
    public void TheLeastVariance_IsBelowThatOfEveryAsset()
    {
        var weights = MeanVariancePortfolio.Choose(Means, Covariance, riskTolerance: 0.0);

        Assert.Equal(131.0 / 4600.0, MeanVariancePortfolio.Variance(Covariance, weights), 10);
    }

    [Theory]
    [InlineData(1.0, 4.0 / 13.0)]
    [InlineData(2.0, 0.0)]
    public void AnAsset_IsLeftOutAndNotSoldShort(double riskTolerance, double expectedFirst)
    {
        var weights = MeanVariancePortfolio.Choose([0.05, 0.10], [[0.04, 0.0], [0.0, 0.09]], riskTolerance);

        Assert.Equal(expectedFirst, weights[0], 9);
        Assert.Equal(1.0 - expectedFirst, weights[1], 9);
    }

    [Fact]
    public void NoOtherMixture_HasAsMuchMeanAndLessVariance()
    {
        for (var riskTolerance = 0.0; riskTolerance <= 4.0; riskTolerance += 0.25)
        {
            var chosen = MeanVariancePortfolio.Choose(Means, Covariance, riskTolerance);
            var (mean, variance) = (MeanVariancePortfolio.Mean(Means, chosen), MeanVariancePortfolio.Variance(Covariance, chosen));
            for (var first = 0; first <= 100; first++)
            {
                for (var second = 0; first + second <= 100; second++)
                {
                    double[] other = [first / 100.0, second / 100.0, (100 - first - second) / 100.0];
                    Assert.False(
                        MeanVariancePortfolio.Mean(Means, other) >= mean
                            && MeanVariancePortfolio.Variance(Covariance, other) < variance - 1e-9,
                        $"{riskTolerance}: {first}, {second}");
                }
            }
        }
    }
}
