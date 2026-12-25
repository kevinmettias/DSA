using DSAExperimentation.Transitions.Retention.Expiry;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// A differential test of leases (the review's expiration family): a seeded stream of acquisitions,
// renewals, early releases, held questions and counts at nondecreasing caller-named times must answer
// exactly as a dictionary model of the stated rule - a key is held while its lease's expiry (now plus
// the length, saturating) is later than now; an acquisition takes a free key; a renewal restarts only
// a held one; an early release takes out whatever entry the set holds, which a time-bearing call would
// already have purged when it lapsed. The model is written from that rule, not from the cache it
// composes.
public sealed partial class LeaseSetModelTests
{
    private const int LeaseLength = 4;

    private const int OpCount = 300;

    private static readonly int[] Keys = [0, 1, 2, 3, 4, 5];

    [Fact]
    public void LeaseSet_AgreesWithItsModel()
    {
        var leases = new LeaseSet<int>(LeaseLength);
        var model = new LeaseModel(LeaseLength);
        var random = new Random(5551212);
        var now = 0;

        for (var op = 0; op < OpCount; op++)
        {
            now += random.Next(0, 3);
            var key = Keys[random.Next(Keys.Length)];

            switch (random.Next(0, 5))
            {
                case 0:
                    Assert.Equal(model.TryAcquire(key, now), leases.TryAcquire(key, now));
                    break;
                case 1:
                    Assert.Equal(model.TryRenew(key, now), leases.TryRenew(key, now));
                    break;
                case 2:
                    Assert.Equal(model.TryRelease(key), leases.Release(key));
                    break;
                case 3:
                    Assert.Equal(model.IsHeld(key, now), leases.IsHeld(key, now));
                    break;
                default:
                    Assert.Equal(model.CountHeld(now), leases.CountHeld(now));
                    break;
            }
        }
    }

    private sealed class LeaseModel(int leaseLength)
    {
        private readonly Dictionary<int, int> _expiryByKey = [];
        private readonly int _leaseLength = leaseLength;

        public bool TryAcquire(int key, int now)
        {
            Purge(now);

            if (_expiryByKey.ContainsKey(key))
            {
                return false;
            }

            _expiryByKey[key] = ExpiryOf(now);
            return true;
        }

        public bool TryRenew(int key, int now)
        {
            Purge(now);

            if (!_expiryByKey.ContainsKey(key))
            {
                return false;
            }

            _expiryByKey[key] = ExpiryOf(now);
            return true;
        }

        public bool TryRelease(int key) => _expiryByKey.Remove(key);

        public bool IsHeld(int key, int now)
        {
            Purge(now);
            return _expiryByKey.ContainsKey(key);
        }

        public int CountHeld(int now)
        {
            Purge(now);
            return _expiryByKey.Count;
        }

        private int ExpiryOf(int now) => (int)Math.Min((long)now + _leaseLength, int.MaxValue);

        private void Purge(int now)
        {
            var lapsed = _expiryByKey
                .Where(entry => entry.Value <= now)
                .Select(entry => entry.Key)
                .ToList();

            foreach (var key in lapsed)
            {
                _expiryByKey.Remove(key);
            }
        }
    }
}
