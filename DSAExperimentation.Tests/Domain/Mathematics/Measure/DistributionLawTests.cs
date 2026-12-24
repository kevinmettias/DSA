using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// The finite-distribution laws and the two existing sampling engines over the same weights:
// probabilities are nonnegative and normalize to one, event probabilities are additive, expectation
// is linear and constant functions have their own value as expectation; alias and prefix-sum
// samplers both draw each outcome in proportion to its integer weight.
public sealed class DistributionLawTests
{
    private static readonly WeightedDistribution<string> Sample = new(["a", "b", "c"], [1, 2, 3]);

    [Fact]
    public void Probabilities_AreNonnegativeAndSumToOne()
    {
        var sum = 0.0;

        for (var index = 0; index < Sample.Count; index++)
        {
            var probability = Sample.ProbabilityOf(index);
            Assert.True(probability >= 0);
            sum += probability;
        }

        Assert.Equal(1.0, sum, 12);
    }

    [Fact]
    public void EventProbability_IsAdditiveOverDisjointEvents()
    {
        var first = Sample.ProbabilityOf(outcome => outcome == "a");
        var second = Sample.ProbabilityOf(outcome => outcome == "c");

        Assert.Equal(first + second, Sample.ProbabilityOf(outcome => outcome is "a" or "c"), 12);
        Assert.Equal(1.0, Sample.ProbabilityOf(_ => true), 12);
    }

    [Fact]
    public void Expectation_IsLinear()
    {
        static double First(string outcome) => outcome.Length;
        static double Second(string outcome) => outcome[0] - 'a';

        var combined = Sample.Expectation(outcome => 2 * First(outcome) + 3 * Second(outcome));

        Assert.Equal(
            2 * Sample.Expectation(First) + 3 * Sample.Expectation(Second),
            combined,
            12);
        Assert.Equal(1.0, Sample.Expectation(_ => 1), 12);
    }

    [Fact]
    public void AliasAndPrefixSamplers_DrawInProportionToWeights()
    {
        var alias = DistributionSamplers.AliasOf(Sample);
        var prefix = DistributionSamplers.PrefixSumOf(Sample);
        var aliasCounts = new int[Sample.Count];
        var prefixCounts = new int[Sample.Count];

        for (var column = 0; column < alias.Columns; column++)
        {
            for (var ticket = 0; ticket < alias.Total; ticket++)
            {
                aliasCounts[alias.IndexFor(column, ticket)]++;
            }
        }

        for (var ticket = 0; ticket < prefix.Total; ticket++)
        {
            prefixCounts[prefix.IndexFor(ticket)]++;
        }

        Assert.Equal([3, 6, 9], aliasCounts);
        Assert.Equal([1, 2, 3], prefixCounts);
    }

    [Fact]
    public void EventProbability_HoldsWhenTheWeightsSumPastAnInt()
    {
        var heavy = new WeightedDistribution<string>(["a", "b"], [int.MaxValue, int.MaxValue]);

        Assert.Equal(1.0, heavy.ProbabilityOf(_ => true), 12);
        Assert.Equal(0.5, heavy.ProbabilityOf(outcome => outcome == "a"), 12);
    }
}
