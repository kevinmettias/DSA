using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// The Cramer-Rao bound at theta=0 is 4 from U20's Fisher information 1/4.
public sealed class CramerRaoTests
{
    [Fact]
    public void BernoulliCramerRaoBound_AtZero_IsFour()
    {
        Assert.Equal(4.0, CramerRao.BernoulliCramerRaoBound(0.0), 12);
    }
}
