using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Transitions.Scheduling.Deadlines;

// A deadline schedule over any priority queue (program S; the general arm of IDeadlineQueue): the entries DeadlineQueue
// keeps in the library's binary heap, kept in whichever IPriorityQueue is injected under the same DeadlineOrder -
// earliest deadline first, insertion order breaking ties - so the priority-queue family's pairing, skew and binomial
// heaps become the deadline family's configurations. DeadlineQueue is this arm with the heap fixed.
/// <summary>A schedule of items with deadlines, taken earliest due first, kept in any priority queue.</summary>
/// <typeparam name="TItem">The scheduled item's type.</typeparam>
/// <typeparam name="TQueue">The priority queue holding the entries.</typeparam>
public sealed class PriorityDeadlineQueue<TItem, TQueue> : IDeadlineQueue<TItem>
    where TQueue : class, IPriorityQueue<DeadlineEntry<TItem>, DeadlineOrder<TItem>>
{
    private const string NotEmptyMessage = "The priority queue must start empty.";

    private readonly TQueue _entries;
    private long _nextSequence;
    private int _latest = int.MinValue;

    /// <inheritdoc/>
    public int Count => _entries.Count;

    /// <summary>Creates an empty schedule over an empty priority queue.</summary>
    /// <param name="entries">The priority queue the entries are kept in, empty.</param>
    /// <exception cref="ArgumentException"><paramref name="entries"/> is not empty.</exception>
    public PriorityDeadlineQueue(TQueue entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        if (entries.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(entries));
        }

        _entries = entries;
    }

    /// <inheritdoc/>
    public void Schedule(TItem item, int deadline, int now)
    {
        Advance(now);
        _entries.Push(new DeadlineEntry<TItem>(item, deadline, _nextSequence++));
    }

    /// <inheritdoc/>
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
