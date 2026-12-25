namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The dedicated right-to-left binary tree (program S; rung 6 against IRightToLeftBinaryTree): two arrays, a
// vertex's left and right child, and nothing configurable. Its children view reads the right slot and then the
// left directly - no order witness, no slot-compacting bridge, no edge scan - and its slots are the two array
// cells. Against the bounded tree over a binary arity and the positional graph configured as a right-to-left
// binary tree it eliminates every dimension they keep: topology, arity and order are fixed by its code.
//
// A struct over the shared arrays, so a consumer's copy reads the one tree. Absent children are -1.
// Realization (ARCHITECTURE.md §21.7): validated at construction; the constructor copies both child arrays
// and exposes none for writing, so the root-and-shape check lasts for the tree's lifetime.
/// <summary>A binary tree over left and right child arrays whose children enumerate right to left, with nothing configurable.</summary>
public readonly struct RightToLeftBinaryTree : IRightToLeftBinaryTree<int, RightToLeftBinaryChildren, RightToLeftBinarySlots>
{
    private const string LengthMessage = "The left and right arrays must hold one entry per vertex.";

    private readonly int[] _left;
    private readonly int[] _right;

    /// <summary>The vertex no edge reaches.</summary>
    public int Root { get; }

    /// <summary>Creates the tree from a copy of each vertex's left and right child, -1 where there is none.</summary>
    /// <param name="left">Each vertex's left child.</param>
    /// <param name="right">Each vertex's right child.</param>
    /// <exception cref="ArgumentException">The arrays differ in length or do not form a rooted tree.</exception>
    public RightToLeftBinaryTree(int[] left, int[] right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        var count = left.Length;

        if (right.Length != count)
        {
            throw new ArgumentException(LengthMessage, nameof(right));
        }

        _left = [.. left];
        _right = [.. right];
        var edges = BinaryEdges.Of(_left, _right);
        Root = TreeShapeCheck.RootOf(count, edges);
    }

    /// <inheritdoc/>
    public RightToLeftBinaryChildren Successors(int vertex) => new(_left[vertex], _right[vertex]);

    /// <inheritdoc/>
    public RightToLeftBinarySlots SlotsOf(int vertex) => new(_left[vertex], _right[vertex]);
}
