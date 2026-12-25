namespace DSAExperimentation.Transitions.Scheduling.Deadlines;

// The review's deadline family (the architecture review of 2026-12-04, its Mechanisms family) holds
// several configurations of one relation: items scheduled for a moment and taken once that moment
// arrives, with time passed in rather than read. The heap configuration (DeadlineQueue) accepts any
// deadline; the bucketed configuration (BucketedDeadlineQueue) accepts only a bounded horizon and
// pays O(1) amortized for it. An algorithm written against this contract works over either, and each
// type states the deadlines its own configuration supports.
/// <summary>A schedule of items by deadline, from which items are taken once they are due.</summary>
/// <typeparam name="TItem">The scheduled item's type.</typeparam>
public interface IDeadlineQueue<TItem>
{
    /// <summary>The number of items scheduled and not yet taken, due or not.</summary>
    int Count { get; }

    /// <summary>Schedules an item to be due at a deadline, at a moment the caller names.</summary>
    /// <param name="item">The item to schedule.</param>
    /// <param name="deadline">The moment the item is due.</param>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="now"/> is earlier than a time named before, or the configuration does not
    /// accept <paramref name="deadline"/>.
    /// </exception>
    void Schedule(TItem item, int deadline, int now);

    /// <summary>Takes the earliest item whose deadline has arrived.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <param name="item">The taken item when one is due; otherwise <c>default</c>.</param>
    /// <returns>true when an item was due and is now removed; false, changing nothing, when none is due.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    bool TryTake(int now, out TItem item);
}
