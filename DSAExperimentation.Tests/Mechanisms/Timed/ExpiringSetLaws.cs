using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Tests.Mechanisms.Timed;

// The expiring-set configurations, each running ExpiringSetLawTests (program S), from general to dedicated to minimal:
// lives in an AVL tree and in a skip list, the TTL cache's deadline queue, the queue of lives, and the scanned list.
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
