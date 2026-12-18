using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Capabilities.Frontiers;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Frontiers;

// The two-objective Pareto frontiers (program S; phase 5): the scanned list under the minimize-both order and the
// staircase that order allows, each running ParetoFrontierContractTests.
/// <summary>The Pareto frontier family's configurations.</summary>
[Family(typeof(IParetoFrontier<(int X, int Y)>), LawSuite = "ParetoFrontierContractTests", Benchmark = "ParetoFrontierImplementationBenchmarks")]
public static class ParetoFrontierConfigurations
{
    /// <summary>The scanned list under the minimize-both order.</summary>
    /// <returns>An empty frontier.</returns>
    [Configuration("ScannedList", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static ParetoFrontier<(int X, int Y), MinimizeBothOrder> ScannedList() => new();

    /// <summary>The staircase sorted by X.</summary>
    /// <returns>An empty frontier.</returns>
    [Configuration("Staircase", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static StaircaseFrontier Staircase() => new();
}
