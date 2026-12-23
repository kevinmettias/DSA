using DSAExperimentation.Domain.Mathematics.Measure;
using DSAExperimentation.Tests.Domain.Mathematics.Measure.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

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
}
