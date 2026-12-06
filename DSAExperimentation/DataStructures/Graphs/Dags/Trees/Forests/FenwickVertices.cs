using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The 1-based positions of a Fenwick array as a dense universe: position p is at index p - 1, so a
// walk over either implicit tree numbers a visited set by position with no map entry.
/// <summary>The 1-based positions one Fenwick array holds, as a dense vertex universe.</summary>
public readonly struct FenwickVertices : IDenseVertices<int>
{
    private readonly int _size;

    /// <inheritdoc/>
    public int Count => _size;

    /// <summary>Witnesses the positions of a Fenwick array of a given size.</summary>
    /// <param name="size">The number of elements the array covers.</param>
    public FenwickVertices(int size) => _size = size;

    /// <inheritdoc/>
    public int VertexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _size);

        return index + 1;
    }

    /// <inheritdoc/>
    public int IndexOf(int vertex) => vertex - 1;
}
