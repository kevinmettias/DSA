using DSAExperimentation.Products.Sequences.Synchronous;
using DSAExperimentation.Relations.Graphs.Reachability;

namespace DSAExperimentation.Relations.Graphs.Metrics;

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
            var reached = ReachableVertices<int>.From([source], vertex => adjacency[vertex]);
            var paths = new double[vertexCount];
            var dependency = new double[vertexCount];
            paths[source] = 1;

            foreach (var vertex in reached.InOrder)
            {
                foreach (var next in OneStepFarther(vertex))
                {
                    paths[next] += paths[vertex];
                }
            }

            foreach (var vertex in reached.InOrder.Reverse())
            {
                dependency[vertex] = OneStepFarther(vertex).Sum(next => paths[vertex] / paths[next] * (1.0 + dependency[next]));
                scores[vertex] += vertex == source ? 0 : dependency[vertex];
            }

            IEnumerable<int> OneStepFarther(int vertex) => adjacency[vertex].Where(next => reached.StepsTo(next) == reached.StepsTo(vertex) + 1);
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
        var successors = directedEdges.ToLookup(edge => edge.From, edge => edge.To);
        var walk = new DampedWalk([.. Enumerable.Range(0, vertexCount).Select(vertex => successors[vertex].ToArray())], damping);

        return SynchronousSteps.After<double, DampedWalk>(walk, [.. Enumerable.Repeat(1.0 / vertexCount, vertexCount)], iterations);
    }

    private static int[] ShortestDistances(int vertexCount, IReadOnlyList<(int First, int Second)> edges, int source) =>
        BfsDistances(BuildAdjacency(vertexCount, edges), source, vertexCount);

    private static int[] BfsDistances(List<int>[] adjacency, int source, int vertexCount)
    {
        var reached = ReachableVertices<int>.From([source], vertex => adjacency[vertex]);
        return [.. Enumerable.Range(0, vertexCount).Select(vertex => reached.StepsTo(vertex) ?? int.MaxValue)];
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

    // A visitor follows a random edge with the damping as the probability, and otherwise starts again anywhere. Where no edge
    // leaves, starting again is all that can be done.
    private readonly struct DampedWalk(int[][] successors, double damping) : ISynchronousStep<double>
    {
        public void Step(ReadOnlySpan<double> current, Span<double> next)
        {
            next.Clear();
            var startingAgain = 1.0 - damping;

            for (var from = 0; from < successors.Length; from++)
            {
                startingAgain += successors[from].Length == 0 ? damping * current[from] : 0.0;

                foreach (var to in successors[from])
                {
                    next[to] += damping * current[from] / successors[from].Length;
                }
            }

            foreach (ref var share in next)
            {
                share += startingAgain / successors.Length;
            }
        }
    }
}
