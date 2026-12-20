using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The labeled transition tree experiment (ARCHITECTURE 21.10): one set of seeded paths and probes walked over
// LabeledTransitionTreeConfigurations' general labeled transition tree and dense-slot word trie. Each arm builds
// from the paths and walks the probes through ILabeledTransitionLookup and LabeledWalk, so construction is in
// every row.
// Its arms are generated from LabeledTransitionTreeConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the walk strategy, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(LabeledTransitionTreeConfigurations))]
public partial class LabeledTransitionTreeBenchmarks
{
    private const int Seed = 311;
    private const int LongestProbe = 6;

    private string[] _paths = null!;
    private string[] _probes = null!;

    [Params(100, 1_000)]
    public int Words { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _paths = Enumerable.Range(0, Words).Select(_ => Word(random, LongestProbe)).ToArray();
        _probes = Enumerable.Range(0, Words).Select(index =>
        {
            var path = _paths[index];
            var prefix = path[..random.Next(path.Length + 1)];
            return random.Next(4) == 0 ? $"{prefix}{Word(random, 1)}" : prefix;
        }).ToArray();
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private bool[] Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, LabeledTransitionTreeConfigurations.ILabeledTransitionTreeStrategy<TStrategy> =>
        TStrategy.Walk(configuration, _paths, _probes);

    private static string Word(Random random, int longest) =>
        new([.. Enumerable.Range(0, random.Next(1, longest + 1)).Select(_ => (char)('a' + random.Next(5)))]);
}
