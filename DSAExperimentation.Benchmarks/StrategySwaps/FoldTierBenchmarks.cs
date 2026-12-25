using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// What each fold tier's defence costs on a balanced tree, where recursion depth is O(log n): the
// README's claim that a fold "pays only for the defence its tier doesn't already rule out", made a
// number. TreeTier is the baseline because it pays for nothing; DagTier adds a memo per node and
// GraphTier adds an in-progress set on top. See SkewedFoldTierBenchmarks for the deep-chain case.
// Its arms are generated from FoldTierConfigurations (phase 5): one per configuration declared benchmarked, each Arm
// over the tier strategy, the declared baseline marked so; this class keeps the tree.
[ArmConfigurations(typeof(FoldTierConfigurations))]
public partial class FoldTierBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(10_000, 200_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Balanced(NodeCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TTier>(TTier configuration)
        where TTier : struct, FoldTierConfigurations.IFoldTier<TTier> =>
        TTier.Evaluate(configuration, _root);
}
