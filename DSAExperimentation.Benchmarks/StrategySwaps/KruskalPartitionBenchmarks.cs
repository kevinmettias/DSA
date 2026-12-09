using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.MinimumSpanningTrees;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The disjoint-sets family measured inside a real algorithm (program S; ARCHITECTURE 21.10): Kruskal over one
// compressed weighted graph with its partition a strategy - the hard-coded DisjointSet (the baseline), the
// union-find forest under size and halving and under naive linking with no compression, the forest in one array
// with its roots holding their sizes, quick-find and the reachability partition. The sort of the candidate edges is the same in every row; what differs is the partition
// each IsConnected and Union reaches. Quick-find and the reachability partition grow quadratically, which bounds
// the sizes.
public class KruskalPartitionBenchmarks
{
    private WeightedGraphWorkload _workload = null!;

    [Params(500, 2_000)]
    public int VertexCount { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = WeightedGraphWorkload.Build(VertexCount);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<(int A, int B, int Weight)> StandardDisjointSet() =>
        MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int>(
            new(_workload.Compressed), new(_workload.VertexCount));

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<(int A, int B, int Weight)> ForestBySizeHalved() =>
        MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, UnionFindForest<LinkBySize, PathHalving>>(
            new(_workload.Compressed), new(_workload.VertexCount), new UnionFindForest<LinkBySize, PathHalving>(_workload.VertexCount));

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<(int A, int B, int Weight)> ForestNaiveUncompressed() =>
        MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, UnionFindForest<LinkNaively, NoCompression>>(
            new(_workload.Compressed), new(_workload.VertexCount), new UnionFindForest<LinkNaively, NoCompression>(_workload.VertexCount));

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<(int A, int B, int Weight)> SignedSizes() =>
        MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, SignedSizeForest>(
            new(_workload.Compressed), new(_workload.VertexCount), new SignedSizeForest(_workload.VertexCount));

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<(int A, int B, int Weight)> QuickFindLabels() =>
        MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, QuickFind>(
            new(_workload.Compressed), new(_workload.VertexCount), new QuickFind(_workload.VertexCount));

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<(int A, int B, int Weight)> Reachability() =>
        MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, ReachabilityPartition>(
            new(_workload.Compressed), new(_workload.VertexCount), new ReachabilityPartition(_workload.VertexCount));
}
