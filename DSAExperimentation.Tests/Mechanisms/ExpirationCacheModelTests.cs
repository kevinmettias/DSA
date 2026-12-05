using DSAExperimentation.Mechanisms.IdleCache;
using DSAExperimentation.Mechanisms.TtlCache;

namespace DSAExperimentation.Tests.Mechanisms;

// A differential test of the two expiration rules (the review's expiration family): each cache, driven
// by a seeded stream of sets, reads, removals, counts and purges at nondecreasing caller-named times,
// must answer exactly as a plain dictionary model whose entry lapses when the current time reaches its
// expiry and whose idle variant renews the expiry on a successful read. The model is deliberately
// written from the stated rule rather than the implementation, so the stale queued lives, the lazy
// purge and the boundary all have to agree with the rule, not merely with each other.
public sealed partial class ExpirationCacheModelTests
{
    private const int TimeToLive = 4;

    private const int OpCount = 300;

    private static readonly int[] Keys = [0, 1, 2, 3, 4, 5];

    [Fact]
    public void TimeToLiveCache_AgreesWithItsModel() =>
        AssertDifferential(
            new TimeToLiveMap(new TtlCache<int, int>(TimeToLive)),
            new ExpiryModel(TimeToLive, renewOnRead: false),
            seed: 2424);

    [Fact]
    public void IdleCache_AgreesWithItsModel() =>
        AssertDifferential(
            new IdleMap(new IdleCache<int, int>(TimeToLive)),
            new ExpiryModel(TimeToLive, renewOnRead: true),
            seed: 4242);

    private static void AssertDifferential(IExpiringMap cache, ExpiryModel model, int seed)
    {
        var random = new Random(seed);
        var now = 0;

        for (var op = 0; op < OpCount; op++)
        {
            now += random.Next(0, 3);
            var key = Keys[random.Next(Keys.Length)];

            switch (random.Next(0, 5))
            {
                case 0:
                    Write((cache, model, key, now), random.Next(100));
                    break;
                case 1:
                    Read((cache, model, key, now));
                    break;
                case 2:
                    Assert.Equal(model.TryRemove(key), cache.TryRemove(key));
                    break;
                case 3:
                    Assert.Equal(model.Count(now), cache.Count(now));
                    break;
                default:
                    Assert.Equal(model.Purge(now), cache.Purge(now));
                    break;
            }
        }
    }

    private static void Write((IExpiringMap Cache, ExpiryModel Model, int Key, int Now) touch, int value)
    {
        touch.Cache.Set(touch.Key, value, touch.Now);
        touch.Model.Set(touch.Key, value, touch.Now);
    }

    private static void Read((IExpiringMap Cache, ExpiryModel Model, int Key, int Now) touch)
    {
        var modelFound = touch.Model.TryGetValue(touch.Key, touch.Now, out var expectedValue);
        var cacheFound = touch.Cache.TryGetValue(touch.Key, touch.Now, out var actualValue);

        Assert.Equal(modelFound, cacheFound);

        if (modelFound)
        {
            Assert.Equal(expectedValue, actualValue);
        }
    }

    // The rule as a dictionary: an entry expires when now reaches its expiry (set at now + the
    // lifetime, saturating), and only the idle rule renews it on a successful read.
    private sealed class ExpiryModel(int timeToLive, bool renewOnRead)
    {
        private readonly Dictionary<int, (int Value, int Expiry)> _entries = [];
        private readonly int _timeToLive = timeToLive;

        public void Set(int key, int value, int now)
        {
            Purge(now);
            _entries[key] = (value, ExpiryOf(now));
        }

        public bool TryGetValue(int key, int now, out int value)
        {
            Purge(now);

            if (!_entries.TryGetValue(key, out var entry))
            {
                value = 0;
                return false;
            }

            if (renewOnRead)
            {
                _entries[key] = (entry.Value, ExpiryOf(now));
            }

            value = entry.Value;
            return true;
        }

        public int Count(int now)
        {
            Purge(now);
            return _entries.Count;
        }

        public int Purge(int now) => RemoveExpired(now);

        public bool TryRemove(int key) => _entries.Remove(key);

        private int ExpiryOf(int now) => (int)Math.Min((long)now + _timeToLive, int.MaxValue);

        private int RemoveExpired(int now)
        {
            var expired = _entries
                .Where(entry => entry.Value.Expiry <= now)
                .Select(entry => entry.Key)
                .ToList();

            foreach (var key in expired)
            {
                _entries.Remove(key);
            }

            return expired.Count;
        }
    }

    private interface IExpiringMap
    {
        void Set(int key, int value, int now);

        bool TryGetValue(int key, int now, out int value);

        int Count(int now);

        int Purge(int now);

        bool TryRemove(int key);
    }

    private readonly struct TimeToLiveMap(TtlCache<int, int> cache) : IExpiringMap
    {
        public void Set(int key, int value, int now) => cache.Set(key, value, now);

        public bool TryGetValue(int key, int now, out int value) => cache.TryGetValue(key, now, out value);

        public int Count(int now) => cache.Count(now);

        public int Purge(int now) => cache.Purge(now);

        public bool TryRemove(int key) => cache.Remove(key);
    }

    private readonly struct IdleMap(IdleCache<int, int> cache) : IExpiringMap
    {
        public void Set(int key, int value, int now) => cache.Set(key, value, now);

        public bool TryGetValue(int key, int now, out int value) => cache.TryGetValue(key, now, out value);

        public int Count(int now) => cache.Count(now);

        public int Purge(int now) => cache.Purge(now);

        public bool TryRemove(int key) => cache.Remove(key);
    }
}
