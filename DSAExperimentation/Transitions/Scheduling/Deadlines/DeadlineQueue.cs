using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Transitions.Scheduling.Deadlines;

// The review's deadline-management family (the architecture review of 2026-12-04, its Mechanisms
// family) names three configurations: arbitrary deadlines on a heap, a fixed lifetime with monotonic
// time on a FIFO queue (ExpiringSet, LC 1797), and buckets for a bounded horizon. This is the first
// configuration: every item carries its own deadline, and a priority queue over (deadline, sequence)
// names the earliest due one in O(log n), where ExpiringSet's fixed lives stay O(1) amortized.
//
// Time is passed in, never read (§17.6c), and must not run backwards: a call naming an earlier moment
// than one before it is the caller's bug. An item is due when its deadline is not later than now, so
// an entry due at t is taken by any call at t or later. Scheduling is separate from taking: a
// deadline earlier than now schedules an already-due item rather than being refused.
/// <summary>A schedule of items with arbitrary deadlines, from which the earliest due item is taken first.</summary>
/// <typeparam name="TItem">The scheduled item's type.</typeparam>
public sealed class DeadlineQueue<TItem> : IDeadlineQueue<TItem>
{
    private readonly Heap<DeadlineEntry<TItem>, DeadlineOrder<TItem>> _entries = new();
    private long _nextSequence;
    private int _latest = int.MinValue;

    /// <summary>The number of items scheduled and not yet taken, due or not.</summary>
    public int Count => _entries.Count;

    /// <summary>Schedules an item to be due at a deadline, at a moment the caller names.</summary>
    /// <param name="item">The item to schedule.</param>
    /// <param name="deadline">The moment the item is due.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public void Schedule(TItem item, int deadline, int now)
    {
        Advance(now);
        _entries.Push(new DeadlineEntry<TItem>(item, deadline, _nextSequence++));
    }

    /// <summary>Takes the earliest item whose deadline has arrived.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <param name="item">The taken item when one is due; otherwise <c>default</c>.</param>
    /// <returns>true when an item was due and is now removed; false, changing nothing, when none is due.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryTake(int now, out TItem item)
    {
        Advance(now);

        if (!_entries.TryPeek(out var earliest) || earliest.Deadline > now)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        _entries.TryPop(out earliest);
        item = earliest.Item;
        return true;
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
