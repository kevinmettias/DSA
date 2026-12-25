using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// Least-frequently-used eviction as a contract over ICache (program S): a seeded stream of sets and reads answers exactly
// as a model of the rule - the key with the fewest uses leaves, the least recent among equals, a hit and a set of a held
// key each adding a use - with the count checked after every call; a key used more often outlasts a newer one used
// less; and a capacity below one is refused. Every LFU arm runs it.
public abstract class LfuCacheContractTests<TCache>
    where TCache : ICache<int, int>
{
    private const int Capacity = 4;
    private const int KeyCount = 10;
    private const int Operations = 2000;
    private const int Seed = 5151;
    private const int OperationKinds = 2;

    [Fact]
    public void SetsAndReads_AnswerAsTheFrequencyModel()
    {
        var cache = Create(Capacity);
        var model = new FrequencyModel();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(KeyCount);

            if (random.Next(OperationKinds) == 0)
            {
                cache.Set(key, operation);
                model.Set(key, operation);
            }
            else
            {
                var expected = model.TryGet(key, out var held);
                Assert.Equal(expected, cache.TryGetValue(key, out var value));

                if (expected)
                {
                    Assert.Equal(held, value);
                }
            }

            Assert.Equal(model.Count, cache.Count);
        }
    }

    [Fact]
    public void Set_AFullCache_KeepsTheOftenUsedKeyOverANewerRareOne()
    {
        var cache = Create(Capacity);

        for (var key = 0; key < Capacity; key++)
        {
            cache.Set(key, key);
        }

        cache.TryGetValue(0, out _);
        cache.TryGetValue(0, out _);
        cache.Set(Capacity, Capacity);

        Assert.True(cache.TryGetValue(0, out _));
        Assert.False(cache.TryGetValue(1, out _));
    }

    [Fact]
    public void Create_ACapacityBelowOne_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => Create(0));

    protected abstract TCache Create(int capacity);

    // Each held key's value, use count and last-use tick; a new key finding the model full replaces the one with the
    // fewest uses, the least recent among equals.
    private sealed class FrequencyModel
    {
        private readonly Dictionary<int, (int Value, int Uses, long Tick)> _entries = [];
        private long _tick;

        public int Count => _entries.Count;

        public bool TryGet(int key, out int value)
        {
            if (!_entries.TryGetValue(key, out var entry))
            {
                value = 0;
                return false;
            }

            _entries[key] = (entry.Value, entry.Uses + 1, ++_tick);
            value = entry.Value;
            return true;
        }

        public void Set(int key, int value)
        {
            if (_entries.TryGetValue(key, out var entry))
            {
                _entries[key] = (value, entry.Uses + 1, ++_tick);
                return;
            }

            if (_entries.Count == Capacity)
            {
                _entries.Remove(_entries.MinBy(pair => (pair.Value.Uses, pair.Value.Tick)).Key);
            }

            _entries[key] = (value, 1, ++_tick);
        }
    }
}
