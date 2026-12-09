using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The decrease-key frontier experiment (program S; ARCHITECTURE 21.10): Dijkstra by decrease-key over one seeded
// graph, sparse and dense, with every dense-key implementation of IIndexedPriorityQueue as its frontier - the binary
// IndexedHeap (the baseline), the general tree heap over the binary shape, so the injection's cost is a row of its
// own, and over 4-ary and 16-ary shapes, and the scanned queue, the textbook O(V^2) frontier. The graph and the
// algorithm are fixed; only the frontier changes.
public class DecreaseKeyFrontierBenchmarks
{
    private const int VertexCount = 2_000;
    private const int FourAry = 4;
    private const int SixteenAry = 16;

    private FrontierGraphWorkload _workload = null!;

    [Params(4, 256)]
    public int EdgesPerVertex { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = FrontierGraphWorkload.Build(VertexCount, EdgesPerVertex);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public long BinaryIndexedHeap() => DistanceTotal(new IndexedHeap<int, MinHeapOrder<int>>(VertexCount));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long TreeHeapBinary() => DistanceTotal(new IndexedTreeHeap<int, MinHeapOrder<int>, BinaryHeapIndex>(VertexCount, default));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long TreeHeapFourAry() => DistanceTotal(new IndexedTreeHeap<int, MinHeapOrder<int>, DaryHeapIndex>(VertexCount, new(FourAry)));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long TreeHeapSixteenAry() => DistanceTotal(new IndexedTreeHeap<int, MinHeapOrder<int>, DaryHeapIndex>(VertexCount, new(SixteenAry)));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long Scan() => DistanceTotal(new ScanIndexedQueue<int, MinHeapOrder<int>>(VertexCount));

    // Dijkstra from vertex 0 with the given frontier, every reached vertex's distance summed.
    private long DistanceTotal<TFrontier>(TFrontier frontier)
        where TFrontier : class, IIndexedPriorityQueue<int, int, MinHeapOrder<int>>
    {
        var distances = ShortestPath.DijkstraByDecreaseKey<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, TFrontier>(
            new(_workload.Graph), new(VertexCount), 0, frontier);
        var total = 0L;

        for (var vertex = 0; vertex < VertexCount; vertex++)
        {
            if (distances.TryGetValue(vertex, out var distance))
            {
                total += distance;
            }
        }

        return total;
    }
}
