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

    // With d = 1 + r the stock never does worse than the bond, so no price of the call is arbitrage-free.
    [Theory]
    [InlineData(1.2, 1.0)]
    [InlineData(1.0, 0.8)]
    public void CallValue_RefusesFactorsThatAdmitArbitrage(double up, double down) =>
        Assert.Throws<ArgumentException>(() => BinomialOptionPricing.CallValue(100.0, 100.0, up, down, 0.0, 1));
}
