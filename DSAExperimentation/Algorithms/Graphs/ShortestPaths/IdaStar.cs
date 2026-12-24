namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// A shortest path over nonnegative weights never needs a vertex twice, so the search skips the vertices already on
// its path. That leaves finitely many paths, and an unreachable target is reported once no estimate is left to raise
// the threshold to. It keeps no other memory, so the time can be exponential in the number of vertices.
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

        var onPath = new bool[vertexCount];
        long threshold = heuristic(source);
        while (threshold < long.MaxValue)
        {
            var next = long.MaxValue;
            if (Search(source, 0, ref next) is { } distance)
            {
                return checked((int)distance);
            }

            threshold = next;
        }

        return int.MaxValue;

        // The distance when the target is within the threshold, otherwise null and the least estimate beyond it.
        long? Search(int current, long cost, ref long nextThreshold)
        {
            var estimate = cost + heuristic(current);
            if (estimate > threshold)
            {
                nextThreshold = Math.Min(nextThreshold, estimate);
                return null;
            }

            if (current == target)
            {
                return cost;
            }

            onPath[current] = true;
            foreach (var (next, weight) in adjacency[current])
            {
                if (!onPath[next] && Search(next, cost + weight, ref nextThreshold) is { } distance)
                {
                    return distance;
                }
            }

            onPath[current] = false;
            return null;
        }
    }
}
