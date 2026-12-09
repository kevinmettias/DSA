using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// What each arm of the right-to-left binary tree experiment pays to exist (program S; ARCHITECTURE 21.10), timed
// apart from the readings because the arms differ most in what they check when they are built: the dedicated tree
// copies two arrays and checks the shape - ranges, single parents, one root, reachability; the bounded tree does
// the same over its positions; the positional graph sorts its edges into runs, then checks positions and the full
// shape; the positional DAG sorts the same runs and proves acyclicity with the library's topological sort, so its
// configuration skips the reachability walk - the check moved upstream rather than disappearing; the slot-tree
// arms pay for the arena form's own validation - the configuration over it is a struct holding the form, which
// costs nothing more - and the linked arm then for one node per vertex. Every arm starts
// from its own input form, made while the workload is built, and answers the root its check found. The dedicated
// tree is the baseline. Measurement is deferred; no cost is claimed here.
public class RightToLeftBinaryTreeConstructionBenchmarks
{
    private RightToLeftBinaryTreeWorkload _workload = null!;

    [Params(BinaryTreeShape.Balanced, BinaryTreeShape.Skewed)]
    public BinaryTreeShape Shape { get; set; }

    [Params(1_000, 100_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = RightToLeftBinaryTreeWorkload.Build(Shape, NodeCount);

    [BenchmarkScope(BenchmarkScope.Preparation)]
    [Benchmark(Baseline = true)]
    public int Dedicated() => new RightToLeftBinaryTree(_workload.Left, _workload.Right).Root;

    [BenchmarkScope(BenchmarkScope.Preparation)]
    [Benchmark]
    public int BoundedTree() => new BoundedTree<BinaryArity>(_workload.Positions).Root;

    [BenchmarkScope(BenchmarkScope.Preparation)]
    [Benchmark]
    public int PositionalDagConfigured()
    {
        var dag = new PositionalDag(new PositionalGraph(_workload.VertexCount, _workload.Edges));

        return new PositionalDagAsRightToLeftBinaryTree(dag).Root;
    }

    [BenchmarkScope(BenchmarkScope.Preparation)]
    [Benchmark]
    public int PositionalGraphConfigured()
    {
        var graph = new PositionalGraph(_workload.VertexCount, _workload.Edges);

        return new PositionalGraphAsRightToLeftBinaryTree(graph).Root;
    }

    [BenchmarkScope(BenchmarkScope.Preparation)]
    [Benchmark]
    public int SlotTreeOverForm() => new BinaryTreeForm<int>(_workload.Values, _workload.Left, _workload.Right).Root;

    [BenchmarkScope(BenchmarkScope.Preparation)]
    [Benchmark]
    public int SlotTreeOverLinkedNodes() => new BinaryTreeForm<int>(_workload.Values, _workload.Left, _workload.Right).ToBinaryTreeNode().Value;
}
