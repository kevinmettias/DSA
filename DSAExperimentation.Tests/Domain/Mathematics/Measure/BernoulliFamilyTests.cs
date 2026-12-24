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

    // For a large parameter log(1 + e^x) is x, and p(1-p) is e^-x, which 1 - p rounds to zero.
    [Fact]
    public void ALargeParameter_KeepsTheLogPartitionAndTheInformation()
    {
        Assert.Equal(1000.0, BernoulliFamily.BernoulliLogPartition(1000.0), 9);
        Assert.Equal(1.0, BernoulliFamily.BernoulliLogPartition(-40.0) / Math.Exp(-40.0), 9);
        Assert.Equal(1.0, BernoulliFamily.BernoulliFisherInformation(40.0)[0][0] / Math.Exp(-40.0), 9);
        Assert.Equal(1.0, BernoulliFamily.BernoulliFisherInformation(-40.0)[0][0] / Math.Exp(-40.0), 9);
    }
}
