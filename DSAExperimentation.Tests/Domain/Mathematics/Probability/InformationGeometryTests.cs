using DSAExperimentation.Domain.Mathematics.Probability;

namespace DSAExperimentation.Tests.Domain.Mathematics.Probability;

// Finite information geometry over the Bernoulli family and finite distributions: KL divergence
// matches its binary-entropy computation, the Bernoulli Fisher matrix is p(1-p) in the natural
// parameter, and the Shannon and Ingleton linear inequalities accept known valid tuples and reject
// violations.
public sealed class InformationGeometryTests
{
    [Fact]
    public void KullbackLeibler_MatchesKnownDivergenceAndInfinities()
    {
        var biased = new WeightedDistribution<string>(["a", "b"], [1, 3]);
        var uniform = new WeightedDistribution<string>(["a", "b"], [1, 1]);
        var deterministic = new WeightedDistribution<string>(["a", "b"], [1, 0]);

        Assert.Equal(0.0, InformationGeometry.KullbackLeibler(biased, biased), 12);
        Assert.Equal(
            0.25 * Math.Log2(0.5) + 0.75 * Math.Log2(1.5),
            InformationGeometry.KullbackLeibler(biased, uniform),
            12);
        Assert.Equal(double.PositiveInfinity, InformationGeometry.KullbackLeibler(biased, deterministic));
    }

    [Fact]
    public void BernoulliFisherInformation_MatchesPOneMinusP()
    {
        Assert.Equal(0.25, InformationGeometry.BernoulliFisherInformation(0.0)[0][0], 12);
        Assert.Equal(0.1875, InformationGeometry.BernoulliFisherInformation(Math.Log(3.0))[0][0], 12);
        Assert.Equal(0.0, InformationGeometry.BernoulliLogPartition(100.0) - 100.0, 9);
    }

    [Fact]
    public void InformationInequalities_AcceptKnownValuesAndRejectViolations()
    {
        Assert.True(InformationInequalities.Shannon(1.0, 1.0, 2.0));
        Assert.True(InformationInequalities.Shannon(1.0, 1.0, 1.0));
        Assert.False(InformationInequalities.Shannon(1.0, 1.0, 3.0));

        Assert.True(InformationInequalities.Ingleton(0.0, 0.0, 0.0));
        Assert.True(InformationInequalities.Ingleton(1.0, 1.0, 1.0));
        Assert.False(InformationInequalities.Ingleton(2.0, 0.5, 0.5));
    }
}
