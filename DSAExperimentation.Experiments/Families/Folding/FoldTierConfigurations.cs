using DSAExperimentation.Algorithms.Graphs.Dags.Folding;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Metrics;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Folding;

// The fold-tier strategies (program S; phase 5): the same pure size fold over a binary tree entered through the tree,
// DAG and graph tiers, so the row is the defence each tier pays for - none, a memo, or a memo and an in-progress set.
// The experiment has no generic contract suite; its harness tests hold the arms to one another, so its configurations
// are admitted to FoldTierBenchmarks and its skewed SecondBenchmark, SkewedFoldTierBenchmarks, alone.
/// <summary>The fold-tier family's configurations and their static fold entry points.</summary>
[Family(typeof(FoldTierConfigurations.IFoldTier<>), Benchmark = "FoldTierBenchmarks", SecondBenchmark = "SkewedFoldTierBenchmarks")]
public static class FoldTierConfigurations
{
    private const string NoLawSuite = "the fold-tier experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A fold tier evaluated over a binary tree.</summary>
    /// <typeparam name="TSelf">The tier type itself.</typeparam>
    public interface IFoldTier<TSelf>
        where TSelf : struct, IFoldTier<TSelf>
    {
        /// <summary>Folds the tree's size through this tier.</summary>
        /// <param name="tier">The tier value.</param>
        /// <param name="root">The tree's root.</param>
        /// <returns>The tree's node count.</returns>
        static abstract int Evaluate(TSelf tier, BinaryTreeNode<int> root);
    }

    /// <summary>The tree tier: no cycle or shared-descendant defence.</summary>
    /// <returns>The tier value.</returns>
    [Configuration("TreeTier", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static TreeTierStrategy TreeTier() => default;

    /// <summary>The DAG tier: a memo per visited node.</summary>
    /// <returns>The tier value.</returns>
    [Configuration("DagTier", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static DagTierStrategy DagTier() => default;

    /// <summary>The graph tier: a memo and an in-progress set.</summary>
    /// <returns>The tier value.</returns>
    [Configuration("GraphTier", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static GraphTierStrategy GraphTier() => default;

    /// <summary>The tree-tier strategy.</summary>
    public readonly struct TreeTierStrategy : IFoldTier<TreeTierStrategy>
    {
        /// <inheritdoc/>
        public static int Evaluate(TreeTierStrategy tier, BinaryTreeNode<int> root) =>
            TreeFold.Fold<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                SizeAlgebra<BinaryTreeNode<int>>, int>(root);
    }

    /// <summary>The DAG-tier strategy.</summary>
    public readonly struct DagTierStrategy : IFoldTier<DagTierStrategy>
    {
        /// <inheritdoc/>
        public static int Evaluate(DagTierStrategy tier, BinaryTreeNode<int> root) =>
            DagFold.Fold<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                SizeAlgebra<BinaryTreeNode<int>>, int>(root);
    }

    /// <summary>The graph-tier strategy.</summary>
    public readonly struct GraphTierStrategy : IFoldTier<GraphTierStrategy>
    {
        /// <inheritdoc/>
        public static int Evaluate(GraphTierStrategy tier, BinaryTreeNode<int> root)
        {
            CheckedFold.TryFold<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                SizeAlgebra<BinaryTreeNode<int>>, int>(root, out var size);

            return size;
        }
    }
}
