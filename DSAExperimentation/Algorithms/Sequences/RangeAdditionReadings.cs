using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Algorithms.Sequences;

// The consumer the range-add contract is written for (program S): each position's total after a batch of range
// additions (LC 1109, corporate flight bookings; LC 370, range addition), read from IRangeAddRangeQuery alone, so it
// runs unchanged over the range Fenwick tree, the lazy segment tree, the difference trees under any point-add
// structure, the dedicated sum tree and the plain array.
/// <summary>Readings of a sequence that rely on the range-add contract alone.</summary>
public static class RangeAdditionReadings
{
    /// <summary>Each position's value after applying range additions.</summary>
    /// <typeparam name="TRanges">The range-add range query, which the additions change.</typeparam>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <param name="ranges">The sequence.</param>
    /// <param name="additions">The inclusive ranges and their deltas, in order.</param>
    /// <returns>Each position's value.</returns>
    public static Element[] TotalsAfter<TRanges, Element>(TRanges ranges, IEnumerable<(int Left, int Right, Element Delta)> additions)
        where TRanges : IRangeAddRangeQuery<Element>
    {
        ArgumentNullException.ThrowIfNull(additions);

        foreach (var (left, right, delta) in additions)
        {
            ranges.RangeAdd(left, right, delta);
        }

        var totals = new Element[ranges.Count];

        for (var index = 0; index < totals.Length; index++)
        {
            totals[index] = ranges.Query(index, index);
        }

        return totals;
    }
}
