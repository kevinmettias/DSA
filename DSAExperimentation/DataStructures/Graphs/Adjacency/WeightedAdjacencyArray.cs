namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// A weighted graph over dense integer vertices held as one growable list of (weight, target) pairs per vertex
// (program S; the general arm of IWeightedSuccessors over integer vertices): the representation every test that
// needed one used to declare privately. Lists grow edge by edge and point anywhere, so nothing about the graph is
// fixed; against CompressedWeightedGraph it keeps one list object per vertex and reaches an edge through it.
/// <summary>A weighted graph held as one list of weighted out-edges per integer vertex.</summary>
/// <typeparam name="TWeight">The weight each edge carries.</typeparam>
/// <param name="adjacency">Each vertex's out-edges, as (weight, target) pairs.</param>
public readonly struct WeightedAdjacencyArray<TWeight>(List<(TWeight Weight, int Target)>[] adjacency)
    : IWeightedSuccessors<int, ListEdges<int, TWeight>, TWeight>
{
    /// <inheritdoc/>
    public ListEdges<int, TWeight> Successors(int vertex) => new(adjacency[vertex]);
}
