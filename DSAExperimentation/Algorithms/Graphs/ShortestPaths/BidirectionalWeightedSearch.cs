namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

/// <summary>Weighted bidirectional Dijkstra and A* shortest-path searches.</summary>
public static class BidirectionalWeightedSearch
{
    /// <summary>Bidirectional weighted Dijkstra between two vertices.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Directed weighted edges.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="target">The target vertex.</param>
    /// <returns>The shortest distance, or int.MaxValue when unreachable.</returns>
    public static int Dijkstra(
        int vertexCount, IReadOnlyList<(int From, int To, int Weight)> edges, int source, int target) =>
        Search(vertexCount, edges, source, target, static _ => 0, keysAreDistances: true);

    /// <summary>Bidirectional weighted A* with an admissible forward heuristic.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Directed weighted edges.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="target">The target vertex.</param>
    /// <param name="heuristic">An admissible estimate of the distance from a vertex to the target.</param>
    /// <returns>The shortest distance, or int.MaxValue when unreachable.</returns>
    public static int AStar(
        int vertexCount,
        IReadOnlyList<(int From, int To, int Weight)> edges,
        int source,
        int target,
        Func<int, int> heuristic) =>
        Search(vertexCount, edges, source, target, heuristic, keysAreDistances: false);

    // Either key alone bounds every path its own search has yet to finish. Without a heuristic the keys are distances,
    // and a path neither search has found leaves both frontiers, so it costs at least their sum. With one, the forward
    // key already counts the way to the target, and adding the backward key would count part of it twice.
    private static int Search(
        int vertexCount,
        IReadOnlyList<(int From, int To, int Weight)> edges,
        int source,
        int target,
        Func<int, int> heuristic,
        bool keysAreDistances)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(heuristic);
        if (source < 0 || source >= vertexCount || target < 0 || target >= vertexCount)
        {
            throw new ArgumentOutOfRangeException(nameof(source));
        }

        if (source == target)
        {
            return 0;
        }

        var forward = new List<(int To, int Weight)>[vertexCount];
        var backward = new List<(int To, int Weight)>[vertexCount];
        for (var index = 0; index < vertexCount; index++)
        {
            forward[index] = [];
            backward[index] = [];
        }

        foreach (var (from, to, weight) in edges)
        {
            if (weight < 0)
            {
                throw new ArgumentException("Weighted search needs nonnegative edges.", nameof(edges));
            }

            forward[from].Add((to, weight));
            backward[to].Add((from, weight));
        }

        var forwardDistance = new int[vertexCount];
        var backwardDistance = new int[vertexCount];
        Array.Fill(forwardDistance, int.MaxValue);
        Array.Fill(backwardDistance, int.MaxValue);
        var forwardQueue = new PriorityQueue<int, int>();
        var backwardQueue = new PriorityQueue<int, int>();
        forwardDistance[source] = 0;
        backwardDistance[target] = 0;
        forwardQueue.Enqueue(source, heuristic(source));
        backwardQueue.Enqueue(target, 0);
        var best = int.MaxValue;

        while (forwardQueue.Count > 0 && backwardQueue.Count > 0)
        {
            forwardQueue.TryPeek(out var forwardVertex, out var forwardKey);
            backwardQueue.TryPeek(out var backwardVertex, out var backwardKey);
            var unfoundPathCost = keysAreDistances ? (long)forwardKey + backwardKey : Math.Max(forwardKey, backwardKey);
            if (unfoundPathCost >= best)
            {
                break;
            }

            if (forwardKey <= backwardKey)
            {
                forwardQueue.Dequeue();
                if (forwardKey != forwardDistance[forwardVertex] + heuristic(forwardVertex))
                {
                    continue;
                }

                if (backwardDistance[forwardVertex] != int.MaxValue)
                {
                    best = Math.Min(best, forwardDistance[forwardVertex] + backwardDistance[forwardVertex]);
                }

                foreach (var (next, weight) in forward[forwardVertex])
                {
                    var candidate = forwardDistance[forwardVertex] + weight;
                    if (candidate >= forwardDistance[next])
                    {
                        continue;
                    }

                    forwardDistance[next] = candidate;
                    if (backwardDistance[next] != int.MaxValue)
                    {
                        best = Math.Min(best, candidate + backwardDistance[next]);
                    }

                    forwardQueue.Enqueue(next, candidate + heuristic(next));
                }
            }
            else
            {
                backwardQueue.Dequeue();
                if (backwardKey != backwardDistance[backwardVertex])
                {
                    continue;
                }

                if (forwardDistance[backwardVertex] != int.MaxValue)
                {
                    best = Math.Min(best, forwardDistance[backwardVertex] + backwardDistance[backwardVertex]);
                }

                foreach (var (next, weight) in backward[backwardVertex])
                {
                    var candidate = backwardDistance[backwardVertex] + weight;
                    if (candidate >= backwardDistance[next])
                    {
                        continue;
                    }

                    backwardDistance[next] = candidate;
                    if (forwardDistance[next] != int.MaxValue)
                    {
                        best = Math.Min(best, forwardDistance[next] + candidate);
                    }

                    backwardQueue.Enqueue(next, candidate);
                }
            }
        }

        return best;
    }
}
