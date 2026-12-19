using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The weighted graph's representation measured under its algorithms (program S; ARCHITECTURE 21.10): one seeded
// undirected graph as the adjacency array of lists (the baseline) and as the compressed runs, under Kruskal, which
// reads every edge once to collect its candidates, and Prim, which reads each vertex's edges as it grows. The
// algorithm and its answer are held constant within a pair; only how an edge is reached changes.
// Its arms are generated from WeightedRepresentationConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the matrix cell, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(WeightedRepresentationConfigurations))]
public partial class WeightedRepresentationBenchmarks
{
    private WeightedGraphWorkload _workload = null!;

    [Params(1_000, 50_000)]
    public int VertexCount { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = WeightedGraphWorkload.Build(VertexCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, WeightedRepresentationConfigurations.IWeightedRepresentationStrategy<TStrategy> =>
        TStrategy.Total(configuration, _workload.Adjacency, _workload.Compressed, _workload.VertexCount);
}
