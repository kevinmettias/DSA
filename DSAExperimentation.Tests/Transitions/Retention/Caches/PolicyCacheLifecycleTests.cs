using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The lifecycle law IEvictionPolicy states: the keys a policy knows are exactly the keys the cache holds,
// through inserts, uses, evictions and explicit removals. FIFO and MRU are held to exact models of their
// rule under random sets, reads and removals - each eviction must take the key the model names. Random
// eviction cannot be predicted, so it is held to the law itself: a full insert takes exactly one key
// that was present, and a removed key is never chosen.
public sealed class PolicyCacheLifecycleTests
{
    private const int Capacity = 4;
    private const int KeyCount = 10;
    private const int Operations = 3000;
    private const int OperationKinds = 3;
    private const int Seed = 2026;

    [Fact]
    public void Fifo_UnderRandomSetsReadsAndRemovals_EvictsAsTheInsertionOrderModel()
        => AssertFollowsModel(new PolicyCache<int, int, FifoEvictionPolicy<int>>(Capacity, new()), new FifoModel());

    [Fact]
    public void RankedFifo_UnderRandomSetsReadsAndRemovals_EvictsAsTheInsertionOrderModel()
        => AssertFollowsModel(
            new PolicyCache<int, int, RankedEvictionPolicy<int, long, AvlTree<long>, Arrival>>(Capacity, new(new AvlTree<long>())),
            new FifoModel());

    [Fact]
    public void Mru_UnderRandomSetsReadsAndRemovals_EvictsAsTheRecencyModel()
        => AssertFollowsModel(new PolicyCache<int, int, MruEvictionPolicy<int>>(Capacity, new()), new MruModel());

    [Fact]
    public void LinkedLru_UnderRandomSetsReadsAndRemovals_EvictsAsTheRecencyModel()
        => AssertFollowsModel(new PolicyCache<int, int, LruEvictionPolicy<int>>(Capacity, new()), new LruModel());

    [Fact]
    public void StampedLru_UnderRandomSetsReadsAndRemovals_EvictsAsTheRecencyModel()
        => AssertFollowsModel(new PolicyCache<int, int, RankedEvictionPolicy<int, long, AvlTree<long>, LastUse>>(Capacity, new(new AvlTree<long>())), new LruModel());

    [Fact]
    public void BucketLfu_UnderRandomSetsReadsAndRemovals_EvictsAsTheFrequencyModel()
        => AssertFollowsModel(new PolicyCache<int, int, LfuEvictionPolicy<int>>(Capacity, new()), new LfuModel());

    [Fact]
    public void RankedLfu_UnderRandomSetsReadsAndRemovals_EvictsAsTheFrequencyModel()
        => AssertFollowsModel(
            new PolicyCache<int, int, RankedEvictionPolicy<int, (long Count, long Tick), AvlTree<(long Count, long Tick)>, UseCount>>(Capacity, new(new AvlTree<(long Count, long Tick)>())),
            new LfuModel());

    [Fact]
    public void Random_UnderRandomSetsReadsAndRemovals_EvictsExactlyOnePresentKey()
    {
        var cache = new PolicyCache<int, int, RandomEvictionPolicy<int>>(Capacity, new RandomEvictionPolicy<int>(new Random(Seed)));
        var random = new Random(Seed);
        var present = new HashSet<int>();

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(KeyCount);

            switch (random.Next(OperationKinds))
            {
                case 0:
                    var full = !present.Contains(key) && present.Count == Capacity;
                    cache.Set(key, operation);
                    present.Add(key);

                    if (full)
                    {
                        var vanished = present.Where(other => other != key && !cache.TryGetValue(other, out _)).ToList();
                        Assert.Single(vanished);
                        present.Remove(vanished[0]);
                    }

                    break;
                case 1:
                    Assert.Equal(present.Contains(key), cache.TryGetValue(key, out _));
                    break;
                default:
                    Assert.Equal(present.Remove(key), cache.Remove(key));
                    break;
            }

            Assert.Equal(present.Count, cache.Count);
        }
    }

    // The contract directly, outside PolicyCache's protocol (which always inserts before the next
    // eviction and so can hide a policy that never forgets): after four of five keys are removed, the
    // survivor is the only key a policy may name, and then there is none.
    [Fact]
    public void EveryPolicy_RemovedKeys_AreNeverNamed()
    {
        AssertForgetsRemovedKeys(new FifoEvictionPolicy<int>());
        AssertForgetsRemovedKeys(new MruEvictionPolicy<int>());
        AssertForgetsRemovedKeys(new LruEvictionPolicy<int>());
        AssertForgetsRemovedKeys(new RankedEvictionPolicy<int, long, AvlTree<long>, LastUse>(new AvlTree<long>()));
        AssertForgetsRemovedKeys(new LfuEvictionPolicy<int>());
        AssertForgetsRemovedKeys(new RankedEvictionPolicy<int, (long Count, long Tick), AvlTree<(long Count, long Tick)>, UseCount>(new AvlTree<(long Count, long Tick)>()));
        AssertForgetsRemovedKeys(new RandomEvictionPolicy<int>(new Random(Seed)));
    }

    [Fact]
    public void Fifo_KeyRemovedThenInsertedAgain_DoesNotJumpTheQueue()
    {
        var cache = new PolicyCache<string, int, FifoEvictionPolicy<string>>(3, new());
        cache.Set("a", 1);
        cache.Set("b", 2);
        cache.Set("c", 3);
        cache.Remove("a");
        cache.Set("a", 4);

        cache.Set("d", 5);

        Assert.False(cache.TryGetValue("b", out _));
        Assert.True(cache.TryGetValue("a", out _));
    }

    private static void AssertForgetsRemovedKeys<TPolicy>(TPolicy policy)
        where TPolicy : struct, IEvictionPolicy<int>
    {
        const int Survivor = 2;

        foreach (var key in Enumerable.Range(0, 5))
        {
            policy.OnInsert(key);
        }

        foreach (var key in new[] { 0, 1, 3, 4 })
        {
            policy.OnRemove(key);
        }

        Assert.Equal(Survivor, policy.SelectVictim(newcomer: 100));
        Assert.Throws<InvalidOperationException>(() => policy.SelectVictim(newcomer: 100));
    }

    private static void AssertFollowsModel<TPolicy>(PolicyCache<int, int, TPolicy> cache, IEvictionModel model)
        where TPolicy : struct, IEvictionPolicy<int>
    {
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(KeyCount);

            switch (random.Next(OperationKinds))
            {
                case 0:
                    var isNew = !model.Contains(key);
                    int? victim = isNew && model.Count == Capacity ? model.Victim() : null;
                    cache.Set(key, operation);
                    model.OnSet(key, isNew);

                    // Probing the expected victim is safe: when it is absent no use is recorded.
                    if (victim is { } expected)
                    {
                        Assert.False(cache.TryGetValue(expected, out _));
                    }

                    break;
                case 1:
                    var hit = cache.TryGetValue(key, out _);
                    Assert.Equal(model.Contains(key), hit);
                    if (hit)
                    {
                        model.OnUse(key);
                    }

                    break;
                default:
                    Assert.Equal(model.Remove(key), cache.Remove(key));
                    break;
            }

            Assert.Equal(model.Count, cache.Count);
        }
    }

    private interface IEvictionModel
    {
        int Count { get; }

        bool Contains(int key);

        int Victim();

        void OnSet(int key, bool isNew);

        void OnUse(int key);

        bool Remove(int key);
    }

    // Insertion order of the present keys; a use changes nothing, the oldest is the victim.
    private sealed class FifoModel : IEvictionModel
    {
        private readonly List<int> _order = [];

        public int Count => _order.Count;

        public bool Contains(int key) => _order.Contains(key);

        public int Victim() => _order[0];

        public void OnSet(int key, bool isNew)
        {
            if (!isNew)
            {
                return;
            }

            if (_order.Count == Capacity)
            {
                _order.RemoveAt(0);
            }

            _order.Add(key);
        }

        public void OnUse(int key)
        {
        }

        public bool Remove(int key) => _order.Remove(key);
    }

    // Use counts and last-use ticks of the present keys; a new key is used once, a set of a held key or a read adds a
    // use, and the victim has the fewest uses, the least recent among equals.
    private sealed class LfuModel : IEvictionModel
    {
        private readonly Dictionary<int, (int Uses, long Tick)> _entries = [];
        private long _tick;

        public int Count => _entries.Count;

        public bool Contains(int key) => _entries.ContainsKey(key);

        public int Victim() => _entries.MinBy(pair => pair.Value).Key;

        public void OnSet(int key, bool isNew)
        {
            if (!isNew)
            {
                OnUse(key);
                return;
            }

            if (_entries.Count == Capacity)
            {
                _entries.Remove(Victim());
            }

            _entries[key] = (1, ++_tick);
        }

        public void OnUse(int key) => _entries[key] = (_entries[key].Uses + 1, ++_tick);

        public bool Remove(int key) => _entries.Remove(key);
    }

    // Use order of the present keys, most recent last; a set or a read is a use, the least recent is the victim.
    private sealed class LruModel : IEvictionModel
    {
        private readonly List<int> _recency = [];

        public int Count => _recency.Count;

        public bool Contains(int key) => _recency.Contains(key);

        public int Victim() => _recency[0];

        public void OnSet(int key, bool isNew)
        {
            if (isNew && _recency.Count == Capacity)
            {
                _recency.RemoveAt(0);
            }

            OnUse(key);
        }

        public void OnUse(int key)
        {
            _recency.Remove(key);
            _recency.Add(key);
        }

        public bool Remove(int key) => _recency.Remove(key);
    }

    // Use order of the present keys, most recent last; a set or a read is a use, the most recent is the victim.
    private sealed class MruModel : IEvictionModel
    {
        private readonly List<int> _recency = [];

        public int Count => _recency.Count;

        public bool Contains(int key) => _recency.Contains(key);

        public int Victim() => _recency[^1];

        public void OnSet(int key, bool isNew)
        {
            if (isNew && _recency.Count == Capacity)
            {
                _recency.RemoveAt(_recency.Count - 1);
            }

            OnUse(key);
        }

        public void OnUse(int key)
        {
            _recency.Remove(key);
            _recency.Add(key);
        }

        public bool Remove(int key) => _recency.Remove(key);
    }
}
