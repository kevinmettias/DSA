namespace DSAExperimentation.DataStructures.Graphs.Hamming;

// The graph-following arm's value representation: HammingTopology's adjacency re-keyed by value, built
// once so a search walks the reference graph's own relation with no HammingNode per string and no
// dictionary of nodes. HammingGraph exposes no value-indexed adjacency - its edges live as each
// HammingNode's public Neighbors - so the wiring is read from that one source, through TryGetNode and
// Neighbors, and never re-derived; this type only lays it out by the values' own ranks.
/// <summary>A Hamming graph's edges laid out by its values' ranks, built once from a reference graph.</summary>
/// <param name="representation">The value universe the neighbour lists are ranked by.</param>
/// <param name="neighborsByRank">Each rank's neighbour values, in the reference graph's order.</param>
public sealed class HammingValueGraph(HammingValues representation, List<string>[] neighborsByRank)
{
    internal HammingValues Values => representation;

    /// <summary>Re-keys a reference graph's wired neighbours by a value representation's ranks.</summary>
    /// <param name="graph">The graph whose nodes' neighbours are the edge relation.</param>
    /// <param name="vertices">The representation the vertices are ranked in, built over the graph's values.</param>
    /// <returns>The adjacency over <paramref name="vertices"/>'s strings, one neighbour list per rank.</returns>
    public static HammingValueGraph Build(HammingGraph graph, HammingValues vertices)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(vertices);

        var neighborsByRank = new List<string>[vertices.Count];

        for (var rank = 0; rank < vertices.Count; rank++)
        {
            var neighbors = new List<string>();

            if (graph.TryGetNode(vertices.ValueAt(rank), out var node))
            {
                foreach (var neighbor in node.Neighbors)
                {
                    neighbors.Add(neighbor.Value);
                }
            }

            neighborsByRank[rank] = neighbors;
        }

        return new HammingValueGraph(vertices, neighborsByRank);
    }

    internal List<string> NeighborsAt(int rank) => neighborsByRank[rank];
}
