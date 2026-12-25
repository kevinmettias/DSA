using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The right-to-left binary tree's configurations, each running RightToLeftBinaryTreeContractTests (program S),
// from most general to dedicated: the positional graph with topology, arity and order all configurable, bound
// here; the positional DAG, acyclicity guaranteed and arity and order configurable; the bounded tree with
// topology fixed and arity and order configurable; any binary slots source with the representation open and the
// order bound here - over the arena form and over linked nodes; and the dedicated tree with nothing configurable.
// They are generated from RightToLeftBinaryTreeContractsConfigurations (phase 5), one per configuration declared
// Verified; this class keeps the test fixtures' shared builders.
[LawConfigurations(typeof(RightToLeftBinaryTreeContractsConfigurations))]
public static partial class RightToLeftBinaryTreeContracts
{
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
