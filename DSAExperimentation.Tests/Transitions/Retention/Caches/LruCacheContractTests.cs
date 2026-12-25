using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// Least-recently-used eviction as a contract over ICache (program S): a seeded stream of sets and reads answers exactly
// as a model of the rule - the least recently used key leaves, a hit and a set of a held key each counting as a use -
// with the count checked after every call and never above the capacity; a read refreshes a key, so the next eviction
// passes it over; and a capacity below one is refused. Every LRU arm runs it.
public abstract class LruCacheContractTests<TCache>
    where TCache : ICache<int, int>
{
    private const int Capacity = 4;
    private const int KeyCount = 10;
    private const int Operations = 2000;
    private const int Seed = 4242;
    private const int OperationKinds = 2;

    [Fact]
    public void SetsAndReads_AnswerAsTheRecencyModel()
    {
        var cache = Create(Capacity);
        var model = new List<(int Key, int Value)>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(KeyCount);

            if (random.Next(OperationKinds) == 0)
            {
                cache.Set(key, operation);
                Use(model, key, operation);
            }
            else
            {
                var held = model.FindIndex(entry => entry.Key == key);
                Assert.Equal(held >= 0, cache.TryGetValue(key, out var value));

                if (held >= 0)
                {
                    Assert.Equal(model[held].Value, value);
                    Use(model, key, model[held].Value);
                }
            }

            Assert.Equal(model.Count, cache.Count);
        }
    }

    [Fact]
    public void TryGetValue_RefreshesTheKey_SoTheNextEvictionPassesItOver()
    {
        var cache = Full();

        cache.TryGetValue(0, out _);
        cache.Set(Capacity, Capacity);

        Assert.True(cache.TryGetValue(0, out _));
        Assert.False(cache.TryGetValue(1, out _));
    }

    [Fact]
    public void Create_ACapacityBelowOne_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => Create(0));

    protected abstract TCache Create(int capacity);

    // A cache holding the keys 0 to Capacity - 1, set in order.
    private TCache Full()
    {
        var cache = Create(Capacity);

        for (var key = 0; key < Capacity; key++)
        {
            cache.Set(key, key);
        }

        return cache;
    }

    // The model's use: the key moves to the most recent end with its value, the least recent leaving when a new key
    // finds the model full.
    private static void Use(List<(int Key, int Value)> model, int key, int value)
    {
        var held = model.FindIndex(entry => entry.Key == key);

        if (held >= 0)
        {
            model.RemoveAt(held);
        }
        else if (model.Count == Capacity)
        {
            model.RemoveAt(0);
        }

        model.Add((key, value));
    }
}
