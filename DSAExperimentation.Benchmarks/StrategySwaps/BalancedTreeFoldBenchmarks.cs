using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Metrics;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Folding;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Compares this repo's own IFoldEvaluationStrategy implementations
// (RecursiveFoldEvaluation vs IterativeFoldEvaluation) on a balanced tree, where
// recursion depth is only O(log n) - the easy case, where the two should perform
// comparably. See SkewedTreeFoldBenchmarks for the case IterativeFoldEvaluation's
// own doc comment names as its reason to exist. Same result either way: SizeAlgebra
// is pure, per IFoldAlgebra's purity caveat.
// Its arms are generated from TreeFoldEvaluationConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the evaluation strategy, the declared baseline marked so; this class keeps the tree.
[ArmConfigurations(typeof(TreeFoldEvaluationConfigurations))]
public partial class BalancedTreeFoldBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(10_000, 200_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Balanced(NodeCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, IFoldEvaluationStrategy<BinaryTreeNode<int>> =>
        Fold(configuration);

    private int Fold<TStrategy>(TStrategy _)
        where TStrategy : struct, IFoldEvaluationStrategy<BinaryTreeNode<int>> =>
        TreeFoldBenchmarkFixtures.Fold<TStrategy>(_root);
}
