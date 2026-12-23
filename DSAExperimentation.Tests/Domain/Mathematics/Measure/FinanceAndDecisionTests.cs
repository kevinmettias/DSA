using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// Time value of money, binomial pricing, risk measures, expected utility and uncertainty criteria.
public sealed class FinanceAndDecisionTests
{
    [Fact]
    public void TimeValue_BinomialAndRiskMeasures_MatchKnownValues()
    {
        Assert.Equal(100.0, TimeValue.PresentValue(110.0, 0.1, 1), 12);
        Assert.Equal(110.0, TimeValue.FutureValue(100.0, 0.1, 1), 12);
        Assert.True(TimeValue.AnnuityPresentValue(10.0, 0.1, 3) > 24.0);

        var call = BinomialOptionPricing.CallValue(100.0, 100.0, 1.1, 0.9, 0.0, 1);
        Assert.Equal(5.0, call, 12);

        double[] returns = [-0.2, -0.1, 0.0, 0.1, 0.2, 0.3];
        Assert.Equal(-0.1, RiskMeasures.ValueAtRisk(returns, 0.8), 12);
        Assert.Equal(-0.15, RiskMeasures.ConditionalValueAtRisk(returns, 0.8), 12);

        Assert.Equal(0.75, AssetPricing.RiskNeutralProbability(1.1, 0.9, 0.05), 12);
        Assert.True(AssetPricing.IsArbitrageFree(100.0, 1.1, 0.9, 0.05));
        Assert.False(AssetPricing.IsArbitrageFree(100.0, 1.0, 0.9, 0.05));
    }

    [Fact]
    public void DecisionTheory_ExpectedUtilityMaximinAndRegret()
    {
        Assert.Equal(4.0, ExpectedUtility.Value([2.0, 6.0], [0.5, 0.5]), 12);
        double[][] payoffs = [[1.0, 4.0], [3.0, 2.0]];
        Assert.Equal(2.0, UncertaintyDecision.Maximin(payoffs), 12);
        Assert.Equal(2.0, UncertaintyDecision.MinimaxRegret(payoffs), 12);
        Assert.NotEmpty(ExpectedUtility.Theorem);

        Assert.True(AllaisParadox.PrefersCertaintyAboveGamble(1.0, 1.05));
        Assert.False(AllaisParadox.PrefersTenPercentFiveMillion(1.0, 1.05));
        Assert.True(AllaisParadox.PrefersTenPercentFiveMillion(1.0, 1.2));
        Assert.False(AllaisParadox.PrefersCertaintyAboveGamble(1.0, 1.2));
        Assert.True(EllsbergParadox.KnownUrnPreferredForBothColours(0.5));
        Assert.False(EllsbergParadox.KnownUrnPreferredForBothColours(0.3));
        Assert.False(EllsbergParadox.KnownUrnPreferredForBothColours(0.7));

        foreach (var ratio in new[] { 0.5, 1.05, 1.1, 1.2, 2.0 })
        {
            Assert.False(
                AllaisParadox.PrefersCertaintyAboveGamble(1.0, ratio)
                && AllaisParadox.PrefersTenPercentFiveMillion(1.0, ratio));
        }
    }
}
