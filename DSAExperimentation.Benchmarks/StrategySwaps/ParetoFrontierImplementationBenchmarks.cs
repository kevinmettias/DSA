using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Capabilities.Frontiers;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Frontiers;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The frontier experiment (program S; ARCHITECTURE 21.10): one seeded stream of two-objective points offered through
// ParetoReadings to every implementation of IParetoFrontier - the scanned list under the minimize-both order (the
// baseline, ParetoFrontier) and the staircase that order allows - over independent points, whose skyline stays small,
// and anti-correlated ones, whose skyline grows with the stream. Each row builds its frontier inside the timed call.
// Its arms are generated from ParetoFrontierConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the frontier, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(ParetoFrontierConfigurations))]
public partial class ParetoFrontierImplementationBenchmarks
{
    private const int Seed = 1996;
    private const int Noise = 64;

    private (int X, int Y)[] _points = [];

    [Params(SkylineShape.Independent, SkylineShape.AntiCorrelated)]
    public SkylineShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Points { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _points = [.. Enumerable.Range(0, Points).Select(_ => PointOf(random))];
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TFrontier>(TFrontier configuration)
        where TFrontier : IParetoFrontier<(int X, int Y)> =>
        ParetoReadings.SizesAfterEach(configuration, _points);

    // An independent point, or one whose second coordinate falls as its first rises.
    private (int X, int Y) PointOf(Random random)
    {
        var x = random.Next(Points);

        if (Shape == SkylineShape.Independent)
        {
            return (x, random.Next(Points));
        }

        return (x, Points - x + random.Next(Noise));
    }
}
