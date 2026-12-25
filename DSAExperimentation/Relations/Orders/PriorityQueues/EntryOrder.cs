namespace DSAExperimentation.Relations.Orders.PriorityQueues;

// An order on priorities lifted to the entries that carry them: which item an entry names never decides. A search's
// (vertex, distance) pairs, a window's (position, key) pairs and an indexed heap's (key, priority) pairs are all ranked
// this way, each under the order its caller chose.
/// <summary>A heap order on entries that reads their priorities alone.</summary>
/// <typeparam name="TItem">What an entry carries besides its priority.</typeparam>
/// <typeparam name="TPriority">The priority type.</typeparam>
/// <typeparam name="TOrder">The order on priorities.</typeparam>
public readonly struct EntryOrder<TItem, TPriority, TOrder> : IHeapOrder<(TItem Item, TPriority Priority)>
    where TOrder : struct, IHeapOrder<TPriority>
{
    /// <inheritdoc/>
    public static bool HasPriority((TItem Item, TPriority Priority) candidate, (TItem Item, TPriority Priority) incumbent) =>
        TOrder.HasPriority(candidate.Priority, incumbent.Priority);
}
