namespace DSAExperimentation.Algorithms.Graphs.Matching;

// The matchings are counted one by one, not by a formula: take the uncovered vertex of the lowest number, and go through
// the edges at it, leaving out each partner's own edges. So the work is one step for each matching and each vertex, and a
// graph with astronomically many matchings is beyond it. Where every uncovered vertex has no partner left, the search turns
// back at once, which is what keeps a graph with none from being searched through.
/// <summary>How many ways a graph can be split into pairs of neighbours, and how often an edge is among them.</summary>
public static class PerfectMatchings
{
    /// <summary>Counts the ways to pair every vertex with a neighbour.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The edges, each pair of vertices at most once.</param>
    /// <returns>The number of perfect matchings; 1 for a graph without vertices, 0 for one with an odd number.</returns>
    public static long Count(int vertexCount, IReadOnlyList<(int First, int Second)> edges) =>
        Count(Adjacency(vertexCount, edges), null);

    /// <summary>The share of the matchings in which a pair of neighbours is matched to each other.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The edges, each pair of vertices at most once.</param>
    /// <returns>For each edge, in the order given, how often it is matched out of all matchings; 0 for a graph with none.</returns>
    public static double[] EdgeShares(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var adjacency = Adjacency(vertexCount, edges);
        var all = Count(adjacency, null);

        return [.. edges.Select(edge => all == 0 ? 0 : (double)Count(adjacency, edge) / all)];
    }

    private static List<int>[] Adjacency(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        List<int>[] adjacency = [.. Enumerable.Range(0, vertexCount).Select(_ => new List<int>())];

        foreach (var (first, second) in edges)
        {
            if (first == second || (uint)first >= vertexCount || (uint)second >= vertexCount)
            {
                throw new ArgumentException("Every edge joins two different vertices of the graph.", nameof(edges));
            }

            if (adjacency[first].Contains(second))
            {
                throw new ArgumentException("No two edges join the same pair of vertices.", nameof(edges));
            }

            adjacency[first].Add(second);
            adjacency[second].Add(first);
        }

        return adjacency;
    }

    // The vertex taken at each level, how far its neighbours have been gone through, and the partner it holds now.
    private static long Count(List<int>[] adjacency, (int First, int Second)? matched)
    {
        var covered = new bool[adjacency.Length];

        if (matched is { } edge)
        {
            if (!adjacency[edge.First].Contains(edge.Second))
            {
                throw new ArgumentException("The pair is no edge of the graph.", nameof(matched));
            }

            (covered[edge.First], covered[edge.Second]) = (true, true);
        }

        var (vertices, reached, partners) = (new int[adjacency.Length], new int[adjacency.Length], new int[adjacency.Length]);
        var depth = 0;
        long found = 0;

        if (!Take(Array.IndexOf(covered, false)))
        {
            return 1;
        }

        while (depth > 0)
        {
            var level = depth - 1;
            var vertex = vertices[level];

            if (partners[level] >= 0)
            {
                covered[partners[level]] = false;
                partners[level] = -1;
            }

            var next = reached[level] + 1;

            while (next < adjacency[vertex].Count && covered[adjacency[vertex][next]])
            {
                next++;
            }

            reached[level] = next;

            // No partner is left for this vertex, so the choices below it are all there were.
            if (next == adjacency[vertex].Count)
            {
                covered[vertex] = false;
                depth--;
                continue;
            }

            covered[adjacency[vertex][next]] = true;
            partners[level] = adjacency[vertex][next];

            if (!Take(Array.IndexOf(covered, false)))
            {
                found++;
            }
        }

        return found;

        // Puts a vertex on top, or says that none is left.
        bool Take(int vertex)
        {
            if (vertex < 0)
            {
                return false;
            }

            covered[vertex] = true;
            (vertices[depth], reached[depth], partners[depth]) = (vertex, -1, -1);
            depth++;

            return true;
        }
    }
}
