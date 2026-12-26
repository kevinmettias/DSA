namespace DSAExperimentation.Relations.Graphs.Adjacency;

// The lists that an algorithm over a list of edges builds before anything else. Which way an edge is read is the only
// difference between them, so an edge without a direction is one edge each way and a predecessor list reads every edge
// backwards.
/// <summary>For each vertex the vertices that an edge leads to, in the order of the edges.</summary>
internal static class NeighborLists
{
    /// <summary>Lists the vertex at the end of each edge under the one at its beginning.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">The edges.</param>
    /// <returns>One list per vertex.</returns>
    public static List<int>[] Along(int vertexCount, IEnumerable<(int From, int To)> edges) => Between(vertexCount, vertexCount, edges);

    /// <summary>Lists the vertex at the beginning of each edge under the one at its end.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">The edges.</param>
    /// <returns>One list per vertex.</returns>
    public static List<int>[] Against(int vertexCount, IEnumerable<(int From, int To)> edges) =>
        Along(vertexCount, edges.Select(edge => (edge.To, edge.From)));

    /// <summary>Lists each end of an edge under the other.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">The edges, each given once.</param>
    /// <returns>One list per vertex.</returns>
    public static List<int>[] BothWays(int vertexCount, IEnumerable<(int First, int Second)> edges) => Along(vertexCount, EachWay(edges));

    /// <summary>Lists the edges between two sets of vertices, each set numbered from zero.</summary>
    /// <param name="sourceCount">How many vertices the edges begin at.</param>
    /// <param name="targetCount">How many vertices they end at.</param>
    /// <param name="edges">The edges.</param>
    /// <returns>One list per vertex that an edge can begin at.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A count is negative, or an edge has an end that is no vertex.</exception>
    public static List<int>[] Between(int sourceCount, int targetCount, IEnumerable<(int From, int To)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sourceCount);
        ArgumentNullException.ThrowIfNull(edges);
        var lists = new List<int>[sourceCount];

        for (var source = 0; source < sourceCount; source++)
        {
            lists[source] = [];
        }

        foreach (var (from, to) in edges)
        {
            if ((uint)from >= (uint)sourceCount || (uint)to >= (uint)targetCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            lists[from].Add(to);
        }

        return lists;
    }

    /// <summary>Gives each edge twice, once in each direction.</summary>
    /// <param name="edges">The edges.</param>
    /// <returns>Every edge as given, followed at once by the same edge turned round.</returns>
    public static IEnumerable<(int From, int To)> EachWay(IEnumerable<(int First, int Second)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);

        foreach (var (first, second) in edges)
        {
            yield return (first, second);
            yield return (second, first);
        }
    }
}
