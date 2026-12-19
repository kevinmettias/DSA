using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Partitions;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The disjoint-sets family measured inside a real algorithm (program S; ARCHITECTURE 21.10): Kruskal over one
// compressed weighted graph with its partition a strategy - the hard-coded DisjointSet (the baseline), the
// union-find forest under size and halving and under naive linking with no compression, the forest in one array
// with its roots holding their sizes, quick-find and the reachability partition. The sort of the candidate edges is the same in every row; what differs is the partition
// each IsConnected and Union reaches. Quick-find and the reachability partition grow quadratically, which bounds
// the sizes.
// Its arms are generated from KruskalPartitionConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the partition strategy, the declared baseline marked so; this class keeps the graph.
[ArmConfigurations(typeof(KruskalPartitionConfigurations))]
public partial class KruskalPartitionBenchmarks
{
    private WeightedGraphWorkload _workload = null!;

    [Params(500, 2_000)]
    public int VertexCount { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = WeightedGraphWorkload.Build(VertexCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<(int A, int B, int Weight)> Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, KruskalPartitionConfigurations.IKruskalPartitionStrategy<TStrategy> =>
        TStrategy.Forest(configuration, _workload.Compressed, _workload.VertexCount);
}
