using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Phase 3's controlled substitution (§21.2, §21.6, P3.3-W1a): one binary tree, read once into a
// BinaryTreeForm, derived four ways - the form as a general graph, as a DAG and as an n-ary tree
// through P3.1-W2's three witnesses, and the dedicated BinaryTreeNode tree the form builds - and run
// under every algorithm tier each derivation declares, one arm per compatible cell of ARCHITECTURE
// §13.7's matrix. Within a tier the algorithm, its algebra and the answer are held constant and only
// the representation changes; every arm answers the tree's height in vertices and its size, the
// TreeMetrics convention, so the arms are held to one value. The form and the dedicated tree are built
// in the setup, outside the timed region.
//
// The graph tier is a depth-first reduce whose guard the representation picks: the forms carry
// BinaryTreeFormVertices, so P2.3's dense guard over an array; the dedicated tree has no dense
// universe, so P2.2's tracked guard over a hash set. GraphTierOverTreeFormTrackedGuard adds the same
// tracked-guard policy over the tree form, so guard storage is a one-factor comparison against
// GraphTierOverTreeForm and representation is one against GraphTierOverDedicatedTree. The DAG tier is DagFold with TreeMetrics' own
// height-and-size algebra, the tree tier TreeMetrics itself, the binary tier Reduce.Binary's in-order.
// The dedicated tree's tree-tier arm is the baseline. The phase-3 measurement judges the rows; no
// cost is claimed here.
// Its arms are generated from BinaryTreeRepresentationConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the matrix cell, the declared baseline marked so; this class keeps the tree.
[ArmConfigurations(typeof(BinaryTreeRepresentationConfigurations))]
public partial class BinaryTreeRepresentationBenchmarks
{
    private BinaryTreeForm<int> _form = null!;

    private BinaryTreeNode<int> _dedicated = null!;

    [Params(BinaryTreeShape.Balanced, BinaryTreeShape.Skewed)]
    public BinaryTreeShape Shape { get; set; }

    // The skewed tree is as deep as it is large, and the recursive folds and the in-order walk take one
    // frame per level - larger frames than SkewedFoldTierBenchmarks' static topology, since the slot views
    // ride in each one: 3,000 levels overflowed a test thread in DagFold, so the deepest size here is a
    // third of that.
    [Params(500, 1_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _form = BinaryTreeRepresentationForms.Build(Shape, NodeCount);
        _dedicated = _form.ToBinaryTreeNode();
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private (int Height, int Size) Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, BinaryTreeRepresentationConfigurations.IBinaryTreeRepresentationStrategy<TStrategy> =>
        TStrategy.Measure(configuration, _form, _dedicated);
}
