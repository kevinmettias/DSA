using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

public sealed partial class ArcEvictionPolicyTests
{
    private static readonly Func<int, ArcEvictionPolicy<int>> Create = capacity => new(capacity);

    [Fact]
    public void SelectVictim_OnAnyTrace_FollowsMegiddoAndModha() => EvictionPolicyLaws.FollowsItsPaper(Create, capacity => new Paper(capacity));

    [Fact]
    public void OnRemove_AmongSetsAndReads_LeavesOnlyHeldKeysToName() => EvictionPolicyLaws.NamesOnlyHeldKeys(Create);

    [Fact]
    public void SelectVictim_OnAnyTrace_HitsNoMoreThanForesight() => EvictionPolicyLaws.HitsNoMoreThanForesight(Create);

    [Fact]
    public void OnAccess_AKeyUsedAgain_IsKeptThroughAScan() => Assert.Equal(40, EvictionPolicyLaws.KeptThroughAScan(Create));

    [Fact]
    public void ArcEvictionPolicy_NoRoom_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new ArcEvictionPolicy<int>(0));

    // Figure 4 of the paper, case by case. Each list by recency, the most recent last.
    private sealed class Paper(int c) : EvictionPolicyLaws.IPaperRule
    {
        private readonly List<int> _t1 = [];
        private readonly List<int> _t2 = [];
        private readonly List<int> _b1 = [];
        private readonly List<int> _b2 = [];
        private double _p;

        public int? Request(int x)
        {
            int? victim = null;

            if (_t1.Remove(x) || _t2.Remove(x))
            {
                _t2.Add(x);
            }
            else if (_b1.Contains(x))
            {
                _p = Math.Min(c, _p + (_b1.Count >= _b2.Count ? 1 : (double)_b2.Count / _b1.Count));
                victim = Replace(x);
                _b1.Remove(x);
                _t2.Add(x);
            }
            else if (_b2.Contains(x))
            {
                _p = Math.Max(0, _p - (_b2.Count >= _b1.Count ? 1 : (double)_b1.Count / _b2.Count));
                victim = Replace(x);
                _b2.Remove(x);
                _t2.Add(x);
            }
            else
            {
                victim = MakeRoom(x);
                _t1.Add(x);
            }

            return victim;
        }

        private int? MakeRoom(int x)
        {
            var all = _t1.Count + _t2.Count + _b1.Count + _b2.Count;

            if (_t1.Count + _b1.Count == c)
            {
                if (_t1.Count < c)
                {
                    _b1.RemoveAt(0);
                    return Replace(x);
                }

                var oldest = _t1[0];
                _t1.RemoveAt(0);
                return oldest;
            }

            if (all < c)
            {
                return null;
            }

            if (all == 2 * c)
            {
                _b2.RemoveAt(0);
            }

            return Replace(x);
        }

        private int Replace(int x)
        {
            var isFirst = _t1.Count >= 1 && ((_b2.Contains(x) && _t1.Count == _p) || _t1.Count > _p);
            var (from, to) = isFirst ? (_t1, _b1) : (_t2, _b2);
            var victim = from[0];
            from.RemoveAt(0);
            to.Add(victim);

            return victim;
        }
    }

    [Fact]
    public void SelectVictim_SeveralForOneNewcomer_LearnsFromItOnce()
    {
        // 1 and 2 are used often and 3 to 5 once; 3 leaves and comes back, a sign for the keys used once.
        // However many entries make room for it, their share grows from 0 to 1 and no further, so of the
        // keys used once all but one leave before a key used often does.
        var policy = new ArcEvictionPolicy<int>(5);

        foreach (var key in new[] { 1, 2, 3, 4, 5 })
        {
            policy.OnInsert(key);
        }

        policy.OnAccess(1);
        policy.OnAccess(2);
        Assert.Equal(3, policy.SelectVictim(newcomer: 6));
        policy.OnInsert(6);

        Assert.Equal([4, 5, 1, 2], Enumerable.Range(0, 4).Select(_ => policy.SelectVictim(newcomer: 3)));
    }
}
