using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Folding;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Same fold, same algebra as BalancedTreeFoldBenchmarks, but over a degenerate
// right-only chain - the exact case TreeFold's own doc comment warns about
// ("safe to override TStrategy with IterativeFoldEvaluation only when TAlgebra is
// pure") and IterativeFoldEvaluation's doc comment names as its reason to exist:
// RecursiveFoldEvaluation's call stack grows with NodeCount here, not log(NodeCount).
// NodeCount is kept well under a default 1MB thread stack's limit deliberately -
// this demonstrates the cost gap, not a StackOverflowException (uncatchable, would
// crash the whole benchmark run).
// Its arms are generated from TreeFoldEvaluationConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the evaluation strategy, the declared baseline marked so; this class keeps the tree.
[ArmConfigurations(typeof(TreeFoldEvaluationConfigurations))]
public partial class SkewedTreeFoldBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(1_000, 3_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Skewed(NodeCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, IFoldEvaluationStrategy<BinaryTreeNode<int>> =>
        Fold(configuration);

    private int Fold<TStrategy>(TStrategy _)
        where TStrategy : struct, IFoldEvaluationStrategy<BinaryTreeNode<int>> =>
        TreeFoldBenchmarkFixtures.Fold<TStrategy>(_root);
}
