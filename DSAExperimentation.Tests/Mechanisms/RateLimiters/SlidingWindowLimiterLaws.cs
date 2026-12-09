using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Mechanisms.RateLimiters;

namespace DSAExperimentation.Tests.Mechanisms.RateLimiters;

// The sliding-window configurations, each running SlidingWindowLimiterLawTests (program S): the ring of per-moment slots,
// summed on each call or kept as a running total,
// and the log of admission moments in three bounded queues - the fixed array, the bounded deque restricted to a queue,
// and the linked queue with a cap.
public static partial class SlidingWindowLimiterLaws
{
    /// <summary>The ring of one slot per moment in the window.</summary>
    public sealed class Ring : SlidingWindowLimiterLawTests<SlidingWindowLimiter>
    {
        protected override SlidingWindowLimiter Create(int limit, int windowLength) => new(limit, windowLength);
    }

    /// <summary>The ring with its window's admissions kept as a running total.</summary>
    public sealed class RunningTotalRing : SlidingWindowLimiterLawTests<RunningTotalRingLimiter>
    {
        protected override RunningTotalRingLimiter Create(int limit, int windowLength) => new(limit, windowLength);
    }

    /// <summary>The log in the fixed-array bounded queue.</summary>
    public sealed class LogInFixedArray : SlidingWindowLimiterLawTests<SlidingWindowLogLimiter<BoundedQueue<int>>>
    {
        protected override SlidingWindowLogLimiter<BoundedQueue<int>> Create(int limit, int windowLength) => new(new BoundedQueue<int>(limit), windowLength);
    }

    /// <summary>The log in the bounded deque restricted to a queue.</summary>
    public sealed class LogInBoundedDeque : SlidingWindowLimiterLawTests<SlidingWindowLogLimiter<BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>>>
    {
        protected override SlidingWindowLogLimiter<BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>> Create(int limit, int windowLength) =>
            new(new BoundedDequeAsBoundedQueue<int, BoundedDeque<int>>(new BoundedDeque<int>(limit)), windowLength);
    }

    /// <summary>The log in the linked queue with a cap.</summary>
    public sealed class LogInCappedLinkedQueue : SlidingWindowLimiterLawTests<SlidingWindowLogLimiter<CappedQueue<int, LinkedQueue<int>>>>
    {
        protected override SlidingWindowLogLimiter<CappedQueue<int, LinkedQueue<int>>> Create(int limit, int windowLength) =>
            new(new CappedQueue<int, LinkedQueue<int>>(limit, new()), windowLength);
    }
}
