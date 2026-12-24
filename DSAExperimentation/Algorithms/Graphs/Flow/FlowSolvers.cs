using DSAExperimentation.DataStructures.Capabilities.Flow;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Algorithms.Graphs.Flow;

// Maximum-flow strategies over an existing IWeightedSuccessors capacity network: Edmonds-Karp
// (shortest augmenting paths), Dinic (level graph and blocking flow), and FIFO push-relabel
// (preflow with height labels). Residual arcs live in an internal scratch adjacency list, and the
// returned residual graph is the existing WeightedAdjacencyArray representation.
/// <summary>Maximum flow by Edmonds-Karp shortest augmenting paths.</summary>
public readonly struct EdmondsKarpMaxFlow : IMaxFlow
{
    /// <inheritdoc/>
    public FlowResult Compute(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink) => FlowAlgorithms.RunEdmondsKarp(network, vertexCount, source, sink);
}

/// <summary>Maximum flow by Dinic level graphs and blocking flows.</summary>
public readonly struct DinicMaxFlow : IMaxFlow
{
    /// <inheritdoc/>
    public FlowResult Compute(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink) => FlowAlgorithms.RunDinic(network, vertexCount, source, sink);
}

/// <summary>Maximum flow by FIFO push-relabel.</summary>
public readonly struct PushRelabelMaxFlow : IMaxFlow
{
    /// <inheritdoc/>
    public FlowResult Compute(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink) => FlowAlgorithms.RunPushRelabel(network, vertexCount, source, sink);
}

/// <summary>Min-cut as a reduction to maximum flow: the residual-reachable side of the cut.</summary>
public static class MinCut
{
    /// <summary>Computes a minimum s-t cut through a maximum-flow strategy.</summary>
    /// <typeparam name="TSolver">The maximum-flow strategy.</typeparam>
    /// <param name="network">The capacity network.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="sink">The sink vertex.</param>
    /// <returns>The cut capacity and the source-side vertex set.</returns>
    public static (long Value, IReadOnlyList<int> SourceSide) Compute<TSolver>(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink)
        where TSolver : struct, IMaxFlow
    {
        var solver = default(TSolver);
        var result = solver.Compute(network, vertexCount, source, sink);
        var reachable = FlowAlgorithms.ResidualReachable(result.Residual, vertexCount, source);
        long capacity = 0;

        for (var from = 0; from < vertexCount; from++)
        {
            if (!reachable.Contains(from))
            {
                continue;
            }

            var edges = network.Successors(from);

            for (var index = 0; index < edges.Count; index++)
            {
                var (edgeCapacity, target) = edges.Get(index);

                if (!reachable.Contains(target))
                {
                    capacity += edgeCapacity;
                }
            }
        }

        return (capacity, [.. reachable.Order()]);
    }
}

/// <summary>Flow conservation, capacity and max-flow/min-cut law checks.</summary>
public static class FlowLaws
{
    /// <summary>Checks flow conservation at internal vertices and the source/sink balance.</summary>
    /// <param name="result">The flow result.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="sink">The sink vertex.</param>
    /// <returns>True when net flow vanishes internally and equals the value at the endpoints.</returns>
    public static bool ConservesFlow(FlowResult result, int vertexCount, int source, int sink)
    {
        ArgumentNullException.ThrowIfNull(result);
        var net = new long[vertexCount];

        foreach (var pair in result.Flows)
        {
            net[pair.Key.From] -= pair.Value;
            net[pair.Key.To] += pair.Value;
        }

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            if (vertex == source)
            {
                if (net[vertex] != -result.MaximumFlow)
                {
                    return false;
                }
            }
            else if (vertex == sink)
            {
                if (net[vertex] != result.MaximumFlow)
                {
                    return false;
                }
            }
            else if (net[vertex] != 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks every flow lies between zero and the aggregate edge capacity.</summary>
    /// <param name="network">The capacity network.</param>
    /// <param name="result">The flow result.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <returns>True when all capacity bounds hold.</returns>
    public static bool RespectsCapacity(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        FlowResult result,
        int vertexCount)
    {
        ArgumentNullException.ThrowIfNull(result);
        var capacities = new Dictionary<(int From, int To), long>();

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            var edges = network.Successors(vertex);

            for (var index = 0; index < edges.Count; index++)
            {
                var (capacity, target) = edges.Get(index);
                var key = (vertex, target);
                capacities[key] = capacities.TryGetValue(key, out var current) ? current + capacity : capacity;
            }
        }

        foreach (var pair in result.Flows)
        {
            if (pair.Value < 0)
            {
                return false;
            }

            if (!capacities.TryGetValue(pair.Key, out var capacity) || pair.Value > capacity)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks the residual graph has no augmenting sink path.</summary>
    /// <param name="result">The flow result.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="sink">The sink vertex.</param>
    /// <returns>True when the sink is unreachable in the positive residual graph.</returns>
    public static bool HasNoAugmentingPath(FlowResult result, int vertexCount, int source, int sink)
    {
        ArgumentNullException.ThrowIfNull(result);
        return !FlowAlgorithms.ResidualReachable(result.Residual, vertexCount, source).Contains(sink);
    }

    /// <summary>Checks conservation, capacity and residual optimality together.</summary>
    /// <param name="network">The capacity network.</param>
    /// <param name="result">The flow result.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="sink">The sink vertex.</param>
    /// <returns>True when all flow laws hold.</returns>
    public static bool IsValid(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        FlowResult result,
        int vertexCount,
        int source,
        int sink) =>
        ConservesFlow(result, vertexCount, source, sink)
        && RespectsCapacity(network, result, vertexCount)
        && HasNoAugmentingPath(result, vertexCount, source, sink);
}

/// <summary>The shared residual-network scratch and the three augmenting/preflow engines.</summary>
internal static class FlowAlgorithms
{
    public static FlowResult RunEdmondsKarp(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink)
    {
        var residual = ResidualNetwork.Build(network, vertexCount, source, sink);
        long total = 0;

        while (true)
        {
            var parentVertex = new int[vertexCount];
            var parentEdge = new ResidualEdge?[vertexCount];
            Array.Fill(parentVertex, -1);
            parentVertex[source] = source;
            var queue = new Queue<int>();
            queue.Enqueue(source);

            while (queue.Count > 0 && parentVertex[sink] < 0)
            {
                var current = queue.Dequeue();

                foreach (var edge in residual.Adjacency[current])
                {
                    if (edge.Capacity > 0 && parentVertex[edge.Target] < 0)
                    {
                        parentVertex[edge.Target] = current;
                        parentEdge[edge.Target] = edge;
                        queue.Enqueue(edge.Target);
                    }
                }
            }

            if (parentVertex[sink] < 0)
            {
                break;
            }

            var pathCapacity = long.MaxValue;

            for (var vertex = sink; vertex != source; vertex = parentVertex[vertex])
            {
                pathCapacity = Math.Min(pathCapacity, parentEdge[vertex]!.Capacity);
            }

            Augment(parentVertex, parentEdge, source, sink, pathCapacity);
            total += pathCapacity;
        }

        return residual.ToResult(total);
    }

    public static FlowResult RunDinic(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink)
    {
        var residual = ResidualNetwork.Build(network, vertexCount, source, sink);
        long total = 0;

        while (true)
        {
            var level = new int[vertexCount];
            Array.Fill(level, -1);
            level[source] = 0;
            var queue = new Queue<int>();
            queue.Enqueue(source);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                foreach (var edge in residual.Adjacency[current])
                {
                    if (edge.Capacity > 0 && level[edge.Target] < 0)
                    {
                        level[edge.Target] = level[current] + 1;
                        queue.Enqueue(edge.Target);
                    }
                }
            }

            if (level[sink] < 0)
            {
                break;
            }

            var next = new int[vertexCount];

            while (true)
            {
                var pushed = SendFlow(residual.Adjacency, level, next, source, sink);

                if (pushed == 0)
                {
                    break;
                }

                total += pushed;
            }
        }

        return residual.ToResult(total);
    }

    public static FlowResult RunPushRelabel(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink)
    {
        var residual = ResidualNetwork.Build(network, vertexCount, source, sink);
        var excess = new long[vertexCount];
        var height = new int[vertexCount];
        height[source] = vertexCount;
        var active = new Queue<int>();
        var inQueue = new bool[vertexCount];

        foreach (var edge in residual.Adjacency[source])
        {
            if (edge.Capacity <= 0)
            {
                continue;
            }

            var amount = edge.Capacity;
            edge.Capacity = 0;
            edge.Reverse!.Capacity += amount;
            excess[edge.Target] += amount;
            excess[source] -= amount;
        }

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            if (vertex != source && vertex != sink && excess[vertex] > 0)
            {
                active.Enqueue(vertex);
                inQueue[vertex] = true;
            }
        }

        while (active.Count > 0)
        {
            var vertex = active.Dequeue();
            inQueue[vertex] = false;
            Discharge(vertex, residual.Adjacency, excess, height, active, inQueue, source, sink, vertexCount);
        }

        return residual.ToResult(excess[sink]);
    }

    public static HashSet<int> ResidualReachable(WeightedAdjacencyArray<long> residual, int vertexCount, int source)
    {
        var visited = new HashSet<int> { source };
        var queue = new Queue<int>();
        queue.Enqueue(source);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var edges = residual.Successors(current);

            for (var index = 0; index < edges.Count; index++)
            {
                var (capacity, target) = edges.Get(index);

                if (capacity > 0 && visited.Add(target))
                {
                    queue.Enqueue(target);
                }
            }
        }

        return visited;
    }

    // Goes a level down at a time along edges with room, back from a dead end, and never again along an edge that led to
    // one; then sends what the narrowest edge of the way takes. The way may be as long as the network has vertices.
    private static long SendFlow(List<ResidualEdge>[] adjacency, int[] level, int[] next, int source, int sink)
    {
        var way = new List<ResidualEdge>();
        var vertex = source;

        while (vertex != sink)
        {
            if (next[vertex] < adjacency[vertex].Count)
            {
                var edge = adjacency[vertex][next[vertex]];

                if (edge.Capacity > 0 && level[edge.Target] == level[vertex] + 1)
                {
                    way.Add(edge);
                    vertex = edge.Target;
                }
                else
                {
                    next[vertex]++;
                }
            }
            else if (way.Count == 0)
            {
                return 0;
            }
            else
            {
                vertex = way[^1].Reverse!.Target;
                way.RemoveAt(way.Count - 1);
                next[vertex]++;
            }
        }

        var sent = way.Min(edge => edge.Capacity);

        foreach (var edge in way)
        {
            edge.Capacity -= sent;
            edge.Reverse!.Capacity += sent;
        }

        return sent;
    }

    private static void Discharge(
        int vertex,
        List<ResidualEdge>[] adjacency,
        long[] excess,
        int[] height,
        Queue<int> active,
        bool[] inQueue,
        int source,
        int sink,
        int vertexCount)
    {
        var scanned = 0;

        while (excess[vertex] > 0)
        {
            if (scanned == adjacency[vertex].Count)
            {
                var minimum = int.MaxValue;

                foreach (var candidate in adjacency[vertex])
                {
                    if (candidate.Capacity > 0)
                    {
                        minimum = Math.Min(minimum, height[candidate.Target]);
                    }
                }

                height[vertex] = minimum == int.MaxValue ? vertexCount + 1 : minimum + 1;
                scanned = 0;
                continue;
            }

            var edge = adjacency[vertex][scanned];

            if (edge.Capacity > 0 && height[vertex] == height[edge.Target] + 1)
            {
                var amount = Math.Min(excess[vertex], edge.Capacity);
                edge.Capacity -= amount;
                edge.Reverse!.Capacity += amount;
                excess[vertex] -= amount;
                excess[edge.Target] += amount;

                if (edge.Target != source && edge.Target != sink && !inQueue[edge.Target])
                {
                    active.Enqueue(edge.Target);
                    inQueue[edge.Target] = true;
                }
            }
            else
            {
                scanned++;
            }
        }
    }

    private static void Augment(
        int[] parentVertex,
        ResidualEdge?[] parentEdge,
        int source,
        int sink,
        long amount)
    {
        for (var vertex = sink; vertex != source; vertex = parentVertex[vertex])
        {
            var edge = parentEdge[vertex]!;
            edge.Capacity -= amount;
            edge.Reverse!.Capacity += amount;
        }
    }
}

internal sealed class ResidualEdge(int from, int target, long capacity)
{
    public int From { get; } = from;

    public int Target { get; } = target;

    public long InitialCapacity { get; } = capacity;

    public long Capacity { get; set; } = capacity;

    public ResidualEdge? Reverse { get; set; }
}

internal sealed class ResidualNetwork
{
    private readonly List<(int From, int To, ResidualEdge Forward)> _originalEdges = [];

    private ResidualNetwork(int vertexCount)
    {
        Adjacency = new List<ResidualEdge>[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            Adjacency[vertex] = [];
        }
    }

    public List<ResidualEdge>[] Adjacency { get; }

    // The amount that can stay where it is has no largest value, and a search for it would not end.
    public static ResidualNetwork Build(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(sink, source);

        return Build(network, vertexCount);
    }

    private static ResidualNetwork Build(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount)
    {
        ArgumentNullException.ThrowIfNull(network);
        var residual = new ResidualNetwork(vertexCount);

        for (var from = 0; from < vertexCount; from++)
        {
            var edges = network.Successors(from);

            for (var index = 0; index < edges.Count; index++)
            {
                var (capacity, target) = edges.Get(index);

                if (capacity > 0)
                {
                    residual.AddEdge(from, target, capacity);
                }
            }
        }

        return residual;
    }

    public FlowResult ToResult(long maximumFlow)
    {
        var flows = new Dictionary<(int From, int To), long>();
        var adjacency = new List<(long Weight, int Target)>[Adjacency.Length];

        for (var vertex = 0; vertex < Adjacency.Length; vertex++)
        {
            adjacency[vertex] = [];

            foreach (var edge in Adjacency[vertex])
            {
                if (edge.Capacity > 0)
                {
                    adjacency[vertex].Add((edge.Capacity, edge.Target));
                }
            }
        }

        foreach (var edge in _originalEdges)
        {
            var flow = edge.Forward.InitialCapacity - edge.Forward.Capacity;

            if (flow > 0)
            {
                var key = (edge.From, edge.To);
                flows[key] = flows.TryGetValue(key, out var current) ? current + flow : flow;
            }
        }

        return new FlowResult(maximumFlow, new WeightedAdjacencyArray<long>(adjacency), flows);
    }

    private void AddEdge(int from, int target, long capacity)
    {
        var forward = new ResidualEdge(from, target, capacity);
        var reverse = new ResidualEdge(target, from, 0) { Reverse = forward };
        forward.Reverse = reverse;
        Adjacency[from].Add(forward);
        Adjacency[target].Add(reverse);
        _originalEdges.Add((from, target, forward));
    }
}
