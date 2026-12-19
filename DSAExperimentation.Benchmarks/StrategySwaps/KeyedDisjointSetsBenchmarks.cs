using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Partitions;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The keyed disjoint-sets experiment (program S; ARCHITECTURE 21.10): the disjoint-sets script over word keys run
// through one generic loop over every implementation of IKeyedDisjointSets - the hand composition of the chained
// hash map and DisjointSet (the baseline); the indexed partition over that same pair, so the injection's own cost
// is a row of its own, and over the BCL dictionary with DisjointSet, the forest and quick-find, and over a sorted
// array with the forest, so the map is an axis as the partition is; the forest kept in dictionaries over the keys;
// and the member lists. Each arm builds its structure from the keys, so numbering them is in every row.
// Its arms are generated from KeyedDisjointSetsConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the partition, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(KeyedDisjointSetsConfigurations))]
public partial class KeyedDisjointSetsBenchmarks
{
    private KeyedDisjointSetsWorkload _workload = null!;

    [Params(UnionScript.RandomPairs, UnionScript.Chain)]
    public UnionScript Script { get; set; }

    [Params(1_000, 4_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = KeyedDisjointSetsWorkload.Build(Script, Count);

    private IEnumerable<string> Keys => _workload.Keys;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private bool[] Arm<TSets>(TSets configuration)
        where TSets : IKeyedDisjointSets<string> =>
        KeyedDisjointSetsRun.Of(configuration, _workload);
}
