using DSAExperimentation.Algorithms.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Experiments.Declarations;
using PositionalGraphConfiguredType = DSAExperimentation.DataStructures.Graphs.Positional.PositionalGraphAsRightToLeftBinaryTree;
using PositionalDagConfiguredType = DSAExperimentation.DataStructures.Graphs.Dags.Positional.PositionalDagAsRightToLeftBinaryTree;

namespace DSAExperimentation.Experiments.Families.Trees;

// The right-to-left binary tree configurations (program S; phase 5): the general positional graph configured as one,
// the positional DAG, the binary bounded tree with its order bound, the slot-tree configuration over the arena form
// and over linked nodes, and the dedicated tree. Each state IRightToLeftBinaryTree and runs
// RightToLeftBinaryTreeContractTests, whose hook type builds each random tree and reads its labels.
/// <summary>The right-to-left binary tree contract family's configurations and their build hooks.</summary>
[Family(typeof(IRightToLeftBinaryTree<,,>), LawSuite = "RightToLeftBinaryTreeContractTests")]
public static class RightToLeftBinaryTreeContractsConfigurations
{
    /// <summary>The hooks a right-to-left binary tree configuration gives the contract suite.</summary>
    /// <typeparam name="TTree">The tree type under test.</typeparam>
    /// <typeparam name="TVertex">The tree's vertex type.</typeparam>
    /// <typeparam name="TChildren">The vertex's children view type.</typeparam>
    /// <typeparam name="TSlots">The vertex's child slots type.</typeparam>
    public interface IRightToLeftHooks<TTree, TVertex, TChildren, TSlots>
        where TTree : struct, IRightToLeftBinaryTree<TVertex, TChildren, TSlots>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSlots : struct, IBinaryChildSlots<TVertex>
    {
        /// <summary>Builds the implementation from each label's left and right child, -1 where none.</summary>
        /// <param name="left">Each vertex's left child.</param>
        /// <param name="right">Each vertex's right child.</param>
        /// <returns>The built tree and its vertex per label.</returns>
        static abstract (TTree Tree, IReadOnlyList<TVertex> Vertices) Build(int[] left, int[] right);

        /// <summary>The label a vertex stands for.</summary>
        /// <param name="vertex">The vertex.</param>
        /// <returns>The vertex's label.</returns>
        static abstract int LabelOf(TVertex vertex);
    }

    /// <summary>The positional graph configured as a right-to-left binary tree.</summary>
    /// <returns>The default tree value; the suite builds each tree through its hooks.</returns>
    [Configuration("PositionalGraphConfigured", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(ReversedChildren<int, PositionalChildren>), typeof(PositionalSlots), typeof(PositionalGraphHooks) })]
    public static PositionalGraphConfiguredType PositionalGraphConfigured() => default;

    /// <summary>The positional DAG configured as a right-to-left binary tree.</summary>
    /// <returns>The default tree value; the suite builds each tree through its hooks.</returns>
    [Configuration("PositionalDagConfigured", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(ReversedChildren<int, PositionalChildren>), typeof(PositionalSlots), typeof(PositionalDagHooks) })]
    public static PositionalDagConfiguredType PositionalDagConfigured() => default;

    /// <summary>The binary bounded tree with its order bound to right to left.</summary>
    /// <returns>The default tree value; the suite builds each tree through its hooks.</returns>
    [Configuration("BoundedTreeConfigured", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(ReversedChildren<int, BoundedTreeChildren<BinaryArity>>), typeof(BoundedTreeSlots), typeof(BoundedTreeHooks) })]
    public static BoundedTreeAsRightToLeftBinaryTree BoundedTreeConfigured() => default;

    /// <summary>The arena binary tree form, reached through its slots and configured right to left.</summary>
    /// <returns>The default tree value; the suite builds each tree through its hooks.</returns>
    [Configuration("SlotTreeOverForm", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified,
        LawSuiteArguments = new[]
        {
            typeof(int),
            typeof(ReversedChildren<int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>),
            typeof(BinaryTreeFormSlots<int>),
            typeof(SlotTreeOverFormHooks),
        })]
    public static SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>> SlotTreeOverForm() => default;

    /// <summary>Linked binary tree nodes, reached through their slots and configured right to left.</summary>
    /// <returns>The default tree value; the suite builds each tree through its hooks.</returns>
    [Configuration("SlotTreeOverLinkedNodes", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified,
        LawSuiteArguments = new[]
        {
            typeof(BinaryTreeNode<int>),
            typeof(ReversedChildren<BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>),
            typeof(BinaryTreeSlots<int>),
            typeof(SlotTreeOverLinkedNodesHooks),
        })]
    public static SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>> SlotTreeOverLinkedNodes() => default;

    /// <summary>The dedicated right-to-left binary tree.</summary>
    /// <returns>The default tree value; the suite builds each tree through its hooks.</returns>
    [Configuration("Dedicated", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(int), typeof(RightToLeftBinaryChildren), typeof(RightToLeftBinarySlots), typeof(DedicatedHooks) })]
    public static RightToLeftBinaryTree Dedicated() => default;

    /// <summary>The positional graph hooks.</summary>
    public readonly struct PositionalGraphHooks : IRightToLeftHooks<PositionalGraphConfiguredType, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>
    {
        /// <inheritdoc/>
        public static (PositionalGraphConfiguredType Tree, IReadOnlyList<int> Vertices) Build(int[] left, int[] right) =>
            (new PositionalGraphConfiguredType(new PositionalGraph(left.Length, EdgesOf(left, right))), Labels(left.Length));

        /// <inheritdoc/>
        public static int LabelOf(int vertex) => vertex;
    }

    /// <summary>The positional DAG hooks.</summary>
    public readonly struct PositionalDagHooks : IRightToLeftHooks<PositionalDagConfiguredType, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>
    {
        /// <inheritdoc/>
        public static (PositionalDagConfiguredType Tree, IReadOnlyList<int> Vertices) Build(int[] left, int[] right) =>
            (new PositionalDagConfiguredType(new PositionalDag(new PositionalGraph(left.Length, EdgesOf(left, right)))), Labels(left.Length));

        /// <inheritdoc/>
        public static int LabelOf(int vertex) => vertex;
    }

    /// <summary>The bounded tree hooks.</summary>
    public readonly struct BoundedTreeHooks : IRightToLeftHooks<BoundedTreeAsRightToLeftBinaryTree, int, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>
    {
        /// <inheritdoc/>
        public static (BoundedTreeAsRightToLeftBinaryTree Tree, IReadOnlyList<int> Vertices) Build(int[] left, int[] right) =>
            (new BoundedTreeAsRightToLeftBinaryTree(new BoundedTree<BinaryArity>(Interleaved(left, right))), Labels(left.Length));

        /// <inheritdoc/>
        public static int LabelOf(int vertex) => vertex;
    }

    /// <summary>The slot tree over form hooks.</summary>
    public readonly struct SlotTreeOverFormHooks
        : IRightToLeftHooks<
            SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>, int,
            ReversedChildren<int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>, BinaryTreeFormSlots<int>>
    {
        /// <inheritdoc/>
        public static (SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>> Tree, IReadOnlyList<int> Vertices) Build(
            int[] left, int[] right) =>
            (new SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(
                new BinaryTreeFormSlotsSource<int>(new BinaryTreeForm<int>(Labels(left.Length), left, right))), Labels(left.Length));

        /// <inheritdoc/>
        public static int LabelOf(int vertex) => vertex;
    }

    /// <summary>The slot tree over linked nodes hooks.</summary>
    public readonly struct SlotTreeOverLinkedNodesHooks
        : IRightToLeftHooks<
            SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>, BinaryTreeNode<int>,
            ReversedChildren<BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>, BinaryTreeSlots<int>>
    {
        /// <inheritdoc/>
        public static (
            SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>> Tree,
            IReadOnlyList<BinaryTreeNode<int>> Vertices) Build(int[] left, int[] right) =>
            (default, LinkedNodes(left, right));

        /// <inheritdoc/>
        public static int LabelOf(BinaryTreeNode<int> vertex) => vertex.Value;
    }

    /// <summary>The dedicated tree hooks.</summary>
    public readonly struct DedicatedHooks : IRightToLeftHooks<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>
    {
        /// <inheritdoc/>
        public static (RightToLeftBinaryTree Tree, IReadOnlyList<int> Vertices) Build(int[] left, int[] right) =>
            (new RightToLeftBinaryTree(left, right), Labels(left.Length));

        /// <inheritdoc/>
        public static int LabelOf(int vertex) => vertex;
    }

    private static int[] Labels(int count) => Enumerable.Range(0, count).ToArray();

    // The left children at position 0 and the right at position 1, as labelled edges.
    private static (int From, int To, int Position)[] EdgesOf(int[] left, int[] right) =>
    [
        .. Enumerable.Range(0, left.Length)
            .SelectMany(vertex => new[] { (vertex, left[vertex], 0), (vertex, right[vertex], 1) })
            .Where(edge => edge.Item2 >= 0),
    ];

    // A node per label, holding its label and wired to its children.
    private static BinaryTreeNode<int>[] LinkedNodes(int[] left, int[] right)
    {
        var nodes = Labels(left.Length).Select(label => new BinaryTreeNode<int>(label)).ToArray();

        for (var label = 0; label < left.Length; label++)
        {
            nodes[label].Left = NodeAt(nodes, left[label]);
            nodes[label].Right = NodeAt(nodes, right[label]);
        }

        return nodes;
    }

    // Each vertex's left then right child, two positions per vertex.
    private static int[] Interleaved(int[] left, int[] right) =>
        [.. Enumerable.Range(0, left.Length).SelectMany(vertex => new[] { left[vertex], right[vertex] })];

    // The node at a label, or none for -1.
    private static BinaryTreeNode<int>? NodeAt(BinaryTreeNode<int>[] nodes, int label) => label < 0 ? null : nodes[label];
}
