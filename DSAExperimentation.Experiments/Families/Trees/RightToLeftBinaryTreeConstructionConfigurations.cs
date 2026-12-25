using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;
using DSAExperimentation.Relations.Graphs.Acyclic.Positional;
using DSAExperimentation.Relations.Graphs.Positional;

namespace DSAExperimentation.Experiments.Families.Trees;

// The right-to-left binary tree construction experiment (program S; phase 5): what each representation pays to exist,
// timed apart from its readings - the dedicated tree, the bounded tree over positions, the positional graph and DAG
// configured as one, and the slot-tree configuration over the arena form and linked nodes. The experiment has no
// generic contract suite of its own; its harness tests hold the arms to one another, so its configurations are
// admitted to the benchmark alone.
/// <summary>The right-to-left binary tree construction family's configurations and their build strategies.</summary>
[Family(typeof(RightToLeftBinaryTreeConstructionConfigurations.IBuildStrategy<>), Benchmark = "RightToLeftBinaryTreeConstructionBenchmarks")]
public static class RightToLeftBinaryTreeConstructionConfigurations
{
    private const string NoLawSuite = "the right-to-left binary tree construction experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A right-to-left binary tree construction strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IBuildStrategy<TSelf>
        where TSelf : struct, IBuildStrategy<TSelf>
    {
        /// <summary>Builds the representation and answers its root.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="left">Each vertex's left child, -1 where absent.</param>
        /// <param name="right">Each vertex's right child, -1 where absent.</param>
        /// <param name="positions">Each vertex's left then right position, -1 where absent.</param>
        /// <param name="values">Each vertex's label.</param>
        /// <param name="vertexCount">How many vertices the tree has.</param>
        /// <param name="edges">The position-labelled edges.</param>
        /// <returns>The built representation's root.</returns>
        static abstract int Root(
            TSelf strategy,
            int[] left,
            int[] right,
            int[] positions,
            int[] values,
            int vertexCount,
            (int From, int To, int Position)[] edges);
    }

    /// <summary>The dedicated tree, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Dedicated", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static DedicatedStrategy Dedicated() => default;

    /// <summary>The bounded tree over positions.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("BoundedTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static BoundedTreeStrategy BoundedTree() => default;

    /// <summary>The positional DAG configured as one.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("PositionalDagConfigured", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PositionalDagConfiguredStrategy PositionalDagConfigured() => default;

    /// <summary>The positional graph configured as one.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("PositionalGraphConfigured", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PositionalGraphConfiguredStrategy PositionalGraphConfigured() => default;

    /// <summary>The slot-tree configuration over the arena form.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("SlotTreeOverForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static SlotTreeOverFormStrategy SlotTreeOverForm() => default;

    /// <summary>The slot-tree configuration over linked nodes.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("SlotTreeOverLinkedNodes", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static SlotTreeOverLinkedNodesStrategy SlotTreeOverLinkedNodes() => default;

    /// <summary>The dedicated tree strategy.</summary>
    public readonly struct DedicatedStrategy : IBuildStrategy<DedicatedStrategy>
    {
        /// <inheritdoc/>
        public static int Root(
            DedicatedStrategy strategy,
            int[] left,
            int[] right,
            int[] positions,
            int[] values,
            int vertexCount,
            (int From, int To, int Position)[] edges) =>
            new RightToLeftBinaryTree(left, right).Root;
    }

    /// <summary>The bounded tree strategy.</summary>
    public readonly struct BoundedTreeStrategy : IBuildStrategy<BoundedTreeStrategy>
    {
        /// <inheritdoc/>
        public static int Root(
            BoundedTreeStrategy strategy,
            int[] left,
            int[] right,
            int[] positions,
            int[] values,
            int vertexCount,
            (int From, int To, int Position)[] edges) =>
            new BoundedTree<BinaryArity>(positions).Root;
    }

    /// <summary>The positional DAG strategy.</summary>
    public readonly struct PositionalDagConfiguredStrategy : IBuildStrategy<PositionalDagConfiguredStrategy>
    {
        /// <inheritdoc/>
        public static int Root(
            PositionalDagConfiguredStrategy strategy,
            int[] left,
            int[] right,
            int[] positions,
            int[] values,
            int vertexCount,
            (int From, int To, int Position)[] edges) =>
            new PositionalDagAsRightToLeftBinaryTree(new PositionalDag(new PositionalGraph(vertexCount, edges))).Root;
    }

    /// <summary>The positional graph strategy.</summary>
    public readonly struct PositionalGraphConfiguredStrategy : IBuildStrategy<PositionalGraphConfiguredStrategy>
    {
        /// <inheritdoc/>
        public static int Root(
            PositionalGraphConfiguredStrategy strategy,
            int[] left,
            int[] right,
            int[] positions,
            int[] values,
            int vertexCount,
            (int From, int To, int Position)[] edges) =>
            new PositionalGraphAsRightToLeftBinaryTree(new PositionalGraph(vertexCount, edges)).Root;
    }

    /// <summary>The slot tree over form strategy.</summary>
    public readonly struct SlotTreeOverFormStrategy : IBuildStrategy<SlotTreeOverFormStrategy>
    {
        /// <inheritdoc/>
        public static int Root(
            SlotTreeOverFormStrategy strategy,
            int[] left,
            int[] right,
            int[] positions,
            int[] values,
            int vertexCount,
            (int From, int To, int Position)[] edges) =>
            new BinaryTreeForm<int>(values, left, right).Root;
    }

    /// <summary>The slot tree over linked nodes strategy.</summary>
    public readonly struct SlotTreeOverLinkedNodesStrategy : IBuildStrategy<SlotTreeOverLinkedNodesStrategy>
    {
        /// <inheritdoc/>
        public static int Root(
            SlotTreeOverLinkedNodesStrategy strategy,
            int[] left,
            int[] right,
            int[] positions,
            int[] values,
            int vertexCount,
            (int From, int To, int Position)[] edges) =>
            new BinaryTreeForm<int>(values, left, right).ToBinaryTreeNode().Value;
    }
}
