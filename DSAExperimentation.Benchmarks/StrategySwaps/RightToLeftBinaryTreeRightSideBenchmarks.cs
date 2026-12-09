using DSAExperimentation.Algorithms.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The right-to-left binary tree experiment's first reading (program S; ARCHITECTURE 21.10): the right side view,
// which reads each vertex's children view, over one tree held by every arm of IRightToLeftBinaryTree - the
// positional graph and the positional DAG configured as one, the binary bounded tree with its order bound, the
// slot-tree configuration over the arena form and over linked nodes, and the dedicated tree - and, as the baseline, the problem-minimal walk over two arrays. The consumer and its walk
// are held constant; only the representation and the machinery around it change: the positional arms reverse a
// compressed edge run, the bounded arm reverses two positions, the dedicated arm reads two fields. Every structure
// is built in the setup, outside the timed region; construction is RightToLeftBinaryTreeConstructionBenchmarks'.
// The slot-tree arms read through the binary-tree-general configuration over the arena form and over linked
// nodes; the linked arm's row includes reading its answer's nodes back as labels (LinkedNodeLabels).
// Measurement is deferred; no cost is claimed here.
public class RightToLeftBinaryTreeRightSideBenchmarks
{
    private RightToLeftBinaryTreeWorkload _workload = null!;

    private RightToLeftBinaryTree _dedicated;

    private BoundedTreeAsRightToLeftBinaryTree _bounded;

    private PositionalDagAsRightToLeftBinaryTree _dag;

    private PositionalGraphAsRightToLeftBinaryTree _graph;

    private SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>> _overForm;

    private BinaryTreeNode<int> _linkedRoot = null!;

    [Params(BinaryTreeShape.Balanced, BinaryTreeShape.Skewed)]
    public BinaryTreeShape Shape { get; set; }

    // Every walk here is iterative, so the skewed tree's depth costs no stack and the sizes can show scaling.
    [Params(1_000, 100_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = RightToLeftBinaryTreeWorkload.Build(Shape, NodeCount);
        (_dedicated, _bounded, _dag, _graph, _overForm, _linkedRoot) = RightToLeftBinaryTreeArms.Build(_workload);
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<int> HandWrittenOverArrays() => RightSideOverArrays.Of(_workload.Left, _workload.Right, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Dedicated() =>
        RightToLeftBinaryTreeViews.RightSide<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>(_dedicated, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> BoundedTreeConfigured() =>
        RightToLeftBinaryTreeViews.RightSide<
            BoundedTreeAsRightToLeftBinaryTree, int, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>(_bounded, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> PositionalDagConfigured() =>
        RightToLeftBinaryTreeViews.RightSide<
            PositionalDagAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(_dag, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> PositionalGraphConfigured() =>
        RightToLeftBinaryTreeViews.RightSide<
            PositionalGraphAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(_graph, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> SlotTreeOverForm() =>
        RightToLeftBinaryTreeViews.RightSide<
            SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>, int,
            ReversedChildren<int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>, BinaryTreeFormSlots<int>>(_overForm, _workload.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> SlotTreeOverLinkedNodes() =>
        LinkedNodeLabels.Of(RightToLeftBinaryTreeViews.RightSide<
            SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>, BinaryTreeNode<int>,
            ReversedChildren<BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>, BinaryTreeSlots<int>>(default, _linkedRoot));
}
