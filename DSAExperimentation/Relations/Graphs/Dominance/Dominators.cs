namespace DSAExperimentation.Relations.Graphs.Dominance;

// A node dominates another when every way from the entry to that one passes it. The sets here come straight from that: a
// node is dominated by itself and by what dominates every node before it, so they are the largest sets for which this
// holds, found by taking away until nothing changes. LengauerTarjan finds the nearest dominators much faster by another way.
/// <summary>Dominator sets, immediate dominators and dominance frontiers for finite CFGs.</summary>
public static class Dominators
{
    /// <summary>Computes the dominator set of each node from entry 0.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges (from, to).</param>
    /// <returns>The dominators per node, itself included; none for a node the entry does not reach.</returns>
    public static IReadOnlySet<int>[] Compute(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var predecessors = Predecessors(nodeCount, edges);
        var dominators = new HashSet<int>?[nodeCount];
        var changed = nodeCount > 0;

        if (changed)
        {
            dominators[0] = [0];
        }

        while (changed)
        {
            changed = false;

            for (var node = 1; node < nodeCount; node++)
            {
                // A node before this one without a set yet takes nothing away.
                var known = predecessors[node].Select(before => dominators[before]).OfType<HashSet<int>>().ToArray();

                if (known.Length == 0)
                {
                    continue;
                }

                var shared = known[0].ToHashSet();

                foreach (var other in known.Skip(1))
                {
                    shared.IntersectWith(other);
                }

                shared.Add(node);

                if (dominators[node]?.Count != shared.Count)
                {
                    dominators[node] = shared;
                    changed = true;
                }
            }
        }

        return [.. dominators.Select(set => set ?? [])];
    }

    /// <summary>Computes immediate dominators for each node.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <returns>The immediate dominator per node, with -1 for the entry and unreachable nodes.</returns>
    public static int[] ImmediateDominators(int nodeCount, IReadOnlyList<(int From, int To)> edges) =>
        ImmediateDominators(Compute(nodeCount, edges));

    // The dominators of a node dominate each other in a row, so the nearest is the one with the most dominators itself.
    private static int[] ImmediateDominators(IReadOnlySet<int>[] dominators) =>
        [.. dominators.Select((set, node) => set.Where(other => other != node).DefaultIfEmpty(-1).MaxBy(other => other < 0 ? 0 : dominators[other].Count))];

    /// <summary>Computes dominance frontiers for all nodes: the first nodes on every way that a node no longer dominates.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <returns>The frontier per node.</returns>
    public static IReadOnlySet<int>[] DominanceFrontiers(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        var dominators = Compute(nodeCount, edges);
        var immediate = ImmediateDominators(dominators);
        var frontiers = Enumerable.Range(0, nodeCount).Select(_ => new HashSet<int>()).ToArray();

        foreach (var (from, to) in edges.Where(edge => dominators[edge.From].Count > 0))
        {
            for (var runner = from; runner >= 0 && runner != immediate[to]; runner = immediate[runner])
            {
                frontiers[runner].Add(to);
            }
        }

        return frontiers;
    }

    internal static List<int>[] Predecessors(int nodeCount, IReadOnlyList<(int From, int To)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(nodeCount);
        ArgumentNullException.ThrowIfNull(edges);
        var predecessors = Enumerable.Range(0, nodeCount).Select(_ => new List<int>()).ToArray();

        foreach (var (from, to) in edges)
        {
            if (from < 0 || from >= nodeCount || to < 0 || to >= nodeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edges));
            }

            predecessors[to].Add(from);
        }

        return predecessors;
    }
}
