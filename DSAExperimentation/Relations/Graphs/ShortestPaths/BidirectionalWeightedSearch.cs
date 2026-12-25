using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths;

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
    //
    // A path is found when the second of the two searches takes a vertex on it that the first has reached. Every edge of a
    // shortest path joins two such vertices once each search has gone past its end of the edge, so none is missed.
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

        if (edges.Any(edge => edge.Weight < 0))
        {
            throw new ArgumentException("Weighted search needs nonnegative edges.", nameof(edges));
        }

        var forward = new Side(new(vertexCount, edges), source, heuristic);
        var backward = new Side(new(vertexCount, [.. edges.Select(edge => (edge.To, edge.From, edge.Weight))]), target, static _ => 0);
        var best = int.MaxValue;

        while (forward.TryPeekKey(out var forwardKey) && backward.TryPeekKey(out var backwardKey))
        {
            var unfoundPathCost = keysAreDistances ? (long)forwardKey + backwardKey : Math.Max(forwardKey, backwardKey);
            if (unfoundPathCost >= best)
            {
                break;
            }

            var (side, other) = forwardKey <= backwardKey ? (forward, backward) : (backward, forward);
            if (side.TryGoOn(out var vertex, out var distance) && other.TryGetDistance(vertex, out var rest))
            {
                best = Math.Min(best, distance + rest);
            }
        }

        return best;
    }

    // One of the two searches. A heuristic need only never be too large, so a vertex may open again.
    private sealed class Side
    {
        private readonly CompressedWeightedSuccessors<int> _edges;
        private readonly Heap<(int Node, int Priority), ByPriorityOrder<int, int>> _queue = new();
        private readonly DenseVertexMap<int, int, DenseRangeVertices> _distances;
        private ReopenableVertices<
            int, int, int, WithEstimate, LesserNumber<int>, Heap<(int Node, int Priority), ByPriorityOrder<int, int>>,
            DenseVertexMap<int, int, DenseRangeVertices>> _open;

        public Side(CompressedWeightedGraph<int> graph, int start, Func<int, int> heuristic)
        {
            _edges = new(graph);
            _distances = new(new(graph.VertexCount));
            _open = new(_queue, new(heuristic), _distances);
            _open.Offer(start, 0);
        }

        public bool TryPeekKey(out int key)
        {
            var isAny = _queue.TryPeek(out var entry);
            key = entry.Priority;
            return isAny;
        }

        public bool TryGetDistance(int vertex, out int distance) => _distances.TryGetValue(vertex, out distance);

        public bool TryGoOn(out int vertex, out int distance)
        {
            if (!_open.TryTake(out vertex, out distance))
            {
                return false;
            }

            GraphSearch.GoOnFrom<
                int, CompressedWeightedEdges<int>, int, int, CompressedWeightedSuccessors<int>, WeightSum<int>,
                ReopenableVertices<
                    int, int, int, WithEstimate, LesserNumber<int>, Heap<(int Node, int Priority), ByPriorityOrder<int, int>>,
                    DenseVertexMap<int, int, DenseRangeVertices>>,
                DiscardingVertexSink<int, int>>(vertex, distance, _edges, default, ref _open, default);
            return true;
        }
    }

    private readonly struct WithEstimate(Func<int, int> heuristic) : ISearchKey<int, int, int>
    {
        public int KeyOf(int vertex, int value) => value + heuristic(vertex);
    }
}
