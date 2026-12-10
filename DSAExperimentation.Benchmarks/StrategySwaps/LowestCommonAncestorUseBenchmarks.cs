using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Ancestry;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The ancestor queries alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// LowestCommonAncestorBenchmarks' trees and pairs, every implementation of ILowestCommonAncestors prepared from the
// tour once in setup and only AncestryReadings timed, so a row reads what answering one pair per node costs apart from
// what preparing the structure cost - the tour hard-wired to its segment tree (the baseline), the tour over the
// recursive segment tree, the sparse table and the bottom-up segment tree, the jump pointers and the climb. The
// reading's own pass over the tour for the depths is in every row alike. The build-and-use class less this one is each
// structure's preparation, which that class's ratios, at one pair per node, do not separate from its queries.
public class LowestCommonAncestorUseBenchmarks
{
    private AncestryWorkload _workload = null!;
    private PreOrderLowestCommonAncestor _hardWired = null!;
    private TourAncestors<SegmentTree<int, Minimum<int>>> _overRecursiveSegmentTree = null!;
    private TourAncestors<SparseTable<int, Minimum<int>>> _overSparseTable = null!;
    private TourAncestors<BottomUpSegmentTree<int, Minimum<int>>> _overBottomUpSegmentTree = null!;
    private JumpPointerAncestors _jumpPointers = null!;
    private ClimbingAncestors _climbing = null!;

    [Params(RootedTreeShape.Random, RootedTreeShape.Chain)]
    public RootedTreeShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Nodes { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = AncestryWorkload.Build(Shape, Nodes);
        var tour = _workload.Tour;
        _hardWired = new(tour);
        _overRecursiveSegmentTree = new(tour, positions => new(positions));
        _overSparseTable = new(tour, positions => new(positions));
        _overBottomUpSegmentTree = new(tour, positions => new(positions));
        _jumpPointers = new(tour);
        _climbing = new(tour);
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] PreOrderSegmentTree() => AncestryReadings.DistancesOf(_hardWired, _workload.Tour, _workload.Pairs);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TourOverRecursiveSegmentTree() => AncestryReadings.DistancesOf(_overRecursiveSegmentTree, _workload.Tour, _workload.Pairs);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TourOverSparseTable() => AncestryReadings.DistancesOf(_overSparseTable, _workload.Tour, _workload.Pairs);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TourOverBottomUpSegmentTree() => AncestryReadings.DistancesOf(_overBottomUpSegmentTree, _workload.Tour, _workload.Pairs);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] JumpPointers() => AncestryReadings.DistancesOf(_jumpPointers, _workload.Tour, _workload.Pairs);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Climbing() => AncestryReadings.DistancesOf(_climbing, _workload.Tour, _workload.Pairs);
}
