namespace DSAExperimentation.Relations.Orders.PriorityQueues;

// The refusals ARCHITECTURE's workspace rule asks of every caller-supplied queue, stated once: a search's
// frontier and a heap's buffer start empty, and a heap does not meld with itself. Each had been a private
// constant repeated in every file that refused it - the searches, the topological sort, branch and bound,
// the array heaps and the linked heaps - so the same sentence lived in eleven places.
internal static class QueueWorkspace
{
    internal const string FrontierNotEmptyMessage = "The frontier must start empty.";
    internal const string BufferNotEmptyMessage = "The heap's buffer must start empty.";
    internal const string SelfMeldMessage = "A heap cannot meld with itself.";
    internal const string PositionOutsideHeapMessage = "The position must lie inside the heap.";

    // Refuses a caller's frontier that already holds entries.
    internal static void RequireEmptyFrontier(int count, string parameterName)
    {
        if (count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, parameterName);
        }
    }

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
