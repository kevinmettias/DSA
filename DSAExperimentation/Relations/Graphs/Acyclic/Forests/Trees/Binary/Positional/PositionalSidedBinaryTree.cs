using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Positional;

// The sixth step of the chain (Program Y, proof A): a positional binary tree whose children sit at the two named
// positions, 0 for the left child and 1 for the right. It is built from the binary tree and reads positions only;
// the arity below it already allows no third child.
//
// Naming the positions is what makes a side a question that can be answered: a binary tree by arity holds two
// children in some order, while this one answers which of them is the left and which the right, and either may be
// absent. A child at position 7 is a tree the step below accepts and this one refuses.
// Realization (ARCHITECTURE.md §21.7): validated at construction, over state that cannot change.
/// <summary>A positional binary tree whose children are the named sides, left at position 0 and right at 1.</summary>
public sealed class PositionalSidedBinaryTree
{
    private const string NotASideMessage = "A sided binary tree holds children at positions 0 and 1 only.";
    private const int NoChild = -1;

    /// <summary>Gets the binary tree this tree names the sides of.</summary>
    public PositionalBinaryTree BinaryTree { get; }

    /// <summary>Gets the vertex no edge reaches, forwarded from the chain.</summary>
    public int Root => BinaryTree.Root;

    /// <summary>Gets the DAG below the chain, forwarded for the steps above.</summary>
    public PositionalDag Dag => BinaryTree.Dag;

    /// <summary>Checks that a binary tree's children sit at positions 0 and 1, and keeps it with its sides named.</summary>
    /// <param name="tree">The binary tree.</param>
    /// <exception cref="ArgumentNullException">The tree is null.</exception>
    /// <exception cref="ArgumentException">A child sits at a position other than 0 or 1.</exception>
    public PositionalSidedBinaryTree(PositionalBinaryTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        var graph = tree.Dag.Graph;

        for (var vertex = 0; vertex < graph.VertexCount; vertex++)
        {
            for (var index = 0; index < graph.OutDegreeOf(vertex); index++)
            {
                if (graph.PositionOf(vertex, index) is not (BinaryChildSlot.Left or BinaryChildSlot.Right))
                {
                    throw new ArgumentException(NotASideMessage, nameof(tree));
                }
            }
        }

        BinaryTree = tree;
    }

    /// <summary>Gets a vertex's left child, or -1 where it has none.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>The child at position 0, or -1.</returns>
    public int LeftOf(int vertex) => ChildAt(vertex, BinaryChildSlot.Left);

    /// <summary>Gets a vertex's right child, or -1 where it has none.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>The child at position 1, or -1.</returns>
    public int RightOf(int vertex) => ChildAt(vertex, BinaryChildSlot.Right);

    // The child at one side, found by scanning the vertex's out-edges, of which there are at most two.
    private int ChildAt(int vertex, int side)
    {
        var graph = Dag.Graph;

        for (var index = 0; index < graph.OutDegreeOf(vertex); index++)
        {
            if (graph.PositionOf(vertex, index) == side)
            {
                return graph.TargetOf(vertex, index);
            }
        }

        return NoChild;
    }
}
