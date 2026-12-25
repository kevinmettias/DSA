using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Experiments.Families.Traversal;

// The visit-guard strategies (program S; phase 5): the same depth-first reduce over a balanced binary tree entered
// once through the tree tier, which needs no visit set because a tree has unique ancestry, and once through the graph
// tier, which tracks every visited node. The experiment has no generic contract suite of its own; its harness tests
// hold the arms to one another, so both configurations are admitted to the benchmark alone.
/// <summary>The visit-guard family's configurations and their reduce tiers.</summary>
[Family(typeof(VisitGuardConfigurations.IVisitGuardTier<>), Benchmark = "VisitGuardBenchmarks")]
public static class VisitGuardConfigurations
{
    private const string NoLawSuite = "the visit-guard experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A reduce tier evaluated over a balanced binary tree.</summary>
    /// <typeparam name="TSelf">The tier type itself.</typeparam>
    public interface IVisitGuardTier<TSelf>
        where TSelf : struct, IVisitGuardTier<TSelf>
    {
        /// <summary>Counts the nodes the tree reaches through this tier.</summary>
        /// <param name="tier">The tier value.</param>
        /// <param name="root">The tree's root.</param>
        /// <returns>The number of nodes reached.</returns>
        static abstract int Count(TSelf tier, BinaryTreeNode<int> root);
    }

    /// <summary>The unguarded tree tier.</summary>
    /// <returns>The tier value.</returns>
    [Configuration("Unguarded", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static UnguardedTierStrategy Unguarded() => default;

    /// <summary>The tracked graph tier.</summary>
    /// <returns>The tier value.</returns>
    [Configuration("Tracked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static TrackedTierStrategy Tracked() => default;

    /// <summary>The unguarded tree tier's count.</summary>
    public readonly struct UnguardedTierStrategy : IVisitGuardTier<UnguardedTierStrategy>
    {
        /// <inheritdoc/>
        public static int Count(UnguardedTierStrategy tier, BinaryTreeNode<int> root) =>
            Reduce.Tree<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                DepthFirstReduceOrder<BinaryTreeNode<int>>, DistanceMapReduceAlgebra<BinaryTreeNode<int>>,
                Dictionary<BinaryTreeNode<int>, int>>(root).Count;
    }

    /// <summary>The tracked graph tier's count.</summary>
    public readonly struct TrackedTierStrategy : IVisitGuardTier<TrackedTierStrategy>
    {
        /// <inheritdoc/>
        public static int Count(TrackedTierStrategy tier, BinaryTreeNode<int> root) =>
            Reduce.Graph<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                DepthFirstReduceOrder<BinaryTreeNode<int>>, DistanceMapReduceAlgebra<BinaryTreeNode<int>>,
                Dictionary<BinaryTreeNode<int>, int>>(root).Count;
    }
}
