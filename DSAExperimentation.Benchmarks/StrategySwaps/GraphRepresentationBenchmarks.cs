using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The unweighted graph's representation measured under one walk (program S; ARCHITECTURE 21.10): one seeded simple
// directed graph, eight edges a vertex, built into each representation and walked breadth-first from vertex zero
// through HopDistanceReadings - the arrays per vertex (the baseline), the node graph, the compressed runs, the sorted
// edge list and the bit matrix. Each row builds its representation inside the timed call, so the memory column reads
// each representation's footprint; the bit matrix holds V squared bits, which bounds the sizes.
public class GraphRepresentationBenchmarks
{
    private const int Seed = 5150;
    private const int Degree = 8;

    private (int From, int To)[] _edges = [];

    [Params(1_000, 10_000)]
    public int Vertices { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _edges = [.. Enumerable.Range(0, Vertices * Degree).Select(_ => (random.Next(Vertices), random.Next(Vertices))).Distinct()];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] ArraysPerVertex()
    {
        var graph = AdjacencyArraySuccessors.Of(Vertices, _edges);

        return HopDistanceReadings.DistancesFrom<AdjacencyArraySuccessors, OffsetChildren>(graph, Vertices, 0);
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Nodes()
    {
        var graph = NodeSuccessors.Of(Vertices, _edges);

        return HopDistanceReadings.DistancesFrom<NodeSuccessors, NeighborChildren>(graph, Vertices, 0);
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Compressed()
    {
        var graph = CompressedSuccessors.Of(Vertices, _edges);

        return HopDistanceReadings.DistancesFrom<CompressedSuccessors, OffsetChildren>(graph, Vertices, 0);
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SortedEdges()
    {
        var graph = SortedEdgeSuccessors.Of(_edges);

        return HopDistanceReadings.DistancesFrom<SortedEdgeSuccessors, OffsetChildren>(graph, Vertices, 0);
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] BitMatrix()
    {
        var graph = BitMatrixSuccessors.Of(Vertices, _edges);

        return HopDistanceReadings.DistancesFrom<BitMatrixSuccessors, BitRowChildren>(graph, Vertices, 0);
    }
}
