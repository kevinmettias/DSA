using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// The Bernoulli Fisher matrix is p(1-p) in the natural parameter.
public sealed class BernoulliFamilyTests
{
    [Fact]
    public void BernoulliFisherInformation_MatchesPOneMinusP()
    {
        Assert.Equal(0.25, BernoulliFamily.BernoulliFisherInformation(0.0)[0][0], 12);
        Assert.Equal(0.1875, BernoulliFamily.BernoulliFisherInformation(Math.Log(3.0))[0][0], 12);
        Assert.Equal(0.0, BernoulliFamily.BernoulliLogPartition(100.0) - 100.0, 9);
    }
}
