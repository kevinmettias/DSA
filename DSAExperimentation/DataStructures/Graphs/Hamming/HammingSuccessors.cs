using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Hamming;

// HammingTopology's value-vertex counterpart: the adjacency is a built value carrying the graph, so a
// vertex is the string itself and no HammingNode is allocated per value. The relation is the reference
// graph's own, laid out by rank in HammingValueGraph; a vertex it does not rank is outside the graph
// and has no edge to answer.
/// <summary>The graph's value-vertex adjacency, read from a built <see cref="HammingValueGraph"/>.</summary>
public readonly struct HammingSuccessors : ISuccessors<string, ListChildren<string>>
{
    private const string NotAValueMessage = "The vertex is not a value of the graph's representation.";

    private readonly HammingValueGraph _graph;

    /// <summary>Witnesses a built value representation as the graph's successor relation.</summary>
    /// <param name="graph">The representation whose ranked neighbour lists are the edges.</param>
    public HammingSuccessors(HammingValueGraph graph) => _graph = graph;

    /// <inheritdoc/>
    /// <exception cref="ArgumentException">The vertex is not one of the representation's values.</exception>
    public ListChildren<string> Successors(string vertex)
    {
        var values = _graph.Values;

        if (!values.TryRankOf(vertex, out var rank))
        {
            throw new ArgumentException(NotAValueMessage, nameof(vertex));
        }

        return new(_graph.NeighborsAt(rank));
    }
}
