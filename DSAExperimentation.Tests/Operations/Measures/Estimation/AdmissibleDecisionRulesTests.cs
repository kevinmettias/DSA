using DSAExperimentation.Operations.Measures;
using DSAExperimentation.Operations.Measures.Estimation;
using DSAExperimentation.Tests.Operations.Measures.Fixtures;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

// Admissibility matches the Pareto frontier of two rules.
public sealed class AdmissibleDecisionRulesTests
{
    private static readonly BernoulliExperiment Experiment = new([0.25, 0.5, 0.75]);

    [Fact]
    public void AdmissibleRules_MatchTheParetoFrontier()
    {
        var rules = new IDecisionRule<double>[]
        {
            new ConstantRule(0.25),
            new ConstantRule(0.75),
            new ConstantRule(0.5),
        };

        var admissible = AdmissibleDecisionRules.AdmissibleRules(Experiment, rules, 0.25, 0.75);

        Assert.Equal([0, 1], admissible);
    }

    private sealed class ConstantRule(double estimate) : IDecisionRule<double>
    {
        public double Estimate(IReadOnlyList<int> sample) => estimate;
    }

    // One rule errs on the first two outcomes and the other on the third. Under both truths the chances are the same,
    // 3/10 and 1/2, though 0.1 + 0.2 is not 0.3 in binary. Neither rule is better, so both are admissible.
    [Fact]
    public void RulesWithEqualRisks_AreBothAdmissible()
    {
        var experiment = new FourOutcomes();
        IDecisionRule<int>[] rules = [new WrongOn(0, 1), new WrongOn(2)];

        Assert.Equal([0, 1], AdmissibleDecisionRules.AdmissibleRules(experiment, rules, 0, 1));
        Assert.Equal([0, 1], AdmissibleDecisionRules.AdmissibleRules(experiment, [.. rules.Reverse()], 0, 1));
    }

    private sealed class FourOutcomes : IStatisticalExperiment<int>
    {
        public IReadOnlyList<int> Parameters => [0, 1];

        public IDistribution<int> DistributionAt(int parameter) =>
            new WeightedDistribution<int>([0, 1, 2, 3], parameter == 0 ? [1, 2, 3, 4] : [1, 1, 2, 0]);

        public int Loss(int estimate, int truth) => estimate;
    }

    private sealed class WrongOn(params int[] outcomes) : IDecisionRule<int>
    {
        public int Estimate(IReadOnlyList<int> sample) => outcomes.Contains(sample[0]) ? 1 : 0;
    }
}
