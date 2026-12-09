using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Tests.Mechanisms.Timed;

// The expiring-set configurations, each running ExpiringSetLawTests (program S), from general to dedicated to minimal:
// lives in an AVL tree and in a skip list, in each of the deadline family's queues - the binary heap, the bucketed ring,
// the priority queue over a pairing heap and the scan - the TTL cache's deadline queue, the queue of lives, and the
// scanned list.
public static partial class ExpiringSetLaws
{
    private const int Seed = 61;

    /// <summary>Lives in an AVL tree.</summary>
    public sealed class LivesInAvlTree : ExpiringSetLawTests<OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>>>
    {
        protected override OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>> Create(int timeToLive) => new(timeToLive, new());
    }

    /// <summary>Lives in a skip list.</summary>
    public sealed class LivesInSkipList : ExpiringSetLawTests<OrderedExpirySet<int, SkipList<(int Expiry, long Sequence)>>>
    {
        protected override OrderedExpirySet<int, SkipList<(int Expiry, long Sequence)>> Create(int timeToLive) =>
            new(timeToLive, new SkipList<(int Expiry, long Sequence)>(new Random(Seed)));
    }

    /// <summary>Lives in the binary-heap deadline queue.</summary>
    public sealed class LivesInDeadlineHeap : ExpiringSetLawTests<QueueExpirySet<int, DeadlineQueue<int>>>
    {
        protected override QueueExpirySet<int, DeadlineQueue<int>> Create(int timeToLive) => new(timeToLive, new());
    }

    /// <summary>Lives in the bucketed deadline ring, its horizon one life.</summary>
    public sealed class LivesInBuckets : ExpiringSetLawTests<QueueExpirySet<int, BucketedDeadlineQueue<int>>>
    {
        protected override QueueExpirySet<int, BucketedDeadlineQueue<int>> Create(int timeToLive) => new(timeToLive, new(timeToLive));
    }

    /// <summary>Lives in the priority deadline queue over a pairing heap.</summary>
    public sealed class LivesInPairingDeadlines : ExpiringSetLawTests<QueueExpirySet<int, PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>>>>
    {
        protected override QueueExpirySet<int, PriorityDeadlineQueue<int, PairingHeap<DeadlineEntry<int>, DeadlineOrder<int>>>> Create(int timeToLive) => new(timeToLive, new(new()));
    }

    /// <summary>Lives in the scanned deadline queue.</summary>
    public sealed class LivesInScannedDeadlines : ExpiringSetLawTests<QueueExpirySet<int, ScanDeadlineQueue<int>>>
    {
        protected override QueueExpirySet<int, ScanDeadlineQueue<int>> Create(int timeToLive) => new(timeToLive, new());
    }

    /// <summary>The TTL cache's deadline queue.</summary>
    public sealed class DeadlineCacheLives : ExpiringSetLawTests<TtlSet<int>>
    {
        protected override TtlSet<int> Create(int timeToLive) => new(timeToLive);
    }

    /// <summary>The queue of lives in start order.</summary>
    public sealed class Dedicated : ExpiringSetLawTests<ExpiringSet<int>>
    {
        protected override ExpiringSet<int> Create(int timeToLive) => new(timeToLive);
    }

    /// <summary>The scanned list of keys and expiries.</summary>
    public sealed class ScannedList : ExpiringSetLawTests<ScanExpiringSet<int>>
    {
        protected override ScanExpiringSet<int> Create(int timeToLive) => new(timeToLive);
    }
}
