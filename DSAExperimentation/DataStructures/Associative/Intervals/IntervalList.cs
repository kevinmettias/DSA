using DSAExperimentation.DataStructures.Capabilities.Intervals;

namespace DSAExperimentation.DataStructures.Associative.Intervals;

// The problem-minimal interval collection (program S, rung 7; IIntervalOverlaps): the intervals kept in the order
// they came, unmerged and unsorted, and an overlap question every interval checked in turn - O(1) to add, O(n) to
// ask, no ordering beyond the comparer's. What wins when the intervals are few.
/// <summary>Closed intervals kept in arrival order, an overlap question answered by checking each.</summary>
/// <typeparam name="TKey">The endpoint type.</typeparam>
public sealed class IntervalList<TKey> : IIntervalOverlaps<TKey>
{
    private readonly List<(TKey Start, TKey End)> _intervals = [];
    private readonly IComparer<TKey> _comparer;

    /// <summary>The number of intervals added.</summary>
    public int Count => _intervals.Count;

    /// <summary>Builds an empty list ordered by the default comparer.</summary>
    public IntervalList()
        : this(Comparer<TKey>.Default)
    {
    }

    /// <summary>Builds an empty list ordered by a comparer.</summary>
    /// <param name="comparer">The endpoints' order.</param>
    public IntervalList(IComparer<TKey> comparer) => _comparer = comparer;

    /// <inheritdoc/>
    public void Add(TKey start, TKey end) => _intervals.Add((start, end));

    /// <inheritdoc/>
    public bool HasOverlap(TKey start, TKey end) => _intervals.Exists(interval => IsOverlapping(interval, start, end));

    // Closed intervals overlap when each starts no later than the other ends.
    private bool IsOverlapping((TKey Start, TKey End) interval, TKey start, TKey end) =>
        _comparer.Compare(interval.Start, end) <= 0 && _comparer.Compare(start, interval.End) <= 0;
}
