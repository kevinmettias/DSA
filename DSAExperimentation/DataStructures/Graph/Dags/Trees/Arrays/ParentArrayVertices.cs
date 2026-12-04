using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

// The ids a parent array indexes, as a dense universe: id i is the vertex at index i, so the
// bijection IDenseVertices states is the identity, and a visited set over a parent-array walk is a
// bool array with no map entry.
/// <summary>The node ids a parent array indexes, as a dense vertex universe.</summary>
public readonly struct ParentArrayVertices : IDenseVertices<int>
{
    private readonly int _count;

    /// <inheritdoc/>
    public int Count => _count;

    /// <summary>Witnesses the ids one entry per node of a parent array.</summary>
    /// <param name="parent">The parent array whose ids are the universe.</param>
    public ParentArrayVertices(IReadOnlyList<int> parent) => _count = parent.Count;

    /// <inheritdoc/>
    public int VertexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _count);

        return index;
    }

    /// <inheritdoc/>
    public int IndexOf(int vertex) => vertex;
}
