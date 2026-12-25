using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;

namespace DSAExperimentation.Experiments.Families.Folding;

// The tree-fold evaluation strategies (program S; phase 5): recursive and iterative evaluation of a pure fold, run on
// a balanced tree by BalancedTreeFoldBenchmarks and on a skewed chain by SkewedTreeFoldBenchmarks. The experiment has
// no generic contract suite of its own; its harness tests hold the arms to one another, so both configurations are
// admitted to the two benchmarks alone.
/// <summary>The tree-fold evaluation family's configurations.</summary>
[Family(typeof(IFoldEvaluationStrategy<BinaryTreeNode<int>>), Benchmark = "BalancedTreeFoldBenchmarks", SecondBenchmark = "SkewedTreeFoldBenchmarks")]
public static class TreeFoldEvaluationConfigurations
{
    private const string NoLawSuite = "the fold-evaluation experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>The recursive fold evaluation.</summary>
    /// <returns>The evaluation strategy.</returns>
    [Configuration("Recursive", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static RecursiveFoldEvaluation<BinaryTreeNode<int>> Recursive() => default;

    /// <summary>The iterative fold evaluation.</summary>
    /// <returns>The evaluation strategy.</returns>
    [Configuration("Iterative", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static IterativeFoldEvaluation<BinaryTreeNode<int>> Iterative() => default;
}
