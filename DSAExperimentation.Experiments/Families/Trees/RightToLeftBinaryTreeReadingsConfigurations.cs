using DSAExperimentation.Algorithms.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Trees;

// The right-to-left binary tree reading experiments (program S; phase 5): the right side view and reverse in-order
// over one tree held by every arm of IRightToLeftBinaryTree - the dedicated tree, the bounded tree, the positional
// DAG and graph, the slot-tree configuration over the arena form and the linked nodes - with the problem-minimal
// walk over two arrays as the baseline. The experiment has no generic contract suite of its own; its harness tests
// hold the arms to one another, so its configurations are admitted to the benchmark alone.
/// <summary>The right-to-left binary tree readings family's configurations and their view strategies.</summary>
[Family(typeof(RightToLeftBinaryTreeReadingsConfigurations.IReadingStrategy<>), Benchmark = "RightToLeftBinaryTreeRightSideBenchmarks", SecondBenchmark = "RightToLeftBinaryTreeReverseInOrderBenchmarks")]
public static class RightToLeftBinaryTreeReadingsConfigurations
{
    private const string NoLawSuite = "the right-to-left binary tree readings experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A right-to-left binary tree view strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IReadingStrategy<TSelf>
        where TSelf : struct, IReadingStrategy<TSelf>
    {
        /// <summary>Reads the tree's right side view.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <returns>The labels of the rightmost vertex of each level.</returns>
        static abstract List<int> RightSide(TSelf strategy);

        /// <summary>Reads the tree's reverse in-order.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <returns>The labels in reverse in-order.</returns>
        static abstract List<int> ReverseInOrder(TSelf strategy);
    }

    /// <summary>The problem-minimal walk over two arrays, the baseline.</summary>
    /// <param name="left">Each vertex's left child, -1 where absent.</param>
    /// <param name="right">Each vertex's right child, -1 where absent.</param>
    /// <param name="root">The tree's root vertex.</param>
    /// <returns>The strategy value.</returns>
    [Configuration("HandWrittenOverArrays", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static HandWrittenOverArraysStrategy HandWrittenOverArrays(int[] left, int[] right, int root) => new(left, right, root);

    /// <summary>The dedicated tree.</summary>
    /// <param name="left">Each vertex's left child, -1 where absent.</param>
    /// <param name="right">Each vertex's right child, -1 where absent.</param>
    /// <param name="root">The tree's root vertex.</param>
    /// <returns>The strategy value.</returns>
    [Configuration("Dedicated", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static DedicatedStrategy Dedicated(int[] left, int[] right, int root) => new(left, right, root);

    /// <summary>The bounded tree with its order bound to right to left.</summary>
    /// <param name="positions">Each vertex's left then right position, -1 where absent.</param>
    /// <param name="root">The tree's root vertex.</param>
    /// <returns>The strategy value.</returns>
    [Configuration("BoundedTreeConfigured", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static BoundedTreeConfiguredStrategy BoundedTreeConfigured(int[] positions, int root) => new(positions, root);

    /// <summary>The positional DAG configured as a right-to-left binary tree.</summary>
    /// <param name="vertexCount">How many vertices the tree has.</param>
    /// <param name="edges">The position-labelled edges.</param>
    /// <param name="root">The tree's root vertex.</param>
    /// <returns>The strategy value.</returns>
    [Configuration("PositionalDagConfigured", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PositionalDagConfiguredStrategy PositionalDagConfigured(int vertexCount, (int From, int To, int Position)[] edges, int root) =>
        new(vertexCount, edges, root);

    /// <summary>The positional graph configured as a right-to-left binary tree.</summary>
    /// <param name="vertexCount">How many vertices the tree has.</param>
    /// <param name="edges">The position-labelled edges.</param>
    /// <param name="root">The tree's root vertex.</param>
    /// <returns>The strategy value.</returns>
    [Configuration("PositionalGraphConfigured", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PositionalGraphConfiguredStrategy PositionalGraphConfigured(int vertexCount, (int From, int To, int Position)[] edges, int root) =>
        new(vertexCount, edges, root);

    /// <summary>The slot-tree configuration over the arena form.</summary>
    /// <param name="form">The arena form.</param>
    /// <param name="root">The tree's root vertex.</param>
    /// <returns>The strategy value.</returns>
    [Configuration("SlotTreeOverForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static SlotTreeOverFormStrategy SlotTreeOverForm(BinaryTreeForm<int> form, int root) => new(form, root);

    /// <summary>The slot-tree configuration over linked nodes.</summary>
    /// <param name="form">The arena form whose linked nodes the strategy holds.</param>
    /// <returns>The strategy value.</returns>
    [Configuration("SlotTreeOverLinkedNodes", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static SlotTreeOverLinkedNodesStrategy SlotTreeOverLinkedNodes(BinaryTreeForm<int> form) => new(form);

    /// <summary>The problem-minimal array baseline strategy.</summary>
    public readonly struct HandWrittenOverArraysStrategy : IReadingStrategy<HandWrittenOverArraysStrategy>
    {
        private readonly int[] _left;
        private readonly int[] _right;
        private readonly int _root;

        /// <summary>Creates the strategy over the tree's arrays.</summary>
        /// <param name="left">Each vertex's left child, -1 where absent.</param>
        /// <param name="right">Each vertex's right child, -1 where absent.</param>
        /// <param name="root">The tree's root vertex.</param>
        public HandWrittenOverArraysStrategy(int[] left, int[] right, int root) =>
            (_left, _right, _root) = (left, right, root);

        /// <inheritdoc/>
        public static List<int> RightSide(HandWrittenOverArraysStrategy strategy) =>
            RightSideOverArrays.Of(strategy._left, strategy._right, strategy._root);

        /// <inheritdoc/>
        public static List<int> ReverseInOrder(HandWrittenOverArraysStrategy strategy) =>
            ReverseInOrderOverArrays.Of(strategy._left, strategy._right, strategy._root);
    }

    /// <summary>The dedicated tree strategy.</summary>
    public readonly struct DedicatedStrategy : IReadingStrategy<DedicatedStrategy>
    {
        private readonly RightToLeftBinaryTree _tree;
        private readonly int _root;

        /// <summary>Creates the strategy over the dedicated tree's arrays.</summary>
        /// <param name="left">Each vertex's left child, -1 where absent.</param>
        /// <param name="right">Each vertex's right child, -1 where absent.</param>
        /// <param name="root">The tree's root vertex.</param>
        public DedicatedStrategy(int[] left, int[] right, int root) =>
            (_tree, _root) = (new RightToLeftBinaryTree(left, right), root);

        /// <inheritdoc/>
        public static List<int> RightSide(DedicatedStrategy strategy) =>
            RightToLeftBinaryTreeViews.RightSide<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>(strategy._tree, strategy._root);

        /// <inheritdoc/>
        public static List<int> ReverseInOrder(DedicatedStrategy strategy) =>
            RightToLeftBinaryTreeViews.ReverseInOrder<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>(strategy._tree, strategy._root);
    }

    /// <summary>The bounded tree strategy.</summary>
    public readonly struct BoundedTreeConfiguredStrategy : IReadingStrategy<BoundedTreeConfiguredStrategy>
    {
        private readonly BoundedTreeAsRightToLeftBinaryTree _tree;
        private readonly int _root;

        /// <summary>Creates the strategy over the bounded tree's positions.</summary>
        /// <param name="positions">Each vertex's left then right position, -1 where absent.</param>
        /// <param name="root">The tree's root vertex.</param>
        public BoundedTreeConfiguredStrategy(int[] positions, int root) =>
            (_tree, _root) = (new BoundedTreeAsRightToLeftBinaryTree(new BoundedTree<BinaryArity>(positions)), root);

        /// <inheritdoc/>
        public static List<int> RightSide(BoundedTreeConfiguredStrategy strategy) =>
            RightToLeftBinaryTreeViews.RightSide<
                BoundedTreeAsRightToLeftBinaryTree, int, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>(strategy._tree, strategy._root);

        /// <inheritdoc/>
        public static List<int> ReverseInOrder(BoundedTreeConfiguredStrategy strategy) =>
            RightToLeftBinaryTreeViews.ReverseInOrder<
                BoundedTreeAsRightToLeftBinaryTree, int, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>(strategy._tree, strategy._root);
    }

    /// <summary>The positional DAG strategy.</summary>
    public readonly struct PositionalDagConfiguredStrategy : IReadingStrategy<PositionalDagConfiguredStrategy>
    {
        private readonly PositionalDagAsRightToLeftBinaryTree _tree;
        private readonly int _root;

        /// <summary>Creates the strategy over the positional DAG.</summary>
        /// <param name="vertexCount">How many vertices the tree has.</param>
        /// <param name="edges">The position-labelled edges.</param>
        /// <param name="root">The tree's root vertex.</param>
        public PositionalDagConfiguredStrategy(int vertexCount, (int From, int To, int Position)[] edges, int root) =>
            (_tree, _root) = (new PositionalDagAsRightToLeftBinaryTree(new PositionalDag(new PositionalGraph(vertexCount, edges))), root);

        /// <inheritdoc/>
        public static List<int> RightSide(PositionalDagConfiguredStrategy strategy) =>
            RightToLeftBinaryTreeViews.RightSide<PositionalDagAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(strategy._tree, strategy._root);

        /// <inheritdoc/>
        public static List<int> ReverseInOrder(PositionalDagConfiguredStrategy strategy) =>
            RightToLeftBinaryTreeViews.ReverseInOrder<PositionalDagAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(strategy._tree, strategy._root);
    }

    /// <summary>The positional graph strategy.</summary>
    public readonly struct PositionalGraphConfiguredStrategy : IReadingStrategy<PositionalGraphConfiguredStrategy>
    {
        private readonly PositionalGraphAsRightToLeftBinaryTree _tree;
        private readonly int _root;

        /// <summary>Creates the strategy over the positional graph.</summary>
        /// <param name="vertexCount">How many vertices the tree has.</param>
        /// <param name="edges">The position-labelled edges.</param>
        /// <param name="root">The tree's root vertex.</param>
        public PositionalGraphConfiguredStrategy(int vertexCount, (int From, int To, int Position)[] edges, int root) =>
            (_tree, _root) = (new PositionalGraphAsRightToLeftBinaryTree(new PositionalGraph(vertexCount, edges)), root);

        /// <inheritdoc/>
        public static List<int> RightSide(PositionalGraphConfiguredStrategy strategy) =>
            RightToLeftBinaryTreeViews.RightSide<PositionalGraphAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(strategy._tree, strategy._root);

        /// <inheritdoc/>
        public static List<int> ReverseInOrder(PositionalGraphConfiguredStrategy strategy) =>
            RightToLeftBinaryTreeViews.ReverseInOrder<PositionalGraphAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(strategy._tree, strategy._root);
    }

    /// <summary>The slot-tree over form strategy.</summary>
    public readonly struct SlotTreeOverFormStrategy : IReadingStrategy<SlotTreeOverFormStrategy>
    {
        private readonly SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>> _tree;
        private readonly int _root;

        /// <summary>Creates the strategy over the arena form.</summary>
        /// <param name="form">The arena form.</param>
        /// <param name="root">The tree's root vertex.</param>
        public SlotTreeOverFormStrategy(BinaryTreeForm<int> form, int root) =>
            (_tree, _root) = (new SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(new BinaryTreeFormSlotsSource<int>(form)), root);

        /// <inheritdoc/>
        public static List<int> RightSide(SlotTreeOverFormStrategy strategy) =>
            RightToLeftBinaryTreeViews.RightSide<
                SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>, int,
                ReversedChildren<int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>, BinaryTreeFormSlots<int>>(strategy._tree, strategy._root);

        /// <inheritdoc/>
        public static List<int> ReverseInOrder(SlotTreeOverFormStrategy strategy) =>
            RightToLeftBinaryTreeViews.ReverseInOrder<
                SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>, int,
                ReversedChildren<int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>, BinaryTreeFormSlots<int>>(strategy._tree, strategy._root);
    }

    /// <summary>The slot-tree over linked nodes strategy.</summary>
    public readonly struct SlotTreeOverLinkedNodesStrategy : IReadingStrategy<SlotTreeOverLinkedNodesStrategy>
    {
        private readonly BinaryTreeNode<int> _root;

        /// <summary>Creates the strategy over the form's linked nodes.</summary>
        /// <param name="form">The arena form whose linked nodes the strategy holds.</param>
        public SlotTreeOverLinkedNodesStrategy(BinaryTreeForm<int> form) => _root = form.ToBinaryTreeNode();

        /// <inheritdoc/>
        public static List<int> RightSide(SlotTreeOverLinkedNodesStrategy strategy) =>
            Labels(RightToLeftBinaryTreeViews.RightSide<
                SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>, BinaryTreeNode<int>,
                ReversedChildren<BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>, BinaryTreeSlots<int>>(default, strategy._root));

        /// <inheritdoc/>
        public static List<int> ReverseInOrder(SlotTreeOverLinkedNodesStrategy strategy) =>
            Labels(RightToLeftBinaryTreeViews.ReverseInOrder<
                SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>, BinaryTreeNode<int>,
                ReversedChildren<BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>, BinaryTreeSlots<int>>(default, strategy._root));

        // The linked arm answers in nodes; read the nodes' values back as labels in one pass.
        private static List<int> Labels(List<BinaryTreeNode<int>> nodes)
        {
            var labels = new List<int>(nodes.Count);

            foreach (var node in nodes)
            {
                labels.Add(node.Value);
            }

            return labels;
        }
    }
}
