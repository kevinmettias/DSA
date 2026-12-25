using DSAExperimentation.Operations.Measures;
using DSAExperimentation.Operations.Measures.Estimation;

namespace DSAExperimentation.Tests.Operations.Measures.Fixtures;

// A Bernoulli experiment over a finite parameter set with zero-one loss.
internal sealed class BernoulliExperiment(IReadOnlyList<double> parameters) : IStatisticalExperiment<double>
{
    public IReadOnlyList<double> Parameters { get; } = parameters;

    public IDistribution<int> DistributionAt(double parameter) =>
        new WeightedDistribution<int>([0, 1], [10_000 - Scaled(parameter), Scaled(parameter)]);

    public int Loss(double estimate, double truth) => Math.Abs(estimate - truth) < 1e-9 ? 0 : 1;

    private static int Scaled(double probability) => (int)Math.Round(probability * 10_000);
}
