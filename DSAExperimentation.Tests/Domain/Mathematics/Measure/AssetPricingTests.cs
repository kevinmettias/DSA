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
}
