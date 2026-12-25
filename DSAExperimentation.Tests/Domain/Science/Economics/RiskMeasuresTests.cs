using DSAExperimentation.Domain.Science.Economics;

namespace DSAExperimentation.Tests.Domain.Science.Economics;

public sealed class RiskMeasuresTests
{
    [Fact]
    public void RiskMeasures_MatchKnownQuantiles()
    {
        double[] returns = [-0.2, -0.1, 0.0, 0.1, 0.2, 0.3];
        Assert.Equal(-0.1, RiskMeasures.ValueAtRisk(returns, new(0.8)), 12);

        // The tail holds 1.2 of the 6 observations: all of -0.2 and a fifth of -0.1.
        Assert.Equal(-0.22 / 1.2, RiskMeasures.ConditionalValueAtRisk(returns, new(0.8)), 12);
    }

    // VaR at confidence c is the smallest loss l with P(L > l) <= 1 - c (McNeil, Frey and Embrechts,
    // Quantitative Risk Management). The brute force compares those counts in whole percents.
    [Fact]
    public void ValueAtRisk_MatchesItsDefinitionAtEveryWholePercent()
    {
        for (var count = 1; count <= 200; count++)
        {
            var returns = Enumerable.Range(0, count).Select(value => (double)value).ToArray();
            for (var percent = 1; percent < 100; percent++)
            {
                var expected = returns.Last(value =>
                    returns.Count(other => other < value) * 100 <= (100 - percent) * count);

                Assert.Equal(expected, RiskMeasures.ValueAtRisk(returns, new(percent / 100.0)));
            }
        }
    }

    [Fact]
    public void ValueAtRisk_AllowsOneWorseReturnWhenTheTailHoldsOneObservation()
    {
        double[] ten = [.. Enumerable.Range(1, 10).Select(value => -value / 100.0)];
        double[] twenty = [.. Enumerable.Range(1, 20).Select(value => -value / 100.0)];

        Assert.Equal(-0.09, RiskMeasures.ValueAtRisk(ten, new(0.9)), 12);
        Assert.Equal(-0.19, RiskMeasures.ValueAtRisk(twenty, new(0.95)), 12);
        Assert.Equal(-0.10, RiskMeasures.ConditionalValueAtRisk(ten, new(0.9)), 12);
    }

    // Rockafellar and Uryasev define the conditional value at risk of a loss L at confidence c as the minimum over
    // t of t + E[max(L - t, 0)] / (1 - c). That function is convex and bends only at sample points.
    [Fact]
    public void ConditionalValueAtRisk_IsTheRockafellarUryasevMinimum()
    {
        double[] returns = [0.04, -0.31, 0.12, -0.02, -0.02, 0.27, -0.11, 0.05, -0.18, 0.09, 0.01];

        for (var percent = 1; percent < 100; percent++)
        {
            var confidence = percent / 100.0;
            var expected = returns.Min(candidate =>
                -candidate + (returns.Average(value => Math.Max(candidate - value, 0.0)) / (1.0 - confidence)));

            Assert.Equal(-expected, RiskMeasures.ConditionalValueAtRisk(returns, new(confidence)), 12);
        }
    }
}
