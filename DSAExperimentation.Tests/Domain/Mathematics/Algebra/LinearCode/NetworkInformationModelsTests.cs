using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class NetworkInformationModelsTests
{
    [Fact]
    public void NetworkInformationModels_ComputeMacAndRelayBounds()
    {
        var sum = NetworkInformationModels.GaussianMacSumCapacity(1, 1, 1);
        Assert.Equal(0.5 * Math.Log2(5), sum, 12);
        Assert.Equal(0.5 * Math.Log2(2), NetworkInformationModels.GaussianMacCornerRate(1, 1), 12);
        Assert.True(sum > NetworkInformationModels.GaussianMacCornerRate(1, 1));
        Assert.Equal(2, NetworkInformationModels.RelayCutSetBound(3, 2), 12);
    }
}
