namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// A compressed weighted graph as weighted successors (program S): the struct witness the weighted algorithms take,
// over the graph's runs.
/// <summary>A compressed weighted graph's weighted successors.</summary>
/// <typeparam name="TWeight">The weight each edge carries.</typeparam>
/// <param name="graph">The graph.</param>
public readonly struct CompressedWeightedSuccessors<TWeight>(CompressedWeightedGraph<TWeight> graph)
    : IWeightedSuccessors<int, CompressedWeightedEdges<TWeight>, TWeight>
{
    /// <inheritdoc/>
    public CompressedWeightedEdges<TWeight> Successors(int vertex) => new(graph, vertex);
}
