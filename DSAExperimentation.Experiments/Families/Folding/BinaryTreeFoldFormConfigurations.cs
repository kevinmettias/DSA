using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.Experiments.Families.Folding;

// The binary-tree fold-form strategies (program S; phase 5, P3.3-W1b): the height-and-size product fold run six
// ways over the same dedicated tree, the product algebra and its laws held constant and only the form changing. The
// hand-written recursion is the reference and the baseline; the five engine forms cover materialized projections,
// projected child views, incremental combination, a binary fold over the slots and a hand-fused product. The
// experiment has no generic contract suite of its own; its harness tests hold the forms to the reference, so its
// configurations are admitted to the benchmark alone.
/// <summary>The binary-tree fold-form family's configurations and their static fold entry points.</summary>
[Family(typeof(BinaryTreeFoldFormConfigurations.IBinaryTreeFoldFormStrategy<>), Benchmark = "BinaryTreeFoldFormBenchmarks")]
public static class BinaryTreeFoldFormConfigurations
{
    private const string NoLawSuite = "the fold-form experiment has no generic law suite; its harness tests hold every form to the reference";

    /// <summary>A binary-tree fold form.</summary>
    /// <typeparam name="TSelf">The form type itself.</typeparam>
    public interface IBinaryTreeFoldFormStrategy<TSelf>
        where TSelf : struct, IBinaryTreeFoldFormStrategy<TSelf>
    {
        /// <summary>Folds the tree's height and size through this form.</summary>
        /// <param name="strategy">The form value.</param>
        /// <param name="root">The tree's root.</param>
        /// <returns>The tree's height in vertices and its size.</returns>
        static abstract (int Height, int Size) Fold(TSelf strategy, BinaryTreeNode<int> root);
    }

    /// <summary>The hand-written recursion over the node's fields, the reference and baseline.</summary>
    /// <returns>The form value.</returns>
    [Configuration("HandWrittenRecursion", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static HandWrittenRecursionStrategy HandWrittenRecursion() => default;

    /// <summary>The materialized projections through TreeMetrics' ZipFoldAlgebra.</summary>
    /// <returns>The form value.</returns>
    [Configuration("MaterializedProjections", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static MaterializedProjectionsStrategy MaterializedProjections() => default;

    /// <summary>Projected child views read in place.</summary>
    /// <returns>The form value.</returns>
    [Configuration("ProjectedChildViews", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ProjectedChildViewsStrategy ProjectedChildViews() => default;

    /// <summary>Incremental combination over the children.</summary>
    /// <returns>The form value.</returns>
    [Configuration("IncrementalCombination", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static IncrementalCombinationStrategy IncrementalCombination() => default;

    /// <summary>The binary fold over the tree's slots.</summary>
    /// <returns>The form value.</returns>
    [Configuration("BinaryFoldOverSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static BinaryFoldOverSlotsStrategy BinaryFoldOverSlots() => default;

    /// <summary>The hand-fused height-and-size algebra.</summary>
    /// <returns>The form value.</returns>
    [Configuration("HandFusedProduct", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static HandFusedProductStrategy HandFusedProduct() => default;

    /// <summary>The hand-written recursion strategy.</summary>
    public readonly struct HandWrittenRecursionStrategy : IBinaryTreeFoldFormStrategy<HandWrittenRecursionStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Fold(HandWrittenRecursionStrategy strategy, BinaryTreeNode<int> root) =>
            BinaryTreeFoldForms.HandWritten(root);
    }

    /// <summary>The materialized projections strategy.</summary>
    public readonly struct MaterializedProjectionsStrategy : IBinaryTreeFoldFormStrategy<MaterializedProjectionsStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Fold(MaterializedProjectionsStrategy strategy, BinaryTreeNode<int> root) =>
            TreeMetrics.HeightAndSize<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>(root);
    }

    /// <summary>The projected child views strategy.</summary>
    public readonly struct ProjectedChildViewsStrategy : IBinaryTreeFoldFormStrategy<ProjectedChildViewsStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Fold(ProjectedChildViewsStrategy strategy, BinaryTreeNode<int> root) =>
            TreeFold.Fold<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                BinaryTreeFoldForms.ProjectedProductAlgebra<
                    BinaryTreeNode<int>, BinaryTreeFoldForms.HeightOverView<BinaryTreeNode<int>>, BinaryTreeFoldForms.SizeOverView<BinaryTreeNode<int>>>,
                (int Height, int Size)>(root);
    }

    /// <summary>The incremental combination strategy.</summary>
    public readonly struct IncrementalCombinationStrategy : IBinaryTreeFoldFormStrategy<IncrementalCombinationStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Fold(IncrementalCombinationStrategy strategy, BinaryTreeNode<int> root) =>
            TreeFold.Fold<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                BinaryTreeFoldForms.IncrementalProductAlgebra<
                    BinaryTreeNode<int>, BinaryTreeFoldForms.HeightIncrement<BinaryTreeNode<int>>, BinaryTreeFoldForms.SizeIncrement<BinaryTreeNode<int>>>,
                (int Height, int Size)>(root);
    }

    /// <summary>The binary fold over slots strategy.</summary>
    public readonly struct BinaryFoldOverSlotsStrategy : IBinaryTreeFoldFormStrategy<BinaryFoldOverSlotsStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Fold(BinaryFoldOverSlotsStrategy strategy, BinaryTreeNode<int> root) =>
            BinaryTreeFoldForms.BySlots<BinaryTreeFoldForms.HeightOfTwo, BinaryTreeFoldForms.SizeOfTwo>(root);
    }

    /// <summary>The hand-fused product strategy.</summary>
    public readonly struct HandFusedProductStrategy : IBinaryTreeFoldFormStrategy<HandFusedProductStrategy>
    {
        /// <inheritdoc/>
        public static (int Height, int Size) Fold(HandFusedProductStrategy strategy, BinaryTreeNode<int> root) =>
            TreeFold.Fold<
                BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
                BinaryTreeFoldForms.FusedHeightAndSizeAlgebra<BinaryTreeNode<int>>, (int Height, int Size)>(root);
    }
}
