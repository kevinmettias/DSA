namespace DSAExperimentation.DataStructures.Graphs;

// The integers 0 to count - 1 as a dense universe (program S): vertex i is the one at index i, the identity
// bijection IDenseVertices states, for any representation that numbers its vertices densely - the weighted
// adjacency array and the compressed weighted graph among them.
/// <summary>The integers from 0 to a count, as a dense vertex universe.</summary>
/// <param name="count">The number of vertices.</param>
public readonly struct DenseRangeVertices(int count) : IDenseVertices<int>
{
    /// <inheritdoc/>
    public int Count => count;

    /// <inheritdoc/>
    public int VertexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, count);

        return index;
    }

    /// <inheritdoc/>
    public int IndexOf(int vertex) => vertex;
}
