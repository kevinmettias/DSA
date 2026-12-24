using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class AssetPricingTests
{
    [Fact]
    public void AssetPricing_PricesWithoutArbitrage()
    {
        Assert.Equal(0.75, AssetPricing.RiskNeutralProbability(1.1, 0.9, 0.05), 12);
        Assert.True(AssetPricing.IsArbitrageFree(100.0, 1.1, 0.9, 0.05));
        Assert.False(AssetPricing.IsArbitrageFree(100.0, 1.0, 0.9, 0.05));
    }

    // Stock bought with borrowed money gains spot * (u - (1 + r)) or spot * (d - (1 + r)). When one is
    // zero and the other is not, that portfolio or its reverse can win and cannot lose.
    [Theory]
    [InlineData(1.2, 1.0, 0.0, false)]
    [InlineData(1.0, 0.8, 0.0, false)]
    [InlineData(1.1, 0.9, 0.1, false)]
    [InlineData(1.2, 0.8, 0.0, true)]
    [InlineData(1.05, 1.05, 0.05, true)] // the stock is the bond
    [InlineData(1.05, 1.05, 0.0, false)]
    public void IsArbitrageFree_NeedsTheRiskFreeReturnStrictlyBetweenTheFactors(
        double up, double down, double rate, bool expected) =>
        Assert.Equal(expected, AssetPricing.IsArbitrageFree(100.0, up, down, rate));
}
