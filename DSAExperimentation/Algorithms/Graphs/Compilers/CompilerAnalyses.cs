namespace DSAExperimentation.Algorithms.Graphs.Compilers;

/// <summary>Dominator sets, immediate dominators and dominance frontiers for finite CFGs.</summary>
public static class Dominators
{
    /// <summary>Computes the dominator set of each node from entry 0.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges (from, to).</param>
    /// <returns>One bitset (ulong) per node for small CFGs up to 64 nodes.</returns>
    public static ulong[] Compute(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        if (nodeCount > 64)
        {
            throw new ArgumentOutOfRangeException(nameof(nodeCount));
        }

        var all = nodeCount == 64 ? ulong.MaxValue : (1UL << nodeCount) - 1;
        var dominators = new ulong[nodeCount];
        Array.Fill(dominators, all);
        dominators[0] = 1UL;
        var predecessors = Predecessors(nodeCount, edges);
        var changed = true;

        while (changed)
        {
            changed = false;

            for (var node = 1; node < nodeCount; node++)
            {
                ulong intersection = all;

                foreach (var predecessor in predecessors[node])
                {
                    intersection &= dominators[predecessor];
                }

                var updated = intersection | (1UL << node);

                if (updated != dominators[node])
                {
                    dominators[node] = updated;
                    changed = true;
                }
            }
        }

        return dominators;
    }

    /// <summary>Computes immediate dominators for each node, with -1 for the entry.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <returns>The immediate dominator per node.</returns>
    public static int[] ImmediateDominators(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var dominators = Compute(nodeCount, edges);
        var immediate = Enumerable.Repeat(-1, nodeCount).ToArray();

        for (var node = 1; node < nodeCount; node++)
        {
            var candidates = dominators[node] & ~(1UL << node);
            var best = -1;
            var bestSize = -1;

            for (var candidate = 0; candidate < nodeCount; candidate++)
            {
                if ((candidates & (1UL << candidate)) == 0)
                {
                    continue;
                }

                var size = System.Numerics.BitOperations.PopCount(dominators[candidate]);

                if (size > bestSize)
                {
                    bestSize = size;
                    best = candidate;
                }
            }

            immediate[node] = best;
        }

        return immediate;
    }

    /// <summary>Computes dominance frontiers for all nodes.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <returns>One frontier bitset per node.</returns>
    public static ulong[] DominanceFrontiers(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var dominators = Compute(nodeCount, edges);
        var immediate = ImmediateDominators(nodeCount, edges);
        var frontiers = new ulong[nodeCount];
        var predecessors = Predecessors(nodeCount, edges);

        for (var node = 0; node < nodeCount; node++)
        {
            if (predecessors[node].Count < 2)
            {
                continue;
            }

            foreach (var predecessor in predecessors[node])
            {
                var runner = predecessor;

                while (runner >= 0 && runner != immediate[node])
                {
                    frontiers[runner] |= 1UL << node;
                    runner = immediate[runner];
                }
            }
        }

        return frontiers;
    }

    private static List<int>[] Predecessors(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var predecessors = new List<int>[nodeCount];

        for (var node = 0; node < nodeCount; node++)
        {
            predecessors[node] = [];
        }

        foreach (var (from, to) in edges)
        {
            predecessors[to].Add(from);
        }

        return predecessors;
    }
}

/// <summary>Reaching-definitions dataflow analysis as a least fixed point.</summary>
public static class ReachingDefinitions
{
    /// <summary>Computes reaching-definition bitsets for a small set of definition bits per node.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <param name="generated">Definitions generated at each node.</param>
    /// <param name="killed">Definitions killed at each node.</param>
    /// <returns>The least fixed-point reaching definitions.</returns>
    public static ulong[] Analyze(
        int nodeCount,
        IReadOnlyList<(int From, int To)> edges,
        IReadOnlyList<ulong> generated,
        IReadOnlyList<ulong> killed)
    {
        var predecessors = new List<int>[nodeCount];

        for (var node = 0; node < nodeCount; node++)
        {
            predecessors[node] = [];
        }

        foreach (var (from, to) in edges)
        {
            predecessors[to].Add(from);
        }

        var incoming = new ulong[nodeCount];
        var changed = true;

        while (changed)
        {
            changed = false;

            for (var node = 0; node < nodeCount; node++)
            {
                var input = 0UL;

                foreach (var predecessor in predecessors[node])
                {
                    input |= incoming[predecessor];
                }

                var updated = (input & ~killed[node]) | generated[node];

                if (updated != incoming[node])
                {
                    incoming[node] = updated;
                    changed = true;
                }
            }
        }

        return incoming;
    }
}

/// <summary>Deadlock detection as directed-cycle reachability over a resource allocation graph.</summary>
public static class DeadlockDetection
{
    /// <summary>Says whether a cycle exists in the wait-for graph, indicating deadlock.</summary>
    /// <param name="nodeCount">The number of processes/resources.</param>
    /// <param name="edges">Directed wait-for edges (from, to).</param>
    /// <returns>True when a cycle exists.</returns>
    public static bool HasDeadlock(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var adjacency = new List<int>[nodeCount];

        for (var node = 0; node < nodeCount; node++)
        {
            adjacency[node] = [];
        }

        foreach (var (from, to) in edges)
        {
            adjacency[from].Add(to);
        }

        var state = new int[nodeCount];

        for (var node = 0; node < nodeCount; node++)
        {
            if (state[node] == 0 && HasCycle(node, adjacency, state))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasCycle(int node, List<int>[] adjacency, int[] state)
    {
        state[node] = 1;

        foreach (var next in adjacency[node])
        {
            if (state[next] == 1 || (state[next] == 0 && HasCycle(next, adjacency, state)))
            {
                return true;
            }
        }

        state[node] = 2;
        return false;
    }
}
