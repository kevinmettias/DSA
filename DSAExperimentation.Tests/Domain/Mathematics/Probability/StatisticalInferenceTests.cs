using DSAExperimentation.Domain.Mathematics.Probability;

namespace DSAExperimentation.Tests.Domain.Mathematics.Probability;

// A Bernoulli experiment over p in {1/4, 1/2, 3/4}: MLE on sample [1,1] picks 3/4, the sum statistic
// is sufficient while the first observation is not, a likelihood-ratio statistic separates the
// restricted family, admissibility matches the Pareto frontier of two rules, and the Cramer-Rao
// bound at theta=0 is 4 from U20's Fisher information 1/4.
public sealed class StatisticalInferenceTests
{
    private static readonly BernoulliExperiment Experiment = new([0.25, 0.5, 0.75]);

    [Theory]
    [InlineData(new[] { 1, 1 }, 0.75)]
    [InlineData(new[] { 0, 0 }, 0.25)]
    [InlineData(new[] { 1, 0 }, 0.5)]
    public void MaximumLikelihood_MatchesKnownAnswer(int[] sample, double expected)
    {
        Assert.Equal(expected, StatisticalInference.MaximumLikelihood(Experiment, sample), 12);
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

        Assert.True(StatisticalInference.IsSufficient(Experiment, sample => sample.Sum(), samples));
        Assert.False(StatisticalInference.IsSufficient(Experiment, sample => sample[0], samples));
    }

    [Fact]
    public void LikelihoodRatio_IsPositiveWhenFullFamilyHasLargerLikelihood()
    {
        var statistic = StatisticalInference.LikelihoodRatioStatistic(
            Experiment,
            Experiment.Parameters,
            [0.5],
            [1, 1]);

        Assert.True(statistic > 0);
    }

    [Fact]
    public void AdmissibleRules_MatchTheParetoFrontier()
    {
        var rules = new IDecisionRule<double>[]
        {
            new ConstantRule(0.25),
            new ConstantRule(0.75),
            new ConstantRule(0.5),
        };

        var admissible = StatisticalInference.AdmissibleRules(Experiment, rules, 0.25, 0.75);

        Assert.Equal([0, 1], admissible);
    }

    [Fact]
    public void BernoulliCramerRaoBound_AtZero_IsFour()
    {
        Assert.Equal(4.0, StatisticalInference.BernoulliCramerRaoBound(0.0), 12);
    }

    private sealed class BernoulliExperiment(IReadOnlyList<double> parameters) : IStatisticalExperiment<double>
    {
        public IReadOnlyList<double> Parameters { get; } = parameters;

        public IDistribution<int> DistributionAt(double parameter) =>
            new WeightedDistribution<int>([0, 1], [10_000 - Scaled(parameter), Scaled(parameter)]);

        public int Loss(double estimate, double truth) => Math.Abs(estimate - truth) < 1e-9 ? 0 : 1;

        private static int Scaled(double probability) => (int)Math.Round(probability * 10_000);
    }

    private sealed class ConstantRule(double estimate) : IDecisionRule<double>
    {
        public double Estimate(IReadOnlyList<int> sample) => estimate;
    }
}
