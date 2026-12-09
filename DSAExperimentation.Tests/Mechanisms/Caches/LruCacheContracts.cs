using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Mechanisms.Caches;

namespace DSAExperimentation.Tests.Mechanisms.Caches;

// The least-recently-used configurations, each running LruCacheContractTests (program S), from general to dedicated to
// minimal: the policy cache with its uses stamped in three ordered sets, the policy cache under the linked recency
// order, the dedicated linked cache, and the scanned arrays.
public static partial class LruCacheContracts
{
    private const int Seed = 77;

    /// <summary>Stamps in an AVL tree.</summary>
    public sealed class StampsInAvlTree : LruCacheContractTests<PolicyCache<int, int, StampedLruPolicy<int, AvlTree<long>>>>
    {
        protected override PolicyCache<int, int, StampedLruPolicy<int, AvlTree<long>>> Create(int capacity) => new(capacity, new(new AvlTree<long>()));
    }

    /// <summary>Stamps in a treap.</summary>
    public sealed class StampsInTreap : LruCacheContractTests<PolicyCache<int, int, StampedLruPolicy<int, Treap<long>>>>
    {
        protected override PolicyCache<int, int, StampedLruPolicy<int, Treap<long>>> Create(int capacity) => new(capacity, new(new Treap<long>(new Random(Seed))));
    }

    /// <summary>Stamps in a skip list.</summary>
    public sealed class StampsInSkipList : LruCacheContractTests<PolicyCache<int, int, StampedLruPolicy<int, SkipList<long>>>>
    {
        protected override PolicyCache<int, int, StampedLruPolicy<int, SkipList<long>>> Create(int capacity) => new(capacity, new(new SkipList<long>(new Random(Seed))));
    }

    /// <summary>The linked recency order as a policy beside the cache's own map.</summary>
    public sealed class LinkedPolicy : LruCacheContractTests<PolicyCache<int, int, LruEvictionPolicy<int>>>
    {
        protected override PolicyCache<int, int, LruEvictionPolicy<int>> Create(int capacity) => new(capacity, new());
    }

    /// <summary>The dedicated cache, one map and one list.</summary>
    public sealed class Dedicated : LruCacheContractTests<LruCache<int, int>>
    {
        protected override LruCache<int, int> Create(int capacity) => new(capacity);
    }

    /// <summary>Scanned arrays of keys, values and ticks.</summary>
    public sealed class ScannedArrays : LruCacheContractTests<ScanLruCache<int, int>>
    {
        protected override ScanLruCache<int, int> Create(int capacity) => new(capacity);
    }
}
