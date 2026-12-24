using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class NetworkInformationModelsTests
{
    [Fact]
    public void NetworkInformationModels_ComputeMacAndRelayBounds()
    {
        var sum = NetworkInformationModels.GaussianMacSumCapacity(1, 1, 1);
        Assert.Equal(0.5 * Math.Log2(3), sum, 12);
        Assert.Equal(0.5 * Math.Log2(2), NetworkInformationModels.GaussianMacCornerRate(1, 1), 12);
        Assert.True(sum > NetworkInformationModels.GaussianMacCornerRate(1, 1));
        Assert.Equal(2, NetworkInformationModels.RelayCutSetBound(3, 2), 12);
    }

    // The users send independent codewords, so the received powers add and the amplitudes do not
    // (Cover and Thomas, Elements of Information Theory, on the Gaussian multiple-access channel).
    [Theory]
    [InlineData(1, 1, 1, 0.79248125036057809)]
    [InlineData(3, 4, 1, 1.5)]
    [InlineData(6, 0, 2, 1)]
    public void GaussianMacSumCapacity_AddsPowersNotAmplitudes(
        double firstPower, double secondPower, double noise, double expected)
    {
        var sum = NetworkInformationModels.GaussianMacSumCapacity(firstPower, secondPower, noise);

        Assert.Equal(expected, sum, 12);
        Assert.True(sum <= NetworkInformationModels.GaussianMacCornerRate(firstPower, noise)
            + NetworkInformationModels.GaussianMacCornerRate(secondPower, noise) + 1e-12);
    }
}
