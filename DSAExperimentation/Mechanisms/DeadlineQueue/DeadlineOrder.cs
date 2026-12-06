using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.Mechanisms.DeadlineQueue;

// The heap ordering of scheduled items: the earliest deadline has priority, and equal deadlines
// leave in scheduling order. It implements the heap's own order contract as a client, the way
// ByPriorityOrder does for Dijkstra's frontier, so the priority queue needs no special case for
// deadlines.
/// <summary>Orders scheduled items by deadline, then by scheduling sequence.</summary>
/// <typeparam name="TItem">The scheduled item's type.</typeparam>
public readonly struct DeadlineOrder<TItem> : IHeapOrder<DeadlineEntry<TItem>>
{
    /// <summary>Says whether the candidate is due before the incumbent.</summary>
    /// <param name="candidate">The item being considered.</param>
    /// <param name="incumbent">The item it is compared against.</param>
    /// <returns>true when the candidate's deadline is earlier, or equal with an earlier sequence.</returns>
    public static bool HasPriority(DeadlineEntry<TItem> candidate, DeadlineEntry<TItem> incumbent) =>
        candidate.Deadline < incumbent.Deadline
        || (candidate.Deadline == incumbent.Deadline && candidate.Sequence < incumbent.Sequence);
}
