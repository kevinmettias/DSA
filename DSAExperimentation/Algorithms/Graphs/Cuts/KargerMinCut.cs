using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Algorithms.Graphs.Cuts;

/// <summary>Randomized Karger contraction for finite undirected min-cut witnesses.</summary>
public static class KargerMinCut
{
    private const int SidesOfACut = 2;

    /// <summary>Repeats contraction trials and returns the smallest observed cut.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The undirected edges.</param>
    /// <param name="trials">The number of independent trials, positive.</param>
    /// <param name="seed">The deterministic generator seed.</param>
    /// <returns>The minimum cut size observed.</returns>
    public static int MinCut(
        int vertexCount,
        IReadOnlyList<(int First, int Second)> edges,
        int trials = 16,
        ulong seed = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trials);
        var best = int.MaxValue;
        for (var trial = 0; trial < trials; trial++)
        {
            best = Math.Min(best, SingleTrial(vertexCount, edges, seed + (ulong)trial));
        }

        return best;
    }

    /// <summary>Runs one randomized contraction trial.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The undirected edges.</param>
    /// <param name="seed">The deterministic generator seed.</param>
    /// <returns>The cut size produced by this contraction.</returns>
    public static int SingleTrial(int vertexCount, IReadOnlyList<(int First, int Second)> edges, ulong seed = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        if (edges.Any(edge =>
            edge.First < 0 || edge.First >= vertexCount || edge.Second < 0 || edge.Second >= vertexCount))
        {
            throw new ArgumentOutOfRangeException(nameof(edges));
        }

        var generator = new Pcg32(seed);
        var components = Enumerable.Range(0, vertexCount).ToArray();
        var componentCount = vertexCount;
        var remainingEdges = Crossing(components, edges);
        while (remainingEdges.Count > 0 && componentCount > SidesOfACut)
        {
            var pick = (int)(generator.NextUInt32() % (uint)remainingEdges.Count);
            var (first, second) = remainingEdges[pick];
            components[Find(components, second)] = Find(components, first);
            componentCount--;
            remainingEdges = Crossing(components, remainingEdges);
        }

        return remainingEdges.Count;
    }

    private static List<(int First, int Second)> Crossing(
        int[] components, IReadOnlyList<(int First, int Second)> edges) =>
        [.. edges.Where(edge => Find(components, edge.First) != Find(components, edge.Second))];

    private static int Find(int[] components, int vertex)
    {
        while (components[vertex] != vertex)
        {
            components[vertex] = components[components[vertex]];
            vertex = components[vertex];
        }

        return vertex;
    }
}
