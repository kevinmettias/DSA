using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class StatisticalCrownLawsTests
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

    [Fact]
    public void CramerLegendreRate_MatchesBernoulliRateFunction()
    {
        var legendre = LargeDeviations.LegendreRate(0.3, 0.5);
        var closedForm = LargeDeviations.RateFunction(0.3, 0.5);
        Assert.Equal(closedForm, legendre, 3);
        Assert.True(closedForm > 0);
    }

    [Fact]
    public void GaussMarkov_ResidualsAreOrthogonalToDesign()
    {
        double[][] features = [[1, 0], [0, 1], [1, 1], [2, 1]];
        double[] response = [6, 7, 9, 11];
        var residuals = GaussMarkov.Residuals(features, response);
        Assert.Equal(4, residuals.Length);
        Assert.True(GaussMarkov.ResidualsOrthogonalToDesign(features, response));
        Assert.Equal(0.0, residuals.Sum(), 9);
    }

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
}
