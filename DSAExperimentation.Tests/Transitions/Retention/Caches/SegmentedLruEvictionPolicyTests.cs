using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

public sealed partial class SegmentedLruEvictionPolicyTests
{
    private static readonly Func<int, SegmentedLruEvictionPolicy<int>> Create = capacity => new(capacity * 4 / 5);

    [Fact]
    public void SelectVictim_OnAnyTrace_FollowsKaredlaLoveAndWherry() => EvictionPolicyLaws.FollowsItsPaper(Create, capacity => new Paper(capacity, capacity * 4 / 5));

    [Fact]
    public void OnRemove_AmongSetsAndReads_LeavesOnlyHeldKeysToName() => EvictionPolicyLaws.NamesOnlyHeldKeys(Create);

    [Fact]
    public void SelectVictim_OnAnyTrace_HitsNoMoreThanForesight() => EvictionPolicyLaws.HitsNoMoreThanForesight(Create);

    [Fact]
    public void OnAccess_AKeyUsedAgain_IsKeptThroughAScan() => Assert.Equal(40, EvictionPolicyLaws.KeptThroughAScan(Create));

    [Fact]
    public void NextVictim_TheKeyShown_IsTheOneNamed()
    {
        var policy = new SegmentedLruEvictionPolicy<int>(mostProtected: 1);
        Assert.True(policy.IsEmpty);
        Assert.Throws<InvalidOperationException>(() => policy.NextVictim);
        policy.OnInsert(1);
        policy.OnInsert(2);
        policy.OnAccess(1);

        Assert.Equal(2, policy.NextVictim);
        Assert.Equal(2, policy.NextVictim);
        Assert.Equal(2, policy.SelectVictim(newcomer: 3));
        Assert.Equal(1, policy.NextVictim);
        Assert.False(policy.IsEmpty);
    }

    [Fact]
    public void SegmentedLruEvictionPolicy_AShareBelowZero_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SegmentedLruEvictionPolicy<int>(-1));

    private sealed class Paper(int capacity, int mostProtected) : EvictionPolicyLaws.IPaperRule
    {
        // Each segment by use, the latest last.
        private readonly List<int> _probation = [];
        private readonly List<int> _protected = [];

        public int? Request(int key)
        {
            if (_probation.Remove(key) || _protected.Remove(key))
            {
                _protected.Add(key);

                if (_protected.Count > mostProtected)
                {
                    _probation.Add(_protected[0]);
                    _protected.RemoveAt(0);
                }

                return null;
            }

            int? victim = null;

            if (_probation.Count + _protected.Count == capacity)
            {
                var from = _probation.Count > 0 ? _probation : _protected;
                victim = from[0];
                from.RemoveAt(0);
            }

            _probation.Add(key);
            return victim;
        }
    }
}
