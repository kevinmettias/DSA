namespace DSAExperimentation.Algorithms.Graphs.Flow;

/// <summary>The flow and cost of a minimum-cost flow.</summary>
/// <param name="Flow">The total flow sent.</param>
/// <param name="Cost">The total cost paid.</param>
public sealed record MinCostFlowResult(long Flow, long Cost);

// Successive shortest paths keep a flow the cheapest of its amount, provided it starts as the cheapest: when some
// costs are negative, the cheapest flow of amount zero already runs round every cycle of negative cost. So those
// cycles are filled first, after which no residual cycle is negative and shortest paths exist.
/// <summary>Minimum-cost flow by negative-cycle canceling and successive shortest augmenting paths.</summary>
public static class MinCostFlow
{
    /// <summary>Sends up to the desired flow at minimum total cost.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">Directed edges (from, to, capacity, per-unit cost).</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="sink">The sink vertex.</param>
    /// <param name="desiredFlow">The requested flow amount.</param>
    /// <returns>The achieved flow and its cost.</returns>
    public static MinCostFlowResult Compute(
        int vertexCount,
        IReadOnlyList<(int From, int To, long Capacity, long Cost)> edges,
        int source,
        int sink,
        long desiredFlow)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentOutOfRangeException.ThrowIfNegative(desiredFlow);
        if (source < 0 || source >= vertexCount || sink < 0 || sink >= vertexCount || source == sink)
        {
            throw new ArgumentOutOfRangeException(nameof(source));
        }

        // The residual edges come in pairs, so edge i is undone by edge i ^ 1.
        var residual = new Edge[2 * edges.Count];
        for (var index = 0; index < edges.Count; index++)
        {
            var (from, to, capacity, cost) = edges[index];
            if (capacity < 0)
            {
                throw new ArgumentException("Capacity must be nonnegative.", nameof(edges));
            }

            residual[2 * index] = new Edge(from, to, capacity, cost);
            residual[(2 * index) + 1] = new Edge(to, from, 0, -cost);
        }

        long flow = 0;
        long totalCost = 0;

        while (FindNegativeCycle(vertexCount, residual) is { } cycle)
        {
            totalCost += Push(residual, cycle, long.MaxValue).Cost;
        }

        while (flow < desiredFlow && FindShortestPath(vertexCount, residual, source, sink) is { } path)
        {
            var (amount, cost) = Push(residual, path, desiredFlow - flow);
            flow += amount;
            totalCost += cost;
        }

        return new MinCostFlowResult(flow, totalCost);
    }

    // Sends as much as fits, up to the limit, along the given residual edges.
    private static (long Amount, long Cost) Push(Edge[] residual, List<int> route, long limit)
    {
        var amount = Math.Min(limit, route.Min(index => residual[index].Capacity));
        foreach (var index in route)
        {
            residual[index].Capacity -= amount;
            residual[index ^ 1].Capacity += amount;
        }

        return (amount, amount * route.Sum(index => residual[index].Cost));
    }

    // Bellman-Ford from every vertex at once. A distance that still improves in the last of as many rounds as there
    // are vertices was reached through a negative cycle, which that many steps back are sure to enter.
    private static List<int>? FindNegativeCycle(int vertexCount, Edge[] residual)
    {
        var distance = new long[vertexCount];
        var arrival = new int[vertexCount];
        var improved = -1;

        for (var round = 0; round < vertexCount; round++)
        {
            improved = Relax(residual, distance, arrival);
            if (improved < 0)
            {
                return null;
            }
        }

        for (var step = 0; step < vertexCount; step++)
        {
            improved = residual[arrival[improved]].From;
        }

        return Trace(residual, arrival, improved, improved);
    }

    private static List<int>? FindShortestPath(int vertexCount, Edge[] residual, int source, int sink)
    {
        var distance = new long[vertexCount];
        var arrival = new int[vertexCount];
        Array.Fill(distance, long.MaxValue);
        distance[source] = 0;

        while (Relax(residual, distance, arrival) >= 0)
        {
        }

        return distance[sink] == long.MaxValue ? null : Trace(residual, arrival, source, sink);
    }

    // One round over every edge with room: the last vertex that came closer, or -1 when none did.
    private static int Relax(Edge[] residual, long[] distance, int[] arrival)
    {
        var improved = -1;
        for (var index = 0; index < residual.Length; index++)
        {
            var edge = residual[index];
            if (edge.Capacity > 0 && distance[edge.From] != long.MaxValue
                && distance[edge.From] + edge.Cost < distance[edge.To])
            {
                distance[edge.To] = distance[edge.From] + edge.Cost;
                arrival[edge.To] = index;
                improved = edge.To;
            }
        }

        return improved;
    }

    // The edges by which the end was reached, back to the start; a whole cycle when the two are one vertex.
    private static List<int> Trace(Edge[] residual, int[] arrival, int start, int end)
    {
        var route = new List<int>();
        var vertex = end;
        do
        {
            route.Add(arrival[vertex]);
            vertex = residual[arrival[vertex]].From;
        }
        while (vertex != start);

        return route;
    }

    private struct Edge(int from, int to, long capacity, long cost)
    {
        public readonly int From = from;
        public readonly int To = to;
        public readonly long Cost = cost;
        public long Capacity = capacity;
    }
}
