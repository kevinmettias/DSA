namespace DSAExperimentation.Transitions.Scheduling.Deadlines;

// The consumer the deadline contract is written for (program S), kept beside the mechanisms because the Algorithms tier
// may not read Mechanisms: a timer service - before each schedule every timer due at that moment fires, and at the end
// every remaining timer fires at the latest deadline - written once against IDeadlineQueue and run unchanged over the
// binary heap, any priority queue, the ring of buckets and the scanned list. No timer is due before the moment it is
// scheduled, so the timers fire in deadline order, scheduling order breaking ties, whether the due ones fire before or
// after each schedule; firing before keeps the queue holding only timers still pending, which is the cost measured.
/// <summary>Readings of a timer script that rely on the deadline contract alone.</summary>
public static class DeadlineReadings
{
    /// <summary>The timers in the order they fire.</summary>
    /// <typeparam name="TQueue">The deadline queue, empty, which the timers are scheduled in.</typeparam>
    /// <typeparam name="TItem">The timer type.</typeparam>
    /// <param name="queue">The queue.</param>
    /// <param name="timers">Each timer, its deadline and the moment it is scheduled, moments nondecreasing and no
    /// deadline before its moment.</param>
    /// <returns>Every timer, in the order it fired.</returns>
    public static List<TItem> FiredOf<TQueue, TItem>(TQueue queue, IReadOnlyList<(TItem Item, int Deadline, int Now)> timers)
        where TQueue : IDeadlineQueue<TItem>
    {
        ArgumentNullException.ThrowIfNull(timers);
        var fired = new List<TItem>();
        var latest = int.MinValue;

        foreach (var (item, deadline, now) in timers)
        {
            FireDue(queue, now, fired);
            queue.Schedule(item, deadline, now);
            latest = Math.Max(latest, deadline);
        }

        FireDue(queue, latest, fired);
        return fired;
    }

    private static void FireDue<TQueue, TItem>(TQueue queue, int now, List<TItem> fired)
        where TQueue : IDeadlineQueue<TItem>
    {
        while (queue.TryTake(now, out var item))
        {
            fired.Add(item);
        }
    }
}
