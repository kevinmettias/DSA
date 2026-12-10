using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using Plain = DSAExperimentation.DataStructures.Graphs.WeightedSuccessorsAsSuccessors<int, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedSuccessors<int>, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedEdges<int>, int>;
using PlainChildren = DSAExperimentation.DataStructures.Graphs.EdgeTargets<int, int, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedEdges<int>>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The reverse relation's use alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// PredecessorImplementationBenchmarks' graph and pairs, the forward successors and each reverse relation built once in
// setup and only the bidirectional searches timed, so a row reads what walking a relation backwards costs apart from
// what building it cost - the reversed lists (the baseline), the compressed runs, the symmetric reading and the scan.
// The record's "the cost of a reverse relation is the cost of building one" is the build-and-use class less this one.
public class PredecessorUseBenchmarks
{
    private const int EdgesPerVertex = 2;
    private const int Pairs = 20;
    private const int PairSeed = 53;
    private const int Unreachable = -1;

    private (int Source, int Target)[] _pairs = [];
    private Plain _forward;
    private ReversedSuccessors<int, Plain, PlainChildren, DenseRangeVertices> _reversed;
    private CompressedPredecessors _compressed;
    private SuccessorsAsPredecessors<int, Plain, PlainChildren> _symmetric;
    private ScannedPredecessors<Plain, PlainChildren> _scanned;

    [Params(1_000, 4_000)]
    public int VertexCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(PairSeed);
        _pairs = [.. Enumerable.Range(0, Pairs).Select(_ => (random.Next(VertexCount), random.Next(VertexCount)))];
        BuildRelations();
    }

    // The forward successors over the workload's graph, and each reverse relation built from them ahead of the timing.
    private void BuildRelations()
    {
        var workload = FrontierGraphWorkload.Build(VertexCount, EdgesPerVertex);
        var successors = new CompressedWeightedSuccessors<int>(workload.Graph);
        _forward = new(successors);
        _reversed = new(_forward, new DenseRangeVertices(VertexCount));
        _compressed = CompressedPredecessors.Of<Plain, PlainChildren>(_forward, VertexCount);
        _symmetric = new(_forward);
        _scanned = new(_forward, VertexCount);
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public long Reversed() => DistanceTotal<ReversedSuccessors<int, Plain, PlainChildren, DenseRangeVertices>, ListChildren<int>>(_reversed);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long Compressed() => DistanceTotal<CompressedPredecessors, OffsetChildren>(_compressed);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long Symmetric() => DistanceTotal<SuccessorsAsPredecessors<int, Plain, PlainChildren>, PlainChildren>(_symmetric);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long Scanned() => DistanceTotal<ScannedPredecessors<Plain, PlainChildren>, ListChildren<int>>(_scanned);

    // Every pair's fewest edges, an unreachable target counting -1.
    private long DistanceTotal<TPredecessors, TParents>(TPredecessors predecessors)
        where TPredecessors : struct, IPredecessors<int, TParents>
        where TParents : struct, IChildren<int>
    {
        var total = 0L;

        foreach (var (source, target) in _pairs)
        {
            total += BidirectionalDistance.Between<Plain, TPredecessors, int, PlainChildren, TParents>(_forward, predecessors, source, target) ?? Unreachable;
        }

        return total;
    }
}
