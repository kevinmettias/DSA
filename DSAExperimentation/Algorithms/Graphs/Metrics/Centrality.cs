namespace DSAExperimentation.Algorithms.Graphs.Metrics;

// Finite centrality measures over small dense/directed inputs, plus transitive closure and
// reduction: betweenness by all-pairs shortest-path path counts, closeness as the reciprocal
// distance sum, PageRank power iteration, closure by BFS/Floyd-Warshall, and DAG reduction by
// removing edges whose endpoints remain reachable.
/// <summary>Closeness, betweenness and PageRank centrality over a finite graph.</summary>
public static class Centrality
{
    /// <summary>Unnormalized betweenness centrality for an undirected graph.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The undirected edges.</param>
    /// <returns>Betweenness per vertex.</returns>
    public static double[] Betweenness(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var scores = new double[vertexCount];
        var adjacency = BuildAdjacency(vertexCount, edges);

        for (var source = 0; source < vertexCount; source++)
        {
            var distances = Enumerable.Repeat(-1, vertexCount).ToArray();
            var paths = new double[vertexCount];
            var predecessors = new List<int>[vertexCount];
            for (var vertex = 0; vertex < vertexCount; vertex++) predecessors[vertex] = [];
            var stack = new Stack<int>();
            var queue = new Queue<int>();
            distances[source] = 0;
            paths[source] = 1;
            queue.Enqueue(source);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                stack.Push(current);
                foreach (var next in adjacency[current])
                {
                    if (distances[next] < 0)
                    {
                        distances[next] = distances[current] + 1;
                        queue.Enqueue(next);
                    }
                    if (distances[next] == distances[current] + 1)
                    {
                        paths[next] += paths[current];
                        predecessors[next].Add(current);
                    }
                }
            }

            var dependency = new double[vertexCount];
            while (stack.Count > 0)
            {
                var vertex = stack.Pop();
                foreach (var predecessor in predecessors[vertex])
                {
                    dependency[predecessor] += paths[predecessor] / paths[vertex] * (1.0 + dependency[vertex]);
                }
                if (vertex != source)
                {
                    scores[vertex] += dependency[vertex];
                }
            }
        }

        for (var vertex = 0; vertex < vertexCount; vertex++) scores[vertex] /= 2.0;
        return scores;
    }

    private static List<int>[] BuildAdjacency(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var adjacency = new List<int>[vertexCount];
        for (var vertex = 0; vertex < vertexCount; vertex++) adjacency[vertex] = [];
        foreach (var (first, second) in edges)
        {
            adjacency[first].Add(second);
            adjacency[second].Add(first);
        }
        return adjacency;
    }

    /// <summary>Closeness as 1 / sum of shortest-path distances (0 for isolated vertices).</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The undirected edges.</param>
    /// <returns>Closeness per vertex.</returns>
    public static double[] Closeness(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var result = new double[vertexCount];

        for (var source = 0; source < vertexCount; source++)
        {
            var distances = ShortestDistances(vertexCount, edges, source);
            var sum = 0.0;
            var reachable = true;

            for (var target = 0; target < vertexCount; target++)
            {
                if (target == source)
                {
                    continue;
                }

                if (distances[target] == int.MaxValue)
                {
                    reachable = false;
                    break;
                }

                sum += distances[target];
            }

            result[source] = reachable && sum > 0 ? 1.0 / sum : 0.0;
        }

        return result;
    }

    /// <summary>PageRank by power iteration on directed edges.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="directedEdges">The directed edges (from, to).</param>
    /// <param name="damping">The damping factor in (0, 1).</param>
    /// <param name="iterations">The power-iteration count.</param>
    /// <returns>The normalized PageRank vector.</returns>
    public static double[] PageRank(
        int vertexCount,
        IReadOnlyList<(int From, int To)> directedEdges,
        double damping = 0.85,
        int iterations = 50)
    {
        var rank = Enumerable.Repeat(1.0 / vertexCount, vertexCount).ToArray();
        var outgoing = new List<int>[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            outgoing[vertex] = [];
        }

        foreach (var (from, to) in directedEdges)
        {
            outgoing[from].Add(to);
        }

        for (var iteration = 0; iteration < iterations; iteration++)
        {
            var next = Enumerable.Repeat((1.0 - damping) / vertexCount, vertexCount).ToArray();

            for (var from = 0; from < vertexCount; from++)
            {
                if (outgoing[from].Count == 0)
                {
                    for (var to = 0; to < vertexCount; to++)
                    {
                        next[to] += damping * rank[from] / vertexCount;
                    }

                    continue;
                }

                foreach (var to in outgoing[from])
                {
                    next[to] += damping * rank[from] / outgoing[from].Count;
                }
            }

            rank = next;
        }

        return rank;
    }

    private static int[] ShortestDistances(int vertexCount, IReadOnlyList<(int First, int Second)> edges, int source) =>
        BfsDistances(BuildAdjacency(vertexCount, edges), source, vertexCount);

    private static int[] BfsDistances(List<int>[] adjacency, int source, int vertexCount)
    {
        var distances = Enumerable.Repeat(int.MaxValue, vertexCount).ToArray();
        distances[source] = 0;
        var queue = new Queue<int>();
        queue.Enqueue(source);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var next in adjacency[current])
            {
                if (distances[next] == int.MaxValue)
                {
                    distances[next] = distances[current] + 1;
                    queue.Enqueue(next);
                }
            }
        }

        return distances;
    }

    private static List<int>[] BuildPredecessors(
        int vertexCount,
        IReadOnlyList<(int First, int Second)> edges,
        int source,
        int[] distances)
    {
        var predecessors = new List<int>[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            predecessors[vertex] = [];
        }

        foreach (var (first, second) in edges)
        {
            if (distances[first] + 1 == distances[second])
            {
                predecessors[second].Add(first);
            }

            if (distances[second] + 1 == distances[first])
            {
                predecessors[first].Add(second);
            }
        }

        return predecessors;
    }
}
