namespace DSAExperimentation.DataStructures.Graphs.Positional;

// A positional graph's vertices as a dense universe (program S): vertex i is the one at index i, so the bijection
// IDenseVertices states is the identity. It is what a whole-graph algorithm needs to see every vertex rather
// than discover them by walking - the topological sort PositionalDag runs to prove it has no cycle.
/// <summary>The vertices of a positional graph, as a dense vertex universe.</summary>
/// <param name="graph">The graph.</param>
public readonly struct PositionalGraphVertices(PositionalGraph graph) : IDenseVertices<int>
{
    /// <inheritdoc/>
    public int Count => graph.VertexCount;

    /// <inheritdoc/>
    public int VertexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, graph.VertexCount);

        return index;
    }

    /// <inheritdoc/>
    public int IndexOf(int vertex) => vertex;
}
