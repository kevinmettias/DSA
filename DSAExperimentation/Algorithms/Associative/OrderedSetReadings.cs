using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Algorithms.Associative;

// The consumer the removable ordered-set contract is written for (program S): the spread between the least and greatest
// value held as a stream of insertions and deletions arrives (as LC 2034's price tracker asks of its extremes) - written
// once against IRemovableOrderedSet and run unchanged over the search trees, the treaps, the skip list and the sorted
// array.
/// <summary>Readings of an insertion and deletion stream that rely on the removable ordered-set contract alone.</summary>
public static class OrderedSetReadings
{
    /// <summary>The greatest held value less the least after each operation, zero while the set is empty.</summary>
    /// <typeparam name="TSet">The ordered set, empty, which the stream runs against.</typeparam>
    /// <param name="set">The set.</param>
    /// <param name="operations">Each value and whether it is deleted rather than inserted.</param>
    /// <returns>One spread per operation.</returns>
    public static long[] SpreadsAfterEach<TSet>(TSet set, IReadOnlyList<(int Value, bool Deletes)> operations)
        where TSet : IRemovableOrderedSet<int>
    {
        ArgumentNullException.ThrowIfNull(operations);
        var spreads = new long[operations.Count];

        for (var position = 0; position < operations.Count; position++)
        {
            Apply(set, operations[position]);
            spreads[position] = SpreadOf(set);
        }

        return spreads;
    }

    private static void Apply<TSet>(TSet set, (int Value, bool Deletes) operation)
        where TSet : IRemovableOrderedSet<int>
    {
        if (operation.Deletes)
        {
            set.TryDelete(operation.Value);
            return;
        }

        set.Insert(operation.Value);
    }

    private static long SpreadOf<TSet>(TSet set)
        where TSet : IRemovableOrderedSet<int>
    {
        if (!set.TryGetMinimum(out var least) || !set.TryGetMaximum(out var greatest))
        {
            return 0;
        }

        return (long)greatest - least;
    }
}
