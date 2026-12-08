namespace DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

// The refusals ARCHITECTURE's workspace rule asks of every caller-supplied queue, stated once: a search's
// frontier and a heap's buffer start empty, and a heap does not meld with itself. Each had been a private
// constant repeated in every file that refused it - the searches, the topological sort, branch and bound,
// the array heaps and the linked heaps - so the same sentence lived in eleven places.
internal static class QueueWorkspace
{
    internal const string FrontierNotEmptyMessage = "The frontier must start empty.";
    internal const string BufferNotEmptyMessage = "The heap's buffer must start empty.";
    internal const string SelfMeldMessage = "A heap cannot meld with itself.";

    // Refuses a caller's frontier that already holds entries.
    internal static void RequireEmptyFrontier(int count, string parameterName)
    {
        if (count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, parameterName);
        }
    }
}
