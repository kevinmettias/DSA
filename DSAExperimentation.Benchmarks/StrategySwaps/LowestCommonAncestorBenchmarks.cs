using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Ancestry;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The lowest-common-ancestor experiment (program S; ARCHITECTURE 21.10): one seeded list of node pairs, one per node,
// measured through AncestryReadings over every implementation of ILowestCommonAncestors - the tour hard-wired to its
// segment tree (the baseline, PreOrderLowestCommonAncestor), the tour's range minimum in that same recursive segment
// tree injected - which isolates the hard-wiring from the component - and in a sparse table and a bottom-up segment
// tree, the jump pointers, and the climb - over a shallow random tree and a chain. The tour is laid
// out in setup; each row prepares its structure from it inside the timed call. The climb costs a chain's depth a pair,
// which bounds the sizes.
public class LowestCommonAncestorBenchmarks
{
    private const int Seed = 1483;

    private PreOrderTour _tour = null!;
    private (int First, int Second)[] _pairs = [];

    [Params(RootedTreeShape.Random, RootedTreeShape.Chain)]
    public RootedTreeShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Nodes { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        int[] parents = [-1, .. Enumerable.Range(1, Nodes - 1).Select(node => ParentOf(node, random))];
        var nodes = ParentArrayTree.Build(parents);
        _tour = PreOrderTour.Build(nodes[0], nodes.Length);
        _pairs = [.. Enumerable.Range(0, Nodes).Select(_ => (random.Next(Nodes), random.Next(Nodes)))];
    }

    // A node's parent: the node before it on a chain, a uniformly drawn earlier node otherwise.
    private int ParentOf(int node, Random random)
    {
        if (Shape == RootedTreeShape.Chain)
        {
            return node - 1;
        }

        return random.Next(node);
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] PreOrderSegmentTree() => AncestryReadings.DistancesOf(new PreOrderLowestCommonAncestor(_tour), _tour, _pairs);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TourOverRecursiveSegmentTree() =>
        AncestryReadings.DistancesOf(new TourAncestors<SegmentTree<int, Minimum<int>>>(_tour, positions => new(positions)), _tour, _pairs);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TourOverSparseTable() =>
        AncestryReadings.DistancesOf(new TourAncestors<SparseTable<int, Minimum<int>>>(_tour, positions => new(positions)), _tour, _pairs);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TourOverBottomUpSegmentTree() =>
        AncestryReadings.DistancesOf(new TourAncestors<BottomUpSegmentTree<int, Minimum<int>>>(_tour, positions => new(positions)), _tour, _pairs);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] JumpPointers() => AncestryReadings.DistancesOf(new JumpPointerAncestors(_tour), _tour, _pairs);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Climbing() => AncestryReadings.DistancesOf(new ClimbingAncestors(_tour), _tour, _pairs);
}
