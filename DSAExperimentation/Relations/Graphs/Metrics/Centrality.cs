using DSAExperimentation.Products.Sequences.Synchronous;
using DSAExperimentation.Relations.Graphs.Adjacency;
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
        var adjacency = NeighborLists.BothWays(vertexCount, edges);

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

    /// <summary>Closeness as 1 / sum of shortest-path distances (0 for isolated vertices).</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The undirected edges.</param>
    /// <returns>Closeness per vertex.</returns>
    public static double[] Closeness(int vertexCount, IReadOnlyList<(int First, int Second)> edges)
    {
        var adjacency = NeighborLists.BothWays(vertexCount, edges);
        return [.. Enumerable.Range(0, vertexCount).Select(CloseTo)];

        // A vertex that some other cannot be reached from is infinitely far from it.
        double CloseTo(int source)
        {
            var reached = ReachableVertices<int>.From([source], vertex => adjacency[vertex]);
            var steps = reached.InOrder.Sum(vertex => (double)reached.StepsTo(vertex)!.Value);
            return reached.Count == vertexCount && steps > 0 ? 1.0 / steps : 0.0;
        }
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
