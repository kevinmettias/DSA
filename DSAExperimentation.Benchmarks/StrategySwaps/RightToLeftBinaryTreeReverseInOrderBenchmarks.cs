using DSAExperimentation.Algorithms.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The right-to-left binary tree experiment's second reading (program S; ARCHITECTURE 21.10): reverse in-order,
// which reads each vertex's two slots, over the same arms as RightToLeftBinaryTreeRightSideBenchmarks and the
// same problem-minimal baseline. The slots are where the arms differ most: the positional arms find a slot by
// scanning the vertex's edges for its position, the bounded arm indexes its positions, the dedicated arm reads a
// field. Every structure is built in the setup, outside the timed region. Measurement is deferred; no cost is
// claimed here.
public class RightToLeftBinaryTreeReverseInOrderBenchmarks
{
    private RightToLeftBinaryTreeWorkload _workload = null!;

    private RightToLeftBinaryTree _dedicated;

    private BoundedTreeAsRightToLeftBinaryTree _bounded;

    private PositionalDagAsRightToLeftBinaryTree _dag;

    private PositionalGraphAsRightToLeftBinaryTree _graph;

    [Params(BinaryTreeShape.Balanced, BinaryTreeShape.Skewed)]
    public BinaryTreeShape Shape { get; set; }

    // Every walk here is iterative, so the skewed tree's depth costs no stack and the sizes can show scaling.
    [Params(1_000, 100_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = RightToLeftBinaryTreeWorkload.Build(Shape, NodeCount);
        (_dedicated, _bounded, _dag, _graph) = RightToLeftBinaryTreeArms.Build(_workload);
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<int> HandWrittenOverArrays() => ReverseInOrderOverArrays.Of(_workload.Left, _workload.Right, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Dedicated() =>
        RightToLeftBinaryTreeViews.ReverseInOrder<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>(_dedicated, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> BoundedTreeConfigured() =>
        RightToLeftBinaryTreeViews.ReverseInOrder<
            BoundedTreeAsRightToLeftBinaryTree, int, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>(_bounded, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> PositionalDagConfigured() =>
        RightToLeftBinaryTreeViews.ReverseInOrder<
            PositionalDagAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(_dag, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> PositionalGraphConfigured() =>
        RightToLeftBinaryTreeViews.ReverseInOrder<
            PositionalGraphAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(_graph, _workload.Root);
}
