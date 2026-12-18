using DSAExperimentation.DataStructures.Capabilities.Prefixes;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Tries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The prefix-map experiment (program S; ARCHITECTURE 21.10): one workload of stored words and probes over every
// implementation of IPrefixMap through one generic loop - the trie under the dense slot store (the baseline), the
// packed slot store and the hashed store; the edge-map trie, a general labelled graph's storage holding a tree;
// the sorted array, no tree at all; and the prefix closure, every prefix hashed. Each arm builds its map from
// empty, so insertion is in every row; the sorted array's insertion shifts later keys, which bounds the sizes.
// Its arms are generated from PrefixMapConfigurations (phase 5): one per configuration declared benchmarked, each
// Arm over the map, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(PrefixMapConfigurations))]
public partial class PrefixMapImplementationBenchmarks
{
    private PrefixWorkload _workload = null!;

    [Params(1_000, 10_000)]
    public int Words { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = PrefixWorkload.Build(Words);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TMap>(TMap configuration)
        where TMap : IPrefixMap<int> =>
        PrefixRuns.Of(configuration, _workload);
}
