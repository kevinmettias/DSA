using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Metrics;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// D10's specialization-frontier experiment (§21.2, P3.3-W1b): the height-and-size product fold run
// five ways over the same dedicated tree, the product algebra and its laws held constant and only the
// form changing - today's materialized projections (TreeMetrics' ZipFoldAlgebra, two arrays per node),
// projected child views read in place, incremental combination, a binary fold over P2.4's slots that
// combines two child results directly, and a hand-fused product algebra. The four span-based forms run
// on the one engine, TreeFold over BinaryTreeTopology; the binary form needs no span, so it is its own
// slot recursion. The hand-written recursion over the node's fields is the reference and the baseline.
// The tree is built in the setup, outside the timed region; the shapes and sizes are
// BinaryTreeRepresentationBenchmarks', so the two experiments' rows read against each other. The
// phase-3 measurement judges the rows; no cost is claimed here.
public class BinaryTreeFoldFormBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(BinaryTreeShape.Balanced, BinaryTreeShape.Skewed)]
    public BinaryTreeShape Shape { get; set; }

    // As in BinaryTreeRepresentationBenchmarks: every form recurses once per level, so the skewed
    // tree's depth stays a third of the depth that overflowed a test thread.
    [Params(500, 1_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTreeRepresentationForms.Build(Shape, NodeCount).ToBinaryTreeNode();

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public (int Height, int Size) HandWrittenRecursion() => BinaryTreeFoldForms.HandWritten(_root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) MaterializedProjections() =>
        TreeMetrics.HeightAndSize<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>(_root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) ProjectedChildViews() =>
        TreeFold.Fold<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            BinaryTreeFoldForms.ProjectedProductAlgebra<
                BinaryTreeNode<int>, BinaryTreeFoldForms.HeightOverView<BinaryTreeNode<int>>, BinaryTreeFoldForms.SizeOverView<BinaryTreeNode<int>>>,
            (int Height, int Size)>(_root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) IncrementalCombination() =>
        TreeFold.Fold<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            BinaryTreeFoldForms.IncrementalProductAlgebra<
                BinaryTreeNode<int>, BinaryTreeFoldForms.HeightIncrement<BinaryTreeNode<int>>, BinaryTreeFoldForms.SizeIncrement<BinaryTreeNode<int>>>,
            (int Height, int Size)>(_root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) BinaryFoldOverSlots() =>
        BinaryTreeFoldForms.BySlots<BinaryTreeFoldForms.HeightOfTwo, BinaryTreeFoldForms.SizeOfTwo>(_root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) HandFusedProduct() =>
        TreeFold.Fold<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            BinaryTreeFoldForms.FusedHeightAndSizeAlgebra<BinaryTreeNode<int>>, (int Height, int Size)>(_root);
}
