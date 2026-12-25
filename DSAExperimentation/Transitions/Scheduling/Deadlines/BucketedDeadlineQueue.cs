using DSAExperimentation.Transitions.Retention.Expiry;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Transitions.Scheduling.Deadlines;

// The review's deadline family (the architecture review of 2026-12-04, its Mechanisms family), its
// bucketed configuration: a deadline must lie inside a bounded horizon, and a ring of one bucket per
// moment in that horizon turns scheduling and taking into O(1) amortized work, where DeadlineQueue
// pays O(log n) per operation but accepts any deadline.
//
// The ring's capacity is the horizon plus one, so the pending items' deadlines - all inside the
// horizon of the moment they were scheduled - occupy distinct bucket indices: two can share one only
// by differing by a whole capacity, which the horizon forbids. Taking sweeps the ring's buckets in
// time order, at most one full ring per call however far the caller jumps, and hands the items to a
// ready queue in deadline order; scheduling an item due at the current moment puts it straight into
// that queue, since the current bucket has already been swept.
/// <summary>A schedule of items with deadlines inside a bounded horizon, taken earliest due first in amortized constant time.</summary>
/// <typeparam name="TItem">The scheduled item's type.</typeparam>
public sealed class BucketedDeadlineQueue<TItem> : IDeadlineQueue<TItem>
{
    private const string BeforeNowMessage = "A deadline must not precede the time it is scheduled at.";
    private const string BeyondHorizonMessage = "A deadline must lie inside the queue's horizon.";

    private readonly Queue<TItem>[] _buckets;
    private readonly Queue<TItem> _ready = new();
    private readonly int _horizon;
    private readonly int _capacity;
    private int _latest = int.MinValue;
    private int _pending;

    /// <summary>Creates an empty queue whose deadlines may lie at most a given distance ahead.</summary>
    /// <param name="horizon">How far ahead of the scheduling moment a deadline may lie, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="horizon"/> is below 1.</exception>
    public BucketedDeadlineQueue(int horizon)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(horizon, 1);
        _horizon = horizon;
        _capacity = horizon + 1;
        _buckets = new Queue<TItem>[_capacity];

        for (var index = 0; index < _capacity; index++)
        {
            _buckets[index] = new Queue<TItem>();
        }
    }

    /// <summary>The number of items scheduled and not yet taken, due or not.</summary>
    public int Count => _pending;

    /// <summary>Schedules an item to be due at a deadline inside the queue's horizon.</summary>
    /// <param name="item">The item to schedule.</param>
    /// <param name="deadline">The moment the item is due, no earlier than <paramref name="now"/> and at most the horizon ahead.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="now"/> is earlier than a time named before, <paramref name="deadline"/> precedes
    /// <paramref name="now"/>, or it lies beyond the horizon.
    /// </exception>
    public void Schedule(TItem item, int deadline, int now)
    {
        Advance(now);

        if (deadline < now)
        {
            throw new ArgumentOutOfRangeException(nameof(deadline), deadline, BeforeNowMessage);
        }

        if ((long)deadline > (long)now + _horizon)
        {
            throw new ArgumentOutOfRangeException(nameof(deadline), deadline, BeyondHorizonMessage);
        }

        if (deadline == now)
        {
            _ready.Enqueue(item);
        }
        else
        {
            _buckets[BucketOf(deadline)].Enqueue(item);
        }

        _pending++;
    }

    /// <summary>Takes the earliest item whose deadline has arrived.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <param name="item">The taken item when one is due; otherwise <c>default</c>.</param>
    /// <returns>true when an item was due and is now removed; false, changing nothing, when none is due.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryTake(int now, out TItem item)
    {
        Advance(now);

        if (!_ready.TryDequeue(out var ready))
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = ready!;
        _pending--;
        return true;
    }

    // Sweeps the buckets for the moments between the last one processed and now, in time order, at
    // most one full ring per call: every pending deadline lies within one horizon of the last moment,
    // so a fuller sweep than the ring would only re-read empty buckets.
    private void Advance(int now)
    {
        if (now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, TimedConstants.TimeRunsBackwardsMessage);
        }

        var end = Math.Min((long)now, (long)_latest + _capacity);

        for (var moment = (long)_latest + 1; moment <= end; moment++)
        {
            var bucket = _buckets[BucketOf(moment)];

            while (bucket.TryDequeue(out var item))
            {
                _ready.Enqueue(item);
            }
        }

        _latest = now;
    }

    private int BucketOf(long moment) => (int)LeastResidue.Of(moment, _capacity);
}
