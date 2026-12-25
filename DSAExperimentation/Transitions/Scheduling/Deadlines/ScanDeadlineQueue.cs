using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Transitions.Scheduling.Deadlines;

// A deadline schedule in nothing but a list (program S; the problem-minimal arm of IDeadlineQueue): scheduling appends,
// and taking scans for the earliest deadline, the first scheduled among equals, removing it if it is due - O(1) to
// schedule and O(n) to take, with no heap and no ring of buckets.
/// <summary>A schedule of items with deadlines, taken earliest due first, kept in a scanned list.</summary>
/// <typeparam name="TItem">The scheduled item's type.</typeparam>
public sealed class ScanDeadlineQueue<TItem> : IDeadlineQueue<TItem>
{
    // The position EarliestPosition reports when the list is empty.
    private const int NoEntry = -1;

    private readonly List<(TItem Item, int Deadline)> _entries = [];
    private int _latest = int.MinValue;

    /// <inheritdoc/>
    public int Count => _entries.Count;

    /// <inheritdoc/>
    public void Schedule(TItem item, int deadline, int now)
    {
        Advance(now);
        _entries.Add((item, deadline));
    }

    /// <inheritdoc/>
    public bool TryTake(int now, out TItem item)
    {
        Advance(now);
        var earliest = EarliestPosition();

        if (earliest == NoEntry || _entries[earliest].Deadline > now)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = _entries[earliest].Item;
        _entries.RemoveAt(earliest);
        return true;
    }

    // The position of the earliest deadline, the first appended among equals. Entries keep their scheduling order, so
    // the first strictly earlier deadline found wins.
    private int EarliestPosition()
    {
        if (_entries.Count == 0)
        {
            return NoEntry;
        }

        var earliest = 0;

        for (var position = 1; position < _entries.Count; position++)
        {
            if (_entries[position].Deadline < _entries[earliest].Deadline)
            {
                earliest = position;
            }
        }

        return earliest;
    }

    private void Advance(int now)
    {
        if (now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, TimedConstants.TimeRunsBackwardsMessage);
        }

        _latest = now;
    }
}
