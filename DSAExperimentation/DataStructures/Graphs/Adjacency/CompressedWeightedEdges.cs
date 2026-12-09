namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// One vertex's out-edges in a compressed weighted graph (program S): a view over the vertex's run, read in place.
/// <summary>The out-edges of one vertex of a compressed weighted graph.</summary>
/// <typeparam name="TWeight">The weight each edge carries.</typeparam>
/// <param name="graph">The graph.</param>
/// <param name="vertex">The vertex.</param>
public readonly struct CompressedWeightedEdges<TWeight>(CompressedWeightedGraph<TWeight> graph, int vertex) : IEdges<int, TWeight>
{
    /// <inheritdoc/>
    public int Count => graph.OutDegreeOf(vertex);

    /// <inheritdoc/>
    public (TWeight Data, int Target) Get(int index) => graph.EdgeOf(vertex, index);
}
