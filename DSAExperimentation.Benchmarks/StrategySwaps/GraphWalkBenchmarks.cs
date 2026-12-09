using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The unweighted representations' walk alone (program S; ARCHITECTURE 21.10): GraphRepresentationBenchmarks' graph,
// each representation built once in setup and only the breadth-first walk through HopDistanceReadings timed, so a row
// reads what reaching a vertex's successors costs apart from what building the representation cost - the arrays per
// vertex (the baseline), the node graph, the compressed runs, the sorted edge list and the bit matrix.
public class GraphWalkBenchmarks
{
    private const int Seed = 5150;
    private const int Degree = 8;

    private AdjacencyArraySuccessors _arrays;
    private NodeSuccessors _nodes;
    private CompressedSuccessors _compressed;
    private SortedEdgeSuccessors _sortedEdges;
    private BitMatrixSuccessors _bitMatrix;

    [Params(1_000, 10_000)]
    public int Vertices { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        (int From, int To)[] edges = [.. Enumerable.Range(0, Vertices * Degree).Select(_ => (random.Next(Vertices), random.Next(Vertices))).Distinct()];
        _arrays = AdjacencyArraySuccessors.Of(Vertices, edges);
        _nodes = NodeSuccessors.Of(Vertices, edges);
        _compressed = CompressedSuccessors.Of(Vertices, edges);
        _sortedEdges = SortedEdgeSuccessors.Of(edges);
        _bitMatrix = BitMatrixSuccessors.Of(Vertices, edges);
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] ArraysPerVertex() => HopDistanceReadings.DistancesFrom<AdjacencyArraySuccessors, OffsetChildren>(_arrays, Vertices, 0);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Nodes() => HopDistanceReadings.DistancesFrom<NodeSuccessors, NeighborChildren>(_nodes, Vertices, 0);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Compressed() => HopDistanceReadings.DistancesFrom<CompressedSuccessors, OffsetChildren>(_compressed, Vertices, 0);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] SortedEdges() => HopDistanceReadings.DistancesFrom<SortedEdgeSuccessors, OffsetChildren>(_sortedEdges, Vertices, 0);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] BitMatrix() => HopDistanceReadings.DistancesFrom<BitMatrixSuccessors, BitRowChildren>(_bitMatrix, Vertices, 0);
}
