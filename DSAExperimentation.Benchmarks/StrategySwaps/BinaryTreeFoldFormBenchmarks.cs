using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// D10's specialization-frontier experiment (§21.2, P3.3-W1b): the height-and-size product fold run
// eight ways over the same dedicated tree, the product algebra and its laws held constant and only the
// form changing - today's materialized projections (TreeMetrics' ZipFoldAlgebra, two arrays per node),
// projected child views read in place, incremental combination, a binary fold over P2.4's slots that
// combines two child results directly, a hand-fused product algebra, and the general fold written out by a
// program, once for two places and once in full. The four span-based forms run
// on the one engine, TreeFold over BinaryTreeTopology; the binary form needs no span, so it is its own
// slot recursion. The hand-written recursion over the node's fields is the reference and the baseline.
// The tree is built in the setup, outside the timed region; the shapes and sizes are
// BinaryTreeRepresentationBenchmarks', so the two experiments' rows read against each other. The
// phase-3 measurement judges the rows; no cost is claimed here.
// Its arms are generated from BinaryTreeFoldFormConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the fold form, the declared baseline marked so; this class keeps the tree.
[ArmConfigurations(typeof(BinaryTreeFoldFormConfigurations))]
public partial class BinaryTreeFoldFormBenchmarks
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

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private (int Height, int Size) Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, BinaryTreeFoldFormConfigurations.IBinaryTreeFoldFormStrategy<TStrategy> =>
        TStrategy.Fold(configuration, _root);
}
