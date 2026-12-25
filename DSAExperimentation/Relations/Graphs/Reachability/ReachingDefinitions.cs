using DSAExperimentation.Relations.Graphs.Dominance;

namespace DSAExperimentation.Relations.Graphs.Reachability;

/// <summary>Reaching-definitions dataflow analysis as a least fixed point.</summary>
public static class ReachingDefinitions
{
    /// <summary>Finds the definitions that hold when each node is left: made there, or reaching it and not killed.</summary>
    /// <param name="nodeCount">The number of CFG nodes.</param>
    /// <param name="edges">Directed CFG edges.</param>
    /// <param name="generated">The definitions made at each node, by any numbers.</param>
    /// <param name="killed">The definitions each node ends.</param>
    /// <returns>The smallest sets for which this holds, one per node.</returns>
    public static IReadOnlySet<int>[] Analyze(
        int nodeCount,
        IReadOnlyList<(int From, int To)> edges,
        IReadOnlyList<IReadOnlyCollection<int>> generated,
        IReadOnlyList<IReadOnlyCollection<int>> killed)
    {
        ArgumentNullException.ThrowIfNull(generated);
        ArgumentNullException.ThrowIfNull(killed);
        var predecessors = Dominators.Predecessors(nodeCount, edges);
        var leaving = generated.Take(nodeCount).Select(made => made.ToHashSet()).ToArray();

        // Definitions only spread, so a node has news exactly when its set grows.
        for (var changed = true; changed;)
        {
            changed = false;

            for (var node = 0; node < nodeCount; node++)
            {
                var before = leaving[node].Count;
                leaving[node].UnionWith(predecessors[node].SelectMany(other => leaving[other]).Except(killed[node]).ToArray());
                changed |= leaving[node].Count > before;
            }
        }

        return leaving;
    }
}
