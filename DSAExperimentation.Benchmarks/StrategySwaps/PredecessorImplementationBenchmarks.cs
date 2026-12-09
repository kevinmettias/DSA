using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using Plain = DSAExperimentation.DataStructures.Graphs.WeightedSuccessorsAsSuccessors<int, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedSuccessors<int>, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedEdges<int>, int>;
using PlainChildren = DSAExperimentation.DataStructures.Graphs.EdgeTargets<int, int, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedEdges<int>>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The reverse-relation experiment (program S; ARCHITECTURE 21.10): bidirectional search between seeded pairs on one
// seeded undirected graph, its backward half over every implementation of IPredecessors - the reversal into one list
// per vertex (the baseline), the compressed runs, the symmetric relation's own successors, which build nothing, and the
// scan of every edge at each question. Building the reverse relation is in every row.
public class PredecessorImplementationBenchmarks
{
    private const int EdgesPerVertex = 2;
    private const int Pairs = 20;
    private const int PairSeed = 53;
    private const int Unreachable = -1;

    private FrontierGraphWorkload _workload = null!;
    private (int Source, int Target)[] _pairs = [];

    [Params(1_000, 4_000)]
    public int VertexCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = FrontierGraphWorkload.Build(VertexCount, EdgesPerVertex);
        var random = new Random(PairSeed);
        _pairs = [.. Enumerable.Range(0, Pairs).Select(_ => (random.Next(VertexCount), random.Next(VertexCount)))];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public long Reversed() =>
        DistanceTotal<ReversedSuccessors<int, Plain, PlainChildren, DenseRangeVertices>, ListChildren<int>>(new(Forward(), new DenseRangeVertices(VertexCount)));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long Compressed() => DistanceTotal<CompressedPredecessors, OffsetChildren>(CompressedPredecessors.Of<Plain, PlainChildren>(Forward(), VertexCount));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long Symmetric() => DistanceTotal<SuccessorsAsPredecessors<int, Plain, PlainChildren>, PlainChildren>(new(Forward()));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long Scanned() => DistanceTotal<ScannedPredecessors<Plain, PlainChildren>, ListChildren<int>>(new(Forward(), VertexCount));

    // Every pair's fewest edges, an unreachable target counting -1.
    private long DistanceTotal<TPredecessors, TParents>(TPredecessors predecessors)
        where TPredecessors : struct, IPredecessors<int, TParents>
        where TParents : struct, IChildren<int>
    {
        var (forward, total) = (Forward(), 0L);

        foreach (var (source, target) in _pairs)
        {
            total += BidirectionalDistance.Between<Plain, TPredecessors, int, PlainChildren, TParents>(forward, predecessors, source, target) ?? Unreachable;
        }

        return total;
    }

    // The graph's plain successors, built over the compressed runs.
    private Plain Forward() => new(new CompressedWeightedSuccessors<int>(_workload.Graph));
}
