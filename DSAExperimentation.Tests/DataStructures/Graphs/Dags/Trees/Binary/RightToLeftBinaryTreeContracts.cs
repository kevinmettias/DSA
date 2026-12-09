using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The right-to-left binary tree's configurations, each running RightToLeftBinaryTreeContractTests (program S),
// from most general to dedicated: the positional graph with topology, arity and order all configurable, bound
// here; the positional DAG, acyclicity guaranteed and arity and order configurable; the bounded tree with
// topology fixed and arity and order configurable; any binary slots source with the representation open and the
// order bound here - over the arena form and over linked nodes; and the dedicated tree with nothing configurable.
// Every one states IRightToLeftBinaryTree; the general arms through a configuration struct.
public static partial class RightToLeftBinaryTreeContracts
{
    /// <summary>The general positional graph configured as a right-to-left binary tree.</summary>
    public sealed class PositionalGraphConfigured
        : IntVertexRightToLeftBinaryTreeContractTests<PositionalGraphAsRightToLeftBinaryTree, ReversedChildren<int, PositionalChildren>, PositionalSlots>
    {
        protected override PositionalGraphAsRightToLeftBinaryTree BuildFromLabels(int[] left, int[] right) =>
            new(new PositionalGraph(left.Length, EdgesOf(left, right)));
    }

    /// <summary>The positional DAG configured as a right-to-left binary tree.</summary>
    public sealed class PositionalDagConfigured
        : IntVertexRightToLeftBinaryTreeContractTests<PositionalDagAsRightToLeftBinaryTree, ReversedChildren<int, PositionalChildren>, PositionalSlots>
    {
        protected override PositionalDagAsRightToLeftBinaryTree BuildFromLabels(int[] left, int[] right) =>
            new(new PositionalDag(new PositionalGraph(left.Length, EdgesOf(left, right))));
    }

    /// <summary>The binary bounded tree with its order bound to right to left.</summary>
    public sealed class BoundedTreeConfigured
        : IntVertexRightToLeftBinaryTreeContractTests<BoundedTreeAsRightToLeftBinaryTree, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>
    {
        protected override BoundedTreeAsRightToLeftBinaryTree BuildFromLabels(int[] left, int[] right) =>
            new(new BoundedTree<BinaryArity>(Interleaved(left, right)));
    }

    /// <summary>The arena binary tree form, reached through its slots and configured right to left.</summary>
    public sealed class SlotTreeOverForm
        : IntVertexRightToLeftBinaryTreeContractTests<
            SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>,
            ReversedChildren<int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>,
            BinaryTreeFormSlots<int>>
    {
        protected override SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>> BuildFromLabels(int[] left, int[] right) =>
            new(new BinaryTreeFormSlotsSource<int>(new BinaryTreeForm<int>(Enumerable.Range(0, left.Length).ToArray(), left, right)));
    }

    /// <summary>Linked binary tree nodes, reached through their slots and configured right to left.</summary>
    public sealed class SlotTreeOverLinkedNodes
        : RightToLeftBinaryTreeContractTests<
            SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>,
            BinaryTreeNode<int>,
            ReversedChildren<BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>,
            BinaryTreeSlots<int>>
    {
        protected override (SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>> Tree, IReadOnlyList<BinaryTreeNode<int>> Vertices) Build(
            int[] left, int[] right) => (default, LinkedNodes(left, right));

        protected override int LabelOf(BinaryTreeNode<int> vertex) => vertex.Value;
    }

    /// <summary>The dedicated right-to-left binary tree.</summary>
    public sealed class Dedicated
        : IntVertexRightToLeftBinaryTreeContractTests<RightToLeftBinaryTree, RightToLeftBinaryChildren, RightToLeftBinarySlots>
    {
        protected override RightToLeftBinaryTree BuildFromLabels(int[] left, int[] right) => new(left, right);
    }

    // The left children at position 0 and the right at position 1, as labelled edges.
    internal static (int From, int To, int Position)[] EdgesOf(int[] left, int[] right) =>
    [
        .. Enumerable.Range(0, left.Length)
            .SelectMany(vertex => new[] { (vertex, left[vertex], 0), (vertex, right[vertex], 1) })
            .Where(edge => edge.Item2 >= 0),
    ];

    // A node per label, holding its label and wired to its children.
    internal static BinaryTreeNode<int>[] LinkedNodes(int[] left, int[] right)
    {
        var nodes = Enumerable.Range(0, left.Length).Select(label => new BinaryTreeNode<int>(label)).ToArray();

        for (var label = 0; label < left.Length; label++)
        {
            nodes[label].Left = NodeAt(nodes, left[label]);
            nodes[label].Right = NodeAt(nodes, right[label]);
        }

        return nodes;
    }

    // Each vertex's left then right child, two positions per vertex.
    internal static int[] Interleaved(int[] left, int[] right) =>
        [.. Enumerable.Range(0, left.Length).SelectMany(vertex => new[] { left[vertex], right[vertex] })];

    // The node at a label, or none for -1.
    private static BinaryTreeNode<int>? NodeAt(BinaryTreeNode<int>[] nodes, int label)
    {
        if (label < 0)
        {
            return null;
        }

        return nodes[label];
    }
}
