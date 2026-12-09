namespace DSAExperimentation.DataStructures.Capabilities.Intervals;

// The interval-overlap question (program S): a growing collection of closed intervals, asked whether any of them
// shares a point with a given one - the question behind a calendar's double booking, a range module's coverage and
// a scheduler's conflict check. Its implementations run from a merged sorted array and an augmented search tree to
// coverage counts in any range-add structure and a scanned list, and differ only in cost.
//
// Laws: after Add(a, b), HasOverlap(c, d) is true exactly when some added [a, b] has a <= d and c <= b; adding never
// makes an overlap disappear. Intervals are closed and given start at or before end; what a reversed interval does
// is not part of the contract.
/// <summary>A growing collection of closed intervals, asked whether any overlaps a given one.</summary>
/// <typeparam name="TKey">The endpoint type.</typeparam>
public interface IIntervalOverlaps<TKey>
{
    /// <summary>Adds the closed interval [start, end].</summary>
    /// <param name="start">The first point.</param>
    /// <param name="end">The last point, at or after the first.</param>
    void Add(TKey start, TKey end);

    /// <summary>Whether any added interval shares a point with the closed interval [start, end].</summary>
    /// <param name="start">The first point.</param>
    /// <param name="end">The last point, at or after the first.</param>
    /// <returns>Whether an added interval overlaps it.</returns>
    bool HasOverlap(TKey start, TKey end);
}
