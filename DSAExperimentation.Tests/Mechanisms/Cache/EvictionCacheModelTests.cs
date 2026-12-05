using DSAExperimentation.Mechanisms.Cache;
using DSAExperimentation.Mechanisms.Cache.LfuCache;
using DSAExperimentation.Mechanisms.Cache.LruCache;

namespace DSAExperimentation.Tests.Mechanisms.Cache;

// A differential test of the two fast-path eviction caches (the review's eviction family): each is
// driven by a seeded stream of sets and reads and must answer exactly as a model of its stated rule -
// the least recently used key leaves, counting a set of an existing key and a hit as uses; or the
// least frequently used key leaves, the least recent among equal frequencies, every use adding one.
// The models are written from the documented rules, so the fast paths' hardwired compositions have to
// agree with the rules rather than merely with each other.
public sealed partial class EvictionCacheModelTests
{
    private const int Capacity = 3;

    private const int OpCount = 300;

    private static readonly int[] Keys = [0, 1, 2, 3, 4, 5];

    [Fact]
    public void LruCache_AgreesWithItsRecencyModel() =>
        AssertDifferential(new LruCache<int, int>(Capacity), new LruModel(Capacity), seed: 13579);

    [Fact]
    public void LfuCache_AgreesWithItsFrequencyModel() =>
        AssertDifferential(new LfuCache<int, int>(Capacity), new LfuModel(Capacity), seed: 24680);

    private static void AssertDifferential(ICache<int, int> cache, ICacheModel model, int seed)
    {
        var random = new Random(seed);

        for (var op = 0; op < OpCount; op++)
        {
            var key = Keys[random.Next(Keys.Length)];

            switch (random.Next(0, 3))
            {
                case 0:
                    Write(cache, model, key, random.Next(100));
                    break;
                case 1:
                    Read(cache, model, key);
                    break;
                default:
                    Assert.Equal(model.Count, cache.Count);
                    break;
            }
        }
    }

    private static void Write(ICache<int, int> cache, ICacheModel model, int key, int value)
    {
        cache.Set(key, value);
        model.Set(key, value);
    }

    private static void Read(ICache<int, int> cache, ICacheModel model, int key)
    {
        var modelFound = model.TryGetValue(key, out var expectedValue);
        var cacheFound = cache.TryGetValue(key, out var actualValue);

        Assert.Equal(modelFound, cacheFound);

        if (modelFound)
        {
            Assert.Equal(expectedValue, actualValue);
        }
    }

    private interface ICacheModel
    {
        int Count { get; }

        bool TryGetValue(int key, out int value);

        void Set(int key, int value);
    }

    // The recency rule: most recent first, a set of an existing key and a hit both move the key to
    // the front, and a new key at capacity takes out the last.
    private sealed class LruModel(int capacity) : ICacheModel
    {
        private readonly Dictionary<int, int> _values = [];
        private readonly List<int> _mostRecentFirst = [];
        private readonly int _capacity = capacity;

        public int Count => _values.Count;

        public bool TryGetValue(int key, out int value)
        {
            if (!_values.TryGetValue(key, out value))
            {
                return false;
            }

            Touch(key);
            return true;
        }

        public void Set(int key, int value)
        {
            if (_values.ContainsKey(key))
            {
                _values[key] = value;
                Touch(key);
                return;
            }

            if (_values.Count == _capacity)
            {
                var evicted = _mostRecentFirst[^1];
                _mostRecentFirst.RemoveAt(_mostRecentFirst.Count - 1);
                _values.Remove(evicted);
            }

            _values[key] = value;
            _mostRecentFirst.Insert(0, key);
        }

        private void Touch(int key)
        {
            _mostRecentFirst.Remove(key);
            _mostRecentFirst.Insert(0, key);
        }
    }

    // The frequency rule: every use adds one, the least frequent key leaves, and equal frequencies
    // hand over the least recently touched; a new key starts at one.
    private sealed class LfuModel(int capacity) : ICacheModel
    {
        private readonly Dictionary<int, (int Value, int Frequency, int LastUse)> _entries = [];
        private readonly int _capacity = capacity;
        private int _clock;

        public int Count => _entries.Count;

        public bool TryGetValue(int key, out int value)
        {
            if (!_entries.TryGetValue(key, out var entry))
            {
                value = 0;
                return false;
            }

            Use(key, entry.Value, entry.Frequency);
            value = entry.Value;
            return true;
        }

        public void Set(int key, int value)
        {
            if (_entries.TryGetValue(key, out var entry))
            {
                Use(key, value, entry.Frequency);
                return;
            }

            if (_entries.Count == _capacity)
            {
                EvictLeastFrequent();
            }

            _entries[key] = (value, 1, ++_clock);
        }

        private void Use(int key, int value, int frequency) =>
            _entries[key] = (value, frequency + 1, ++_clock);

        private void EvictLeastFrequent()
        {
            var victim = _entries
                .OrderBy(entry => entry.Value.Frequency)
                .ThenBy(entry => entry.Value.LastUse)
                .First()
                .Key;

            _entries.Remove(victim);
        }
    }
}
