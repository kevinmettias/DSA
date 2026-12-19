using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PriorityQueues;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The decrease-key frontier experiment (program S; ARCHITECTURE 21.10): Dijkstra by decrease-key over one seeded
// graph, sparse and dense, with every dense-key implementation of IIndexedPriorityQueue as its frontier - the binary
// IndexedHeap (the baseline), the general tree heap over the binary shape, so the injection's cost is a row of its
// own, and over 4-ary and 16-ary shapes, and the scanned queue, the textbook O(V^2) frontier. The graph and the
// algorithm are fixed; only the frontier changes.
// Its arms are generated from DecreaseKeyFrontierConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the frontier strategy, the declared baseline marked so; this class keeps the graph.
[ArmConfigurations(typeof(DecreaseKeyFrontierConfigurations))]
public partial class DecreaseKeyFrontierBenchmarks
{
    private const int VertexCount = 2_000;

    private FrontierGraphWorkload _workload = null!;

    [Params(4, 256)]
    public int EdgesPerVertex { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = FrontierGraphWorkload.Build(VertexCount, EdgesPerVertex);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, DecreaseKeyFrontierConfigurations.IDecreaseKeyFrontierStrategy<TStrategy> =>
        TStrategy.Total(configuration, _workload.Graph, _workload.VertexCount);
}
