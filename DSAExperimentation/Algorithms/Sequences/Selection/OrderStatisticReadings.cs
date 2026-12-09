using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Algorithms.Sequences.Selection;

// The consumer the order-statistic contract is written for (program S): readings that use what
// IOrderStatisticSet promises and nothing more, run unchanged over the treap, the sorted array and the Fenwick
// counts. The running k-th smallest inserts each value and, once k distinct values are held, reads the k-th by
// Select; the ranks on arrival read, before each insert, how many distinct smaller values came earlier.
/// <summary>Readings of an order-statistic set that rely on its contract alone.</summary>
public static class OrderStatisticReadings
{
    /// <summary>The k-th smallest distinct value after each insertion that leaves at least k held.</summary>
    /// <typeparam name="TSet">The order-statistic set, which the values are inserted into.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="set">The set.</param>
    /// <param name="values">The values, in arrival order.</param>
    /// <param name="k">Which smallest, from 1.</param>
    /// <returns>One k-th smallest per insertion from the k-th distinct value on.</returns>
    public static List<TValue> RunningKthSmallest<TSet, TValue>(TSet set, IReadOnlyList<TValue> values, int k)
        where TSet : IOrderStatisticSet<TValue>
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(k);
        var answers = new List<TValue>();

        foreach (var value in values)
        {
            set.Insert(value);

            if (set.Count >= k)
            {
                answers.Add(set.Select(k - 1));
            }
        }

        return answers;
    }

    /// <summary>For each value, how many distinct smaller values arrived before it.</summary>
    /// <typeparam name="TSet">The order-statistic set, which the values are inserted into.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="set">The set.</param>
    /// <param name="values">The values, in arrival order.</param>
    /// <returns>Each value's rank among the distinct values before it.</returns>
    public static int[] RanksOnArrival<TSet, TValue>(TSet set, IReadOnlyList<TValue> values)
        where TSet : IOrderStatisticSet<TValue>
    {
        ArgumentNullException.ThrowIfNull(values);
        var ranks = new int[values.Count];

        for (var index = 0; index < ranks.Length; index++)
        {
            ranks[index] = set.RankOf(values[index]);
            set.Insert(values[index]);
        }

        return ranks;
    }
}
