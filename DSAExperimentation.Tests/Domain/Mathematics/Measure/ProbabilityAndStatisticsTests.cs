using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// Concentration, limit-theorem standard error, Bayes' rule, Neyman-Pearson and least squares.
public sealed class ProbabilityAndStatisticsTests
{
    [Fact]
    public void ConcentrationBounds_HaveTheirKnownValuesAndShrinkWithSamples()
    {
        Assert.Equal(0.25, Concentration.Markov(1.0, 4.0), 12);
        Assert.Equal(0.25, Concentration.Chebyshev(1.0, 2.0), 12);
        Assert.True(Concentration.ChernoffBernoulli(100, 0.5, 0.1) < Concentration.ChernoffBernoulli(10, 0.5, 0.1));
        Assert.True(Concentration.ChernoffBernoulli(100, 0.5, 0.1) > 0.0);
        Assert.True(Concentration.Hoeffding(100, 1.0, 0.1) < Concentration.Hoeffding(10, 1.0, 0.1));
        Assert.True(Concentration.Hoeffding(100, 1.0, 0.1) > 0.0);
        Assert.True(
            LimitTheorems.BernoulliStandardError(0.5, 100) < LimitTheorems.BernoulliStandardError(0.5, 10));
        Assert.InRange(LimitTheorems.SimulateBernoulliMean(0.3, 10_000), 0.28, 0.32);
        var (mean, variance) = LimitTheorems.SimulateStandardizedBinomial(40, 0.5, 2000);
        Assert.InRange(mean, -0.12, 0.12);
        Assert.InRange(variance, 0.8, 1.2);
    }

    [Fact]
    public void BayesRule_AndNeymanPearson_MakeTheExpectedDecisions()
    {
        Assert.Equal(0.01 / 0.109, BayesRule.Posterior(0.01, 1.0, 0.1), 12);
        Assert.True(NeymanPearson.RejectNull(4.0, 2.0));
        Assert.False(NeymanPearson.RejectNull(1.0, 2.0));
    }

    [Fact]
    public void LeastSquares_RecoversTheExactLine()
    {
        var (slope, intercept) = LeastSquares.FitLine([0.0, 1.0, 2.0, 3.0], [1.0, 3.0, 5.0, 7.0]);

        Assert.Equal(2.0, slope, 12);
        Assert.Equal(1.0, intercept, 12);
    }
}
