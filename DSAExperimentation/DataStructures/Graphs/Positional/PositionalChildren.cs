namespace DSAExperimentation.DataStructures.Graphs.Positional;

// A vertex's children in a positional graph, in position order - the graph's own order, which an injected
// IChildOrder may reverse.
/// <summary>One vertex's children in a positional graph, in position order.</summary>
/// <param name="graph">The graph.</param>
/// <param name="vertex">The vertex.</param>
public readonly struct PositionalChildren(PositionalGraph graph, int vertex) : IChildren<int>
{
    /// <inheritdoc/>
    public int Count => graph.OutDegreeOf(vertex);

    /// <inheritdoc/>
    public int Get(int index) => graph.TargetOf(vertex, index);
}
