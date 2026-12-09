using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

// LoneChildBinaryTree in every representation a derivation matrix row reads (program S): a positional graph, a
// positional DAG, a binary bounded tree, the arena form and linked nodes, each holding the same labels.
internal static class LoneChildBinaryTreeForms
{
    public static PositionalGraph Graph() =>
        new(LoneChildBinaryTree.Left.Length, RightToLeftBinaryTreeContracts.EdgesOf(LoneChildBinaryTree.Left, LoneChildBinaryTree.Right));

    public static PositionalDag Dag() => new(Graph());

    public static BoundedTree<BinaryArity> Bounded() =>
        new(RightToLeftBinaryTreeContracts.Interleaved(LoneChildBinaryTree.Left, LoneChildBinaryTree.Right));

    public static BinaryTreeForm<int> Form() =>
        new(Enumerable.Range(0, LoneChildBinaryTree.Left.Length).ToArray(), LoneChildBinaryTree.Left, LoneChildBinaryTree.Right);

    // The root node of the tree as linked nodes, each holding its label.
    public static BinaryTreeNode<int> LinkedRoot() =>
        RightToLeftBinaryTreeContracts.LinkedNodes(LoneChildBinaryTree.Left, LoneChildBinaryTree.Right)[LoneChildBinaryTree.Root];
}
