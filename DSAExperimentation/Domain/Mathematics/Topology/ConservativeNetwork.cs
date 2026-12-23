namespace DSAExperimentation.Domain.Mathematics.Topology;

// One structural concept for electrical circuits, structural trusses, chemical reaction networks,
// hydraulic and power networks: a graph with a conservation law at every node (KCL, force balance,
// mass balance, flow conservation) and a cycle-space potential law (KVL, displacement compatibility).
/// <summary>Node conservation and cycle-potential laws on a conservative network graph.</summary>
public static class ConservativeNetwork
{
    /// <summary>The net inflow minus outflow at each node for the edge flows.</summary>
    /// <param name="vertexCount">The number of nodes.</param>
    /// <param name="edges">Directed edge flows (from, to, flow).</param>
    /// <returns>One imbalance per node.</returns>
    public static double[] Imbalances(
        int vertexCount, IReadOnlyList<(int From, int To, double Flow)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        var imbalances = new double[vertexCount];

        foreach (var (from, to, flow) in edges)
        {
            imbalances[from] -= flow;
            imbalances[to] += flow;
        }

        return imbalances;
    }

    /// <summary>Whether every node conserves flow: inflow equals outflow.</summary>
    /// <param name="vertexCount">The number of nodes.</param>
    /// <param name="edges">Directed edge flows.</param>
    /// <param name="tolerance">The allowed residual.</param>
    /// <returns>True when all imbalances vanish within tolerance.</returns>
    public static bool IsBalanced(
        int vertexCount, IReadOnlyList<(int From, int To, double Flow)> edges, double tolerance = 1e-9) =>
        Imbalances(vertexCount, edges).All(value => Math.Abs(value) <= tolerance);

    /// <summary>
    /// Checks whether the edge drops are a node potential difference, the cycle-space law: every cycle
    /// sums to zero. Edge drops are (from, to, drop) with drop = potential(from) - potential(to).
    /// </summary>
    /// <param name="vertexCount">The number of nodes.</param>
    /// <param name="edges">Edge potential drops.</param>
    /// <param name="tolerance">The allowed residual.</param>
    /// <returns>True when a consistent node potential exists.</returns>
    public static bool HasNodePotential(
        int vertexCount, IReadOnlyList<(int From, int To, double Drop)> edges, double tolerance = 1e-9)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        var potential = new double?[vertexCount];
        var adjacency = new List<(int To, double Drop)>[vertexCount];

        for (var node = 0; node < vertexCount; node++)
        {
            adjacency[node] = [];
        }

        foreach (var (from, to, drop) in edges)
        {
            adjacency[from].Add((to, drop));
            adjacency[to].Add((from, -drop));
        }

        for (var root = 0; root < vertexCount; root++)
        {
            if (potential[root].HasValue)
            {
                continue;
            }

            potential[root] = 0.0;
            var queue = new Queue<int>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                foreach (var (neighbor, drop) in adjacency[node])
                {
                    var expected = potential[node]!.Value - drop;
                    if (!potential[neighbor].HasValue)
                    {
                        potential[neighbor] = expected;
                        queue.Enqueue(neighbor);
                    }
                    else if (Math.Abs(potential[neighbor]!.Value - expected) > tolerance)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
}
