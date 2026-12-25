namespace DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

// An ordered set holds no two members that compare equal, and two keys of a queue may have equal priorities. So an entry
// also says when it entered, and no two entries of one queue ever compare equal. The key takes no part in it.
/// <summary>A key in a queue kept as an ordered set: ranked by its priority, and among equals by when it entered.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TPriority">The priority type.</typeparam>
/// <typeparam name="TOrder">Which priority comes first.</typeparam>
/// <param name="Key">The key.</param>
/// <param name="Priority">The key's priority.</param>
/// <param name="Arrival">How many entries entered the queue before this one.</param>
public readonly record struct QueuedEntry<TKey, TPriority, TOrder>(TKey Key, TPriority Priority, long Arrival)
    : IComparable<QueuedEntry<TKey, TPriority, TOrder>>
    where TOrder : struct, IHeapOrder<TPriority>
{
    /// <inheritdoc/>
    public int CompareTo(QueuedEntry<TKey, TPriority, TOrder> other)
    {
        if (TOrder.HasPriority(Priority, other.Priority))
        {
            return -1;
        }

        return TOrder.HasPriority(other.Priority, Priority) ? 1 : Arrival.CompareTo(other.Arrival);
    }
}
