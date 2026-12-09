using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Mechanisms.Caches;

namespace DSAExperimentation.Tests.Mechanisms.Caches;

// The least-frequently-used configurations, each running LfuCacheContractTests (program S), from general to dedicated to
// minimal: the policy cache with its ranks in an AVL tree and in a skip list, the policy cache over the frequency
// buckets, the dedicated bucketed cache, and the scanned arrays.
public static partial class LfuCacheContracts
{
    private const int Seed = 78;

    /// <summary>Ranks in an AVL tree.</summary>
    public sealed class RanksInAvlTree : LfuCacheContractTests<PolicyCache<int, int, RankedLfuPolicy<int, AvlTree<(long Count, long Tick)>>>>
    {
        protected override PolicyCache<int, int, RankedLfuPolicy<int, AvlTree<(long Count, long Tick)>>> Create(int capacity) =>
            new(capacity, new(new AvlTree<(long Count, long Tick)>()));
    }

    /// <summary>Ranks in a skip list.</summary>
    public sealed class RanksInSkipList : LfuCacheContractTests<PolicyCache<int, int, RankedLfuPolicy<int, SkipList<(long Count, long Tick)>>>>
    {
        protected override PolicyCache<int, int, RankedLfuPolicy<int, SkipList<(long Count, long Tick)>>> Create(int capacity) =>
            new(capacity, new(new SkipList<(long Count, long Tick)>(new Random(Seed))));
    }

    /// <summary>The frequency buckets as a policy beside the cache's own map.</summary>
    public sealed class BucketPolicy : LfuCacheContractTests<PolicyCache<int, int, LfuEvictionPolicy<int>>>
    {
        protected override PolicyCache<int, int, LfuEvictionPolicy<int>> Create(int capacity) => new(capacity, new());
    }

    /// <summary>The dedicated bucketed cache.</summary>
    public sealed class Dedicated : LfuCacheContractTests<LfuCache<int, int>>
    {
        protected override LfuCache<int, int> Create(int capacity) => new(capacity);
    }

    /// <summary>Scanned arrays of keys, values, counts and ticks.</summary>
    public sealed class ScannedArrays : LfuCacheContractTests<ScanLfuCache<int, int>>
    {
        protected override ScanLfuCache<int, int> Create(int capacity) => new(capacity);
    }
}
