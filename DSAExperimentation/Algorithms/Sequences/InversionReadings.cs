using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Algorithms.Sequences;

// The consumer the point-add contract is written for (program S): how many smaller values follow each value (LC 315,
// count of smaller numbers after self) - the values ranked, then read right to left, each asking how many smaller
// ranks were counted already and counting its own. Written once against IPointAddRangeQuery over the ranks and run
// unchanged over the Fenwick trees, any point-assign tree made to accumulate, the square-root blocks and the array.
/// <summary>Readings of a sequence that rely on the point-add contract alone.</summary>
public static class InversionReadings
{
    /// <summary>For each value, how many values after it are smaller.</summary>
    /// <typeparam name="TCounts">The point-add range query the rank counts are kept in.</typeparam>
    /// <param name="values">The values.</param>
    /// <param name="buildCounts">Builds a point-add range query of zero counts over a number of ranks.</param>
    /// <returns>Each value's count of smaller values after it.</returns>
    public static int[] SmallerAfterEach<TCounts>(IReadOnlyList<int> values, Func<int, TCounts> buildCounts)
        where TCounts : IPointAddRangeQuery<int>
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(buildCounts);
        int[] ranks = [.. values.Distinct().Order()];
        var rankCount = Math.Max(1, ranks.Length);
        var counts = buildCounts(rankCount);
        var smaller = new int[values.Count];

        for (var index = values.Count - 1; index >= 0; index--)
        {
            var rank = Array.BinarySearch(ranks, values[index]);
            smaller[index] = rank == 0 ? 0 : counts.Query(0, rank - 1);
            counts.Add(rank, 1);
        }

        return smaller;
    }
}
