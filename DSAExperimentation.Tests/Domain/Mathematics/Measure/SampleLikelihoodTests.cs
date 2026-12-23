using DSAExperimentation.Domain.Mathematics.Measure;
using DSAExperimentation.Tests.Domain.Mathematics.Measure.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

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
}
