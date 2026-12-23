using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class BinomialOptionPricingTests
{
    [Fact]
    public void BinomialOptionPricing_MatchesTheOneStepCall()
    {
        var call = BinomialOptionPricing.CallValue(100.0, 100.0, 1.1, 0.9, 0.0, 1);
        Assert.Equal(5.0, call, 12);
    }
}
