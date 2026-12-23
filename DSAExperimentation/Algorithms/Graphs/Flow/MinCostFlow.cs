namespace DSAExperimentation.Algorithms.Graphs.Flow;

/// <summary>The flow and cost of a minimum-cost flow.</summary>
/// <param name="Flow">The total flow sent.</param>
/// <param name="Cost">The total cost paid.</param>
public sealed record MinCostFlowResult(long Flow, long Cost);

/// <summary>Successive shortest-augmenting-path minimum-cost flow.</summary>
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

        var residual = new List<Edge>();
        foreach (var (from, to, capacity, cost) in edges)
        {
            if (capacity < 0)
            {
                throw new ArgumentException("Capacity must be nonnegative.", nameof(edges));
            }

            residual.Add(new Edge(from, to, capacity, cost));
            residual.Add(new Edge(to, from, 0, -cost));
        }

        long flow = 0;
        long totalCost = 0;

        while (flow < desiredFlow)
        {
            var distance = new long[vertexCount];
            var previous = new int[vertexCount];
            var previousEdge = new int[vertexCount];
            Array.Fill(distance, long.MaxValue);
            distance[source] = 0;

            for (var pass = 0; pass < vertexCount - 1; pass++)
            {
                var changed = false;
                for (var index = 0; index < residual.Count; index++)
                {
                    var edge = residual[index];
                    if (edge.Capacity <= 0 || distance[edge.From] == long.MaxValue)
                    {
                        continue;
                    }

                    var candidate = distance[edge.From] + edge.Cost;
                    if (candidate < distance[edge.To])
                    {
                        distance[edge.To] = candidate;
                        previous[edge.To] = edge.From;
                        previousEdge[edge.To] = index;
                        changed = true;
                    }
                }

                if (!changed)
                {
                    break;
                }
            }

            if (distance[sink] == long.MaxValue)
            {
                break;
            }

            var augment = desiredFlow - flow;
            for (var vertex = sink; vertex != source; vertex = previous[vertex])
            {
                augment = Math.Min(augment, residual[previousEdge[vertex]].Capacity);
            }

            for (var vertex = sink; vertex != source; vertex = previous[vertex])
            {
                var edgeIndex = previousEdge[vertex];
                var edge = residual[edgeIndex];
                residual[edgeIndex] = edge with { Capacity = edge.Capacity - augment };
                var reverse = residual.FindIndex(candidate => candidate.From == edge.To && candidate.To == edge.From && candidate.Cost == -edge.Cost);
                if (reverse >= 0)
                {
                    residual[reverse] = residual[reverse] with { Capacity = residual[reverse].Capacity + augment };
                }
            }

            flow += augment;
            totalCost += augment * distance[sink];
        }

        return new MinCostFlowResult(flow, totalCost);
    }

    private readonly record struct Edge(int From, int To, long Capacity, long Cost);
}
