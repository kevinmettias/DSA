using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Positional;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;

// The fifth step of the chain (Program Y, proof A): a positional rooted tree in which no vertex has three
// children. It is built from the rooted tree and counts out-edges, which is the one thing it adds; the tree
// shape it rests on was established below it.
//
// A vertex's out-degree is the number of its children, because a forest's vertices have one parent each and a
// positional graph holds at most one child at each position, so no edge is counted twice here.
//
// This is a binary tree by arity alone: the two children are not yet left and right, which is
// PositionalSidedBinaryTree's condition. A tree with three children is a usable rooted tree, and only this step
// refuses it.
// Realization (ARCHITECTURE.md §21.7): validated at construction, over state that cannot change.
/// <summary>A positional rooted tree whose vertices have at most two children each.</summary>
public sealed class PositionalBinaryTree
{
    private const string TooManyChildrenMessage = "A binary tree's vertices have at most two children; this one has more.";

    /// <summary>Gets the rooted tree this tree adds its arity to.</summary>
    public PositionalRootedTree RootedTree { get; }

    /// <summary>Gets the vertex no edge reaches, forwarded from the rooted tree.</summary>
    public int Root => RootedTree.Root;

    /// <summary>Gets the DAG below the chain, forwarded for the steps above.</summary>
    public PositionalDag Dag => RootedTree.Dag;

    /// <summary>Checks that no vertex of a rooted tree has three children, and keeps it as a binary tree.</summary>
    /// <param name="tree">The rooted tree.</param>
    /// <exception cref="ArgumentNullException">The tree is null.</exception>
    /// <exception cref="ArgumentException">A vertex has three children or more.</exception>
    public PositionalBinaryTree(PositionalRootedTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        var graph = tree.Dag.Graph;

        for (var vertex = 0; vertex < graph.VertexCount; vertex++)
        {
            if (graph.OutDegreeOf(vertex) > BinaryChildSlot.Count)
            {
                throw new ArgumentException(TooManyChildrenMessage, nameof(tree));
            }
        }

        RootedTree = tree;
    }
}
