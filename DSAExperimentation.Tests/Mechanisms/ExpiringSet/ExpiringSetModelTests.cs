using DSAExperimentation.Mechanisms.ExpiringSet;

namespace DSAExperimentation.Tests.Mechanisms.ExpiringSet;

// A differential test of the expiring set (the review's expiration family): a seeded stream of sets,
// renewals and counts at nondecreasing caller-named times must answer exactly as a dictionary model
// of the stated rule - a key is alive while its expiry (now plus the lifetime) is later than now, a
// set starts a life whether or not one was alive, a renewal restarts only a living life, and a count
// lets every lapsed key go. The model is written from the rule, not the queue that implements it.
public sealed partial class ExpiringSetModelTests
{
    private const int TimeToLive = 4;

    private const int OpCount = 300;

    private static readonly int[] Keys = [0, 1, 2, 3, 4, 5];

    [Fact]
    public void ExpiringSet_AgreesWithItsModel()
    {
        IExpiringSet<int> set = new ExpiringSet<int>(TimeToLive);
        var model = new ExpiryModel(TimeToLive);
        var random = new Random(97531);
        var now = 0;

        for (var op = 0; op < OpCount; op++)
        {
            now += random.Next(0, 3);
            var key = Keys[random.Next(Keys.Length)];

            switch (random.Next(0, 3))
            {
                case 0:
                    set.Set(key, now);
                    model.Set(key, now);
                    break;
                case 1:
                    Assert.Equal(model.TryRenew(key, now), set.TryRenew(key, now));
                    break;
                default:
                    Assert.Equal(model.CountAlive(now), set.CountAlive(now));
                    break;
            }
        }
    }

    private sealed class ExpiryModel(int timeToLive)
    {
        private readonly Dictionary<int, int> _expiryByKey = [];
        private readonly int _timeToLive = timeToLive;

        public void Set(int key, int now) => _expiryByKey[key] = ExpiryOf(now);

        public bool TryRenew(int key, int now)
        {
            if (!_expiryByKey.TryGetValue(key, out var expiry) || expiry <= now)
            {
                return false;
            }

            _expiryByKey[key] = ExpiryOf(now);
            return true;
        }

        public int CountAlive(int now)
        {
            var lapsed = _expiryByKey
                .Where(entry => entry.Value <= now)
                .Select(entry => entry.Key)
                .ToList();

            foreach (var key in lapsed)
            {
                _expiryByKey.Remove(key);
            }

            return _expiryByKey.Count;
        }

        private int ExpiryOf(int now) => (int)Math.Min((long)now + _timeToLive, int.MaxValue);
    }
}
