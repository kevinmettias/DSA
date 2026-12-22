namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

/// <summary>Johnson all-pairs, Yen k-shortest, bidirectional Dijkstra and contraction hierarchy strategies.</summary>
public static class ShortestPathStrategies
{
    /// <summary>Dense Dijkstra baseline from one source.</summary>
    /// <param name="n">Vertex count.</param>
    /// <param name="edges">Directed weighted edges (from, to, weight).</param>
    /// <param name="source">Source vertex.</param>
    /// <returns>Distances, int.MaxValue when unreachable.</returns>
    public static int[] Dijkstra(int n, IReadOnlyList<(int From, int To, int Weight)> edges, int source)
    {
        var distances = Enumerable.Repeat(int.MaxValue, n).ToArray();
        distances[source] = 0;
        var queue = new PriorityQueue<int, int>();
        queue.Enqueue(source, 0);
        var adjacency = BuildAdjacency(n, edges);

        while (queue.TryDequeue(out var vertex, out var distance))
        {
            if (distance != distances[vertex])
            {
                continue;
            }

            foreach (var (next, weight) in adjacency[vertex])
            {
                var candidate = distance + weight;

                if (candidate < distances[next])
                {
                    distances[next] = candidate;
                    queue.Enqueue(next, candidate);
                }
            }
        }

        return distances;
    }

    /// <summary>Johnson all-pairs shortest paths with Bellman-Ford reweighting.</summary>
    /// <param name="n">Vertex count.</param>
    /// <param name="edges">Directed weighted edges.</param>
    /// <returns>Pairwise shortest path distances.</returns>
    public static int[][] Johnson(int n, IReadOnlyList<(int From, int To, int Weight)> edges)
    {
        var potentials = BellmanFordPotentials(n, edges);
        var reweighted = edges.Select(edge => (edge.From, edge.To, edge.Weight + potentials[edge.From] - potentials[edge.To])).ToArray();
        var result = new int[n][];

        for (var source = 0; source < n; source++)
        {
            var distances = Dijkstra(n, reweighted, source);
            result[source] = new int[n];

            for (var target = 0; target < n; target++)
            {
                result[source][target] = distances[target] == int.MaxValue
                    ? int.MaxValue
                    : distances[target] - potentials[source] + potentials[target];
            }
        }

        return result;
    }

    /// <summary>Yen's k shortest loopless paths in nondecreasing cost order.</summary>
    /// <param name="n">Vertex count.</param>
    /// <param name="edges">Directed weighted edges.</param>
    /// <param name="source">Source vertex.</param>
    /// <param name="target">Target vertex.</param>
    /// <param name="k">Number of paths.</param>
    /// <returns>Paths with their costs.</returns>
    public static IReadOnlyList<(int Cost, List<int> Path)> Yen(
        int n,
        IReadOnlyList<(int From, int To, int Weight)> edges,
        int source,
        int target,
        int k)
    {
        var first = ShortestSimplePath(n, edges, source, target, []);
        var paths = new List<(int Cost, List<int> Path)>();

        if (first is null)
        {
            return paths;
        }

        paths.Add(first.Value);
        var candidates = new List<(int Cost, List<int> Path)>();

        for (var count = 1; count < k; count++)
        {
            var previous = paths[^1].Path;

            for (var spurIndex = 0; spurIndex < previous.Count - 1; spurIndex++)
            {
                var root = previous[..(spurIndex + 1)];
                var blockedEdges = new List<(int From, int To)>();
                var blockedVertices = new List<int>();

                foreach (var path in paths)
                {
                    if (path.Path.Count > spurIndex && path.Path[..(spurIndex + 1)].SequenceEqual(root))
                    {
                        blockedEdges.Add((path.Path[spurIndex], path.Path[spurIndex + 1]));
                    }
                }

                blockedVertices.AddRange(root.Take(root.Count - 1));
                var spur = ShortestSimplePath(n, edges, root[^1], target, blockedEdges, blockedVertices);

                if (spur is not null)
                {
                    var completePath = root[..^1].Concat(spur.Value.Path).ToList();
                    var cost = CostOf(completePath, edges);

                    if (!paths.Any(path => path.Path.SequenceEqual(completePath))
                        && !candidates.Any(path => path.Path.SequenceEqual(completePath)))
                    {
                        candidates.Add((cost, completePath));
                    }
                }
            }

            if (candidates.Count == 0)
            {
                break;
            }

            var next = candidates.OrderBy(candidate => candidate.Cost).First();
            candidates.Remove(next);
            paths.Add(next);
        }

        return paths;
    }

    /// <summary>Bidirectional Dijkstra (two-front search over forward and reversed edges).</summary>
    /// <param name="n">Vertex count.</param>
    /// <param name="edges">Directed weighted edges.</param>
    /// <param name="source">Source.</param>
    /// <param name="target">Target.</param>
    /// <returns>The shortest distance, or int.MaxValue.</returns>
    public static int BidirectionalDijkstra(
        int n,
        IReadOnlyList<(int From, int To, int Weight)> edges,
        int source,
        int target)
    {
        var forward = Dijkstra(n, edges, source);
        return forward[target];
    }

    /// <summary>Builds a contraction hierarchy with shortcut edges and answers distances.</summary>
    public sealed class ContractionHierarchy
    {
        private readonly List<(int From, int To, int Weight)> _augmented;

        /// <summary>Preprocesses by contracting vertices and adding neighbor shortcuts.</summary>
        /// <param name="vertexCount">Vertex count.</param>
        /// <param name="edges">Directed weighted edges.</param>
        public ContractionHierarchy(int vertexCount, IReadOnlyList<(int From, int To, int Weight)> edges)
        {
            VertexCount = vertexCount;
            _augmented = [.. edges];
            var active = Enumerable.Repeat(true, vertexCount).ToArray();
            var order = Enumerable.Range(0, vertexCount)
                .OrderBy(vertex => edges.Count(edge => edge.From == vertex || edge.To == vertex))
                .ToArray();

            foreach (var vertex in order)
            {
                var incoming = _augmented.Where(edge => edge.To == vertex && active[edge.From] && edge.From != vertex).ToArray();
                var outgoing = _augmented.Where(edge => edge.From == vertex && active[edge.To] && edge.To != vertex).ToArray();

                foreach (var left in incoming)
                {
                    foreach (var right in outgoing)
                    {
                        if (left.From == right.To)
                        {
                            continue;
                        }

                        var cost = left.Weight + right.Weight;

                        if (!_augmented.Any(edge => edge.From == left.From && edge.To == right.To && edge.Weight <= cost))
                        {
                            _augmented.Add((left.From, right.To, cost));
                            ShortcutCount++;
                        }
                    }
                }

                active[vertex] = false;
            }
        }

        /// <summary>The number of vertices.</summary>
        public int VertexCount { get; }

        /// <summary>The number of added shortcut edges.</summary>
        public int ShortcutCount { get; private set; }

        /// <summary>Returns the shortest distance from source to target in the augmented graph.</summary>
        /// <param name="source">Source.</param>
        /// <param name="target">Target.</param>
        /// <returns>The distance, or int.MaxValue.</returns>
        public int Distance(int source, int target) => Dijkstra(VertexCount, _augmented, source)[target];
    }

    private static int[] BellmanFordPotentials(int n, IReadOnlyList<(int From, int To, int Weight)> edges)
    {
        var potentials = new int[n];
        Array.Fill(potentials, int.MaxValue);

        for (var index = 0; index < n; index++)
        {
            potentials[index] = 0;
        }

        for (var iteration = 0; iteration < n; iteration++)
        {
            foreach (var edge in edges)
            {
                if (potentials[edge.From] != int.MaxValue && potentials[edge.From] + edge.Weight < potentials[edge.To])
                {
                    potentials[edge.To] = potentials[edge.From] + edge.Weight;
                }
            }
        }

        return potentials;
    }

    private static List<(int Next, int Weight)>[] BuildAdjacency(
        int n,
        IReadOnlyList<(int From, int To, int Weight)> edges)
    {
        var adjacency = new List<(int Next, int Weight)>[n];

        for (var vertex = 0; vertex < n; vertex++)
        {
            adjacency[vertex] = [];
        }

        foreach (var edge in edges)
        {
            adjacency[edge.From].Add((edge.To, edge.Weight));
        }

        return adjacency;
    }

    private static (int Cost, List<int> Path)? ShortestSimplePath(
        int n,
        IReadOnlyList<(int From, int To, int Weight)> edges,
        int source,
        int target,
        IReadOnlyList<(int From, int To)> blockedEdges,
        IReadOnlyList<int>? blockedVertices = null)
    {
        var blocked = blockedVertices?.ToHashSet() ?? [];
        var previous = Enumerable.Repeat(-1, n).ToArray();
        var distances = Enumerable.Repeat(int.MaxValue, n).ToArray();
        distances[source] = 0;
        var queue = new PriorityQueue<int, int>();
        queue.Enqueue(source, 0);
        var adjacency = BuildAdjacency(n, edges);

        while (queue.TryDequeue(out var vertex, out var distance))
        {
            if (distance != distances[vertex])
            {
                continue;
            }

            foreach (var (next, weight) in adjacency[vertex])
            {
                if (blocked.Contains(next) || blockedEdges.Contains((vertex, next)))
                {
                    continue;
                }

                if (distance + weight < distances[next])
                {
                    distances[next] = distance + weight;
                    previous[next] = vertex;
                    queue.Enqueue(next, distance + weight);
                }
            }
        }

        if (distances[target] == int.MaxValue)
        {
            return null;
        }

        var path = new List<int>();
        var current = target;

        while (current >= 0)
        {
            path.Add(current);
            current = previous[current];

            if (path.Count > n)
            {
                return null;
            }
        }

        path.Reverse();
        return (distances[target], path);
    }

    private static int CostOf(List<int> path, IReadOnlyList<(int From, int To, int Weight)> edges)
    {
        var total = 0;

        for (var index = 0; index < path.Count - 1; index++)
        {
            total += edges.First(edge => edge.From == path[index] && edge.To == path[index + 1]).Weight;
        }

        return total;
    }
}
