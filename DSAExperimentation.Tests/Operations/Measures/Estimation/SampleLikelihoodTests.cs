using DSAExperimentation.Operations.Measures.Estimation;
using DSAExperimentation.Tests.Operations.Measures.Fixtures;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

// A Bernoulli experiment over p in {1/4, 1/2, 3/4}: MLE on sample [1,1] picks 3/4, the sum statistic is
// sufficient while the first observation is not, and a likelihood-ratio statistic separates the restricted family.
public sealed class SampleLikelihoodTests
{
    private static readonly BernoulliExperiment Experiment = new([0.25, 0.5, 0.75]);

    [Theory]
    [InlineData(new[] { 1, 1 }, 0.75)]
    [InlineData(new[] { 0, 0 }, 0.25)]
    [InlineData(new[] { 1, 0 }, 0.5)]
    public void MaximumLikelihood_MatchesKnownAnswer(int[] sample, double expected)
    {
        Assert.Equal(expected, SampleLikelihood.MaximumLikelihood(Experiment, sample), 12);
    }

    [Fact]
    public void Sufficiency_SumIsSufficientButFirstObservationIsNot()
    {
        IReadOnlyList<IReadOnlyList<int>> samples =
        [
            [1, 0],
            [0, 1],
            [1, 1],
            [0, 0],
        ];

        Assert.True(SampleLikelihood.IsSufficient(Experiment, sample => sample.Sum(), samples));
        Assert.False(SampleLikelihood.IsSufficient(Experiment, sample => sample[0], samples));
    }

    [Fact]
    public void LikelihoodRatio_IsPositiveWhenFullFamilyHasLargerLikelihood()
    {
        var statistic = SampleLikelihood.LikelihoodRatioStatistic(
            Experiment,
            Experiment.Parameters,
            [0.5],
            [1, 1]);

        Assert.True(statistic > 0);
    }

    // With p in {0, 1/2, 3/4} the likelihoods of (1,0) and (1,1) are 0, 1/4, 3/16 and 0, 1/4, 9/16. Their
    // ratio is 1 at one parameter and 1/3 at another, so a constant statistic is not sufficient; p = 0
    // rules both samples out and says nothing about the ratio.
    [Fact]
    public void Sufficiency_IsNotDecidedByAParameterThatRulesBothSamplesOut()
    {
        var experiment = new BernoulliExperiment([0.0, 0.5, 0.75]);
        IReadOnlyList<IReadOnlyList<int>> samples = [[1, 0], [1, 1]];

        Assert.False(SampleLikelihood.IsSufficient(experiment, _ => 0, samples));
    }

    // p = 1 allows (1,1) and rules (1,0) out, so no constant relates their likelihoods.
    [Fact]
    public void Sufficiency_FailsWhenAParameterRulesOutOnlyOneSample()
    {
        var experiment = new BernoulliExperiment([1.0, 0.5]);
        IReadOnlyList<IReadOnlyList<int>> samples = [[1, 0], [1, 1]];

        Assert.False(SampleLikelihood.IsSufficient(experiment, _ => 0, samples));
        Assert.True(SampleLikelihood.IsSufficient(experiment, sample => sample.Sum(), [[1, 0], [0, 1]]));
    }

    // (1/2)^4000 and (3/4)^4000 are both below the smallest double, but their logarithms are not.
    [Fact]
    public void LargeSamples_DoNotUnderflow()
    {
        int[] ones = [.. Enumerable.Repeat(1, 4000)];

        Assert.Equal(0.75, SampleLikelihood.MaximumLikelihood(Experiment, ones), 12);
        Assert.Equal(
            8000 * Math.Log(1.5),
            SampleLikelihood.LikelihoodRatioStatistic(Experiment, Experiment.Parameters, [0.5], ones),
            6);
        Assert.False(SampleLikelihood.IsSufficient(
            Experiment, _ => 0, [ones, [.. Enumerable.Repeat(0, 4000)]]));
    }
}
