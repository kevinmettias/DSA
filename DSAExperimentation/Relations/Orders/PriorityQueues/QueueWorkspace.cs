namespace DSAExperimentation.Relations.Orders.PriorityQueues;

// What every heap refuses, stated once: melding with nothing or with itself, and a position outside its tree.
internal static class QueueWorkspace
{
    internal const string SelfMeldMessage = "A heap cannot meld with itself.";
    internal const string PositionOutsideHeapMessage = "The position must lie inside the heap.";

    // Refuses to meld a queue with nothing or with itself.
    internal static void RequireAnother(object queue, object other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (ReferenceEquals(other, queue))
        {
            throw new ArgumentException(SelfMeldMessage, nameof(other));
        }
    }

    // Refuses a position outside a heap's complete tree, which ICompleteTreeHeap.ElementAt reads.
    internal static void RequirePosition(int position, int count)
    {
        if ((uint)position >= (uint)count)
        {
            throw new ArgumentOutOfRangeException(nameof(position), position, PositionOutsideHeapMessage);
        }
    }
}
