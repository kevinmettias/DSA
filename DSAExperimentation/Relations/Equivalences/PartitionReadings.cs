using DSAExperimentation.Relations.Equivalences;

namespace DSAExperimentation.Relations.Equivalences;

// The consumer the disjoint-sets contract is written for (program S): two readings that use what IDisjointSets
// promises and nothing more, written once and run unchanged over every implementation - the reachability
// partition, the union-find forest under any policies, quick-find and the hard-coded DisjointSet. The component
// count applies a script of unions and counts the elements that represent their own set; the first redundant edge
// unites edges in order and reports the first whose ends were already connected - the edge that closes a cycle.
/// <summary>Readings of a partition that rely on the disjoint-sets contract alone.</summary>
public static class PartitionReadings
{
    /// <summary>How many sets remain after applying unions.</summary>
    /// <typeparam name="TSets">The disjoint sets.</typeparam>
    /// <param name="sets">The sets, which the unions merge.</param>
    /// <param name="unions">The pairs to unite, in order.</param>
    /// <returns>The number of sets.</returns>
    public static int ComponentCountAfter<TSets>(TSets sets, IReadOnlyList<(int First, int Second)> unions)
        where TSets : IDisjointSets
    {
        ArgumentNullException.ThrowIfNull(unions);

        foreach (var (first, second) in unions)
        {
            sets.Union(first, second);
        }

        return SetCount(sets);
    }

    /// <summary>How many sets there are: the elements that represent their own.</summary>
    /// <typeparam name="TSets">The disjoint sets.</typeparam>
    /// <param name="sets">The sets.</param>
    /// <returns>The number of sets.</returns>
    public static int SetCount<TSets>(TSets sets)
        where TSets : IDisjointSets
    {
        var count = 0;

        for (var element = 0; element < sets.Count; element++)
        {
            if (sets.Find(element) == element)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>The index of the first edge whose ends are already connected when it is reached, or -1.</summary>
    /// <typeparam name="TSets">The disjoint sets.</typeparam>
    /// <param name="sets">The sets, which every earlier edge merges.</param>
    /// <param name="edges">The edges, in order.</param>
    /// <returns>The index of the edge that closes a cycle, or -1 when none does.</returns>
    public static int FirstRedundantEdge<TSets>(TSets sets, IReadOnlyList<(int First, int Second)> edges)
        where TSets : IDisjointSets
    {
        ArgumentNullException.ThrowIfNull(edges);

        for (var index = 0; index < edges.Count; index++)
        {
            var (first, second) = edges[index];

            if (sets.IsConnected(first, second))
            {
                return index;
            }

            sets.Union(first, second);
        }

        return -1;
    }
}
