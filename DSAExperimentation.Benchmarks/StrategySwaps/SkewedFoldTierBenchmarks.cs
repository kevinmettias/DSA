using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// FoldTierBenchmarks over a right-only chain instead of a balanced tree: recursion depth is now
// NodeCount, so every tier's per-call frame size shows up in the cost, not just its per-node
// bookkeeping. NodeCount stays well under a default thread stack's limit for the same reason
// SkewedTreeFoldBenchmarks' does - this measures the gap, not a StackOverflowException.
// Its arms are generated from FoldTierConfigurations (phase 5): one per configuration declared benchmarked, each Arm
// over the tier strategy, the declared baseline marked so; this class keeps the skewed tree.
[ArmConfigurations(typeof(FoldTierConfigurations))]
public partial class SkewedFoldTierBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(1_000, 3_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Skewed(NodeCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TTier>(TTier configuration)
        where TTier : struct, FoldTierConfigurations.IFoldTier<TTier> =>
        TTier.Evaluate(configuration, _root);
}
