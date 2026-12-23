namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

/// <summary>Iterative deepening A* (IDA*) for weighted shortest paths.</summary>
public static class IdaStar
{
    /// <summary>Finds the shortest distance by threshold-increasing depth-first search.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Directed weighted edges.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="target">The target vertex.</param>
    /// <param name="heuristic">An admissible heuristic estimate to the target.</param>
    /// <returns>The shortest distance, or int.MaxValue when unreachable.</returns>
    public static int ShortestDistance(
        int vertexCount,
        IReadOnlyList<(int From, int To, int Weight)> edges,
        int source,
        int target,
        Func<int, int> heuristic)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(heuristic);
        if (source < 0 || source >= vertexCount || target < 0 || target >= vertexCount)
        {
            throw new ArgumentOutOfRangeException(nameof(source));
        }

        var adjacency = new List<(int To, int Weight)>[vertexCount];
        for (var index = 0; index < vertexCount; index++)
        {
            adjacency[index] = [];
        }

        foreach (var (from, to, weight) in edges)
        {
            if (weight < 0)
            {
                throw new ArgumentException("IDA* needs nonnegative weights.", nameof(edges));
            }

            adjacency[from].Add((to, weight));
        }

        var threshold = heuristic(source);
        while (threshold < int.MaxValue)
        {
            var next = int.MaxValue;
            var found = Search(adjacency, source, target, 0, threshold, heuristic, 0, ref next);
            if (found >= 0)
            {
                return found;
            }

            threshold = next;
        }

        return int.MaxValue;
    }

    private static int Search(
        List<(int To, int Weight)>[] adjacency,
        int current,
        int target,
        int cost,
        int threshold,
        Func<int, int> heuristic,
        int expansions,
        ref int nextThreshold)
    {
        if (expansions > 1_000_000)
        {
            throw new InvalidOperationException("IDA* exceeded the expansion guard.");
        }

        var estimate = cost + heuristic(current);
        if (estimate > threshold)
        {
            nextThreshold = Math.Min(nextThreshold, estimate);
            return -1;
        }

        if (current == target)
        {
            return cost;
        }

        foreach (var (next, weight) in adjacency[current])
        {
            var result = Search(adjacency, next, target, cost + weight, threshold, heuristic, expansions + 1, ref nextThreshold);
            if (result >= 0)
            {
                return result;
            }
        }

        return -1;
    }
}
