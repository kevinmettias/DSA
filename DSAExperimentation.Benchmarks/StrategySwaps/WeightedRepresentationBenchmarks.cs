using DSAExperimentation.Algorithms.Graphs.MinimumSpanningTrees;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The weighted graph's representation measured under its algorithms (program S; ARCHITECTURE 21.10): one seeded
// undirected graph as the adjacency array of lists (the baseline) and as the compressed runs, under Kruskal, which
// reads every edge once to collect its candidates, and Prim, which reads each vertex's edges as it grows. The
// algorithm and its answer are held constant within a pair; only how an edge is reached changes.
public class WeightedRepresentationBenchmarks
{
    private WeightedGraphWorkload _workload = null!;

    [Params(1_000, 50_000)]
    public int VertexCount { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = WeightedGraphWorkload.Build(VertexCount);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int KruskalOverAdjacencyArray() =>
        TotalWeight(MinimumSpanningTree.KruskalDense<WeightedAdjacencyArray<int>, DenseRangeVertices, int, ListEdges<int, int>, int>(
            new(_workload.Adjacency), new(_workload.VertexCount)));

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int KruskalOverCompressed() =>
        TotalWeight(MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int>(
            new(_workload.Compressed), new(_workload.VertexCount)));

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int PrimOverAdjacencyArray() =>
        TotalWeight(MinimumSpanningTree.Prim<WeightedAdjacencyArray<int>, DenseRangeVertices, int, ListEdges<int, int>, int>(
            new(_workload.Adjacency), new(_workload.VertexCount)));

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int PrimOverCompressed() =>
        TotalWeight(MinimumSpanningTree.Prim<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int>(
            new(_workload.Compressed), new(_workload.VertexCount)));

    // Every minimum spanning forest of one graph weighs the same, so the arms' answers agree though Kruskal and
    // Prim accept edges in different orders.
    private static int TotalWeight(List<(int A, int B, int Weight)> forest) => forest.Sum(edge => edge.Weight);
}
