using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

public sealed partial class S3FifoEvictionPolicyTests
{
    private static readonly Func<int, S3FifoEvictionPolicy<int>> Create = capacity => new(capacity);

    [Fact]
    public void SelectVictim_OnAnyTrace_FollowsYangAndOthers() => EvictionPolicyLaws.FollowsItsPaper(Create, capacity => new Paper(capacity, Math.Max(1, capacity / 10)));

    [Fact]
    public void OnRemove_AmongSetsAndReads_LeavesOnlyHeldKeysToName() => EvictionPolicyLaws.NamesOnlyHeldKeys(Create);

    [Fact]
    public void SelectVictim_OnAnyTrace_HitsNoMoreThanForesight() => EvictionPolicyLaws.HitsNoMoreThanForesight(Create);

    [Fact]
    public void OnAccess_AKeyUsedAgain_IsKeptThroughAScan() => Assert.Equal(40, EvictionPolicyLaws.KeptThroughAScan(Create));

    [Fact]
    public void S3FifoEvictionPolicy_NoRoom_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new S3FifoEvictionPolicy<int>(0));

    // The paper's Algorithm 1. Heads last.
    private sealed class Paper(int capacity, int small) : EvictionPolicyLaws.IPaperRule
    {
        private readonly List<int> _s = [];
        private readonly List<int> _m = [];
        private readonly List<int> _g = [];
        private readonly Dictionary<int, int> _freq = [];

        public int? Request(int x)
        {
            if (_freq.TryGetValue(x, out var freq))
            {
                _freq[x] = Math.Min(freq + 1, 3);
                return null;
            }

            int? victim = _freq.Count < capacity ? null : _s.Count >= small ? EvictS() : EvictM();
            (_g.Remove(x) ? _m : _s).Add(x);
            _freq[x] = 0;

            while (_g.Count > Math.Max(1, capacity - small))
            {
                _g.RemoveAt(0);
            }

            return victim;
        }

        private int EvictS()
        {
            while (_s.Count > 0)
            {
                var t = _s[0];
                _s.RemoveAt(0);

                if (_freq[t] <= 1)
                {
                    _g.Add(t);
                    _freq.Remove(t);
                    return t;
                }

                _m.Add(t);
                _freq[t] = 0;

                if (_m.Count > capacity - small)
                {
                    return EvictM();
                }
            }

            return EvictM();
        }

        private int EvictM()
        {
            while (true)
            {
                var t = _m[0];
                _m.RemoveAt(0);

                if (_freq[t] == 0)
                {
                    _freq.Remove(t);
                    return t;
                }

                _freq[t]--;
                _m.Add(t);
            }
        }
    }
}
