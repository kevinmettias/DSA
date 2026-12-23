using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class DetectionTests
{
    [Fact]
    public void Detection_UsesLikelihoodsAndPriors()
    {
        Assert.Equal(1, Detection.MaximumLikelihood(0.2, 0.3));
        Assert.Equal(0, Detection.MaximumLikelihood(0.4, 0.1));
        Assert.Equal(0, Detection.MaximumAposteriori(0.2, 0.4, 0.3));
        Assert.Equal(1, Detection.MaximumAposteriori(0.8, 0.4, 0.3));
        Assert.True(Detection.NeymanPearson(4, 2));
        Assert.False(Detection.NeymanPearson(1, 2));
    }
}
