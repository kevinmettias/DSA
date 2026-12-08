using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The right-to-left binary tree's configurations, each running RightToLeftBinaryTreeContractTests (program S):
// the general positional graph with topology, arity and order all configurable, bound here; the positional DAG,
// acyclicity guaranteed and arity and order configurable, bound here; the bounded tree with topology fixed and
// arity and order configurable, bound here; and the dedicated tree with nothing configurable. Every one states
// IRightToLeftBinaryTree; the three general arms through a configuration struct.
public static partial class RightToLeftBinaryTreeContracts
{
    /// <summary>The general positional graph configured as a right-to-left binary tree.</summary>
    public sealed class PositionalGraphConfigured
        : RightToLeftBinaryTreeContractTests<PositionalGraphAsRightToLeftBinaryTree, ReversedChildren<int, PositionalChildren>, PositionalSlots>
    {
        protected override PositionalGraphAsRightToLeftBinaryTree Build(int[] left, int[] right) =>
            new(new PositionalGraph(left.Length, EdgesOf(left, right)));
    }

    /// <summary>The positional DAG configured as a right-to-left binary tree.</summary>
    public sealed class PositionalDagConfigured
        : RightToLeftBinaryTreeContractTests<PositionalDagAsRightToLeftBinaryTree, ReversedChildren<int, PositionalChildren>, PositionalSlots>
    {
        protected override PositionalDagAsRightToLeftBinaryTree Build(int[] left, int[] right) =>
            new(new PositionalDag(new PositionalGraph(left.Length, EdgesOf(left, right))));
    }

    /// <summary>The binary bounded tree with its order bound to right to left.</summary>
    public sealed class BoundedTreeConfigured
        : RightToLeftBinaryTreeContractTests<BoundedTreeAsRightToLeftBinaryTree, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>
    {
        protected override BoundedTreeAsRightToLeftBinaryTree Build(int[] left, int[] right) =>
            new(new BoundedTree<BinaryArity>(Interleaved(left, right)));
    }

    /// <summary>The dedicated right-to-left binary tree.</summary>
    public sealed class Dedicated
        : RightToLeftBinaryTreeContractTests<RightToLeftBinaryTree, RightToLeftBinaryChildren, RightToLeftBinarySlots>
    {
        protected override RightToLeftBinaryTree Build(int[] left, int[] right) => new(left, right);
    }

    // The left children at position 0 and the right at position 1, as labelled edges.
    internal static (int From, int To, int Position)[] EdgesOf(int[] left, int[] right) =>
    [
        .. Enumerable.Range(0, left.Length)
            .SelectMany(vertex => new[] { (vertex, left[vertex], 0), (vertex, right[vertex], 1) })
            .Where(edge => edge.Item2 >= 0),
    ];

    // Each vertex's left then right child, two positions per vertex.
    internal static int[] Interleaved(int[] left, int[] right) =>
        [.. Enumerable.Range(0, left.Length).SelectMany(vertex => new[] { left[vertex], right[vertex] })];
}
