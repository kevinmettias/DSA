namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A tree whose vertices have a fixed number of child positions (program S; the partially specialized arm of
// the right-to-left binary tree experiment): tree topology is fixed - the structure is validated as a rooted
// tree and keeps no graph machinery, no edge list, no position labels - while the arity is a static witness
// (IArity) and the enumeration order an injected policy (BoundedTreeSuccessors' IChildOrder). Vertex v's
// children sit at positions v * Degree to v * Degree + Degree - 1 of one array, -1 where a position is empty.
// Realization (ARCHITECTURE.md §21.7): validated at construction; the positions are copied by the constructor
// and no mutation surface exposes them, so the check lasts for the tree's lifetime.
/// <summary>A rooted tree whose vertices each have a fixed number of child positions.</summary>
/// <typeparam name="TArity">The number of child positions per vertex.</typeparam>
public sealed class BoundedTree<TArity>
    where TArity : struct, IArity
{
    private const string LengthMessage = "The positions must hold Degree entries per vertex.";

    private readonly int[] _positions;

    /// <summary>The number of vertices.</summary>
    public int Count { get; }

    /// <summary>The vertex no position names.</summary>
    public int Root { get; }

    /// <summary>Creates the tree from a copy of each vertex's children by position, Degree entries per vertex, -1 where empty.</summary>
    /// <param name="positions">The children, vertex by vertex and position by position.</param>
    /// <exception cref="ArgumentException">The length is not a multiple of Degree, or the positions do not form a rooted tree.</exception>
    public BoundedTree(int[] positions)
    {
        ArgumentNullException.ThrowIfNull(positions);

        if (positions.Length % TArity.Degree != 0)
        {
            throw new ArgumentException(LengthMessage, nameof(positions));
        }

        Count = positions.Length / TArity.Degree;
        _positions = [.. positions];
        Root = TreeShapeCheck.RootOf(Count, EdgesOf(_positions));
    }

    /// <summary>The child at one position of a vertex, or -1 when the position is empty.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="position">The position, from 0 to Degree - 1.</param>
    /// <returns>The child, or -1.</returns>
    public int ChildAt(int vertex, int position) => _positions[(vertex * TArity.Degree) + position];

    private static IReadOnlyList<(int Parent, int Child)> EdgesOf(int[] positions) =>
    [
        .. Enumerable.Range(0, positions.Length)
            .Where(index => positions[index] >= 0)
            .Select(index => (index / TArity.Degree, positions[index])),
    ];
}
