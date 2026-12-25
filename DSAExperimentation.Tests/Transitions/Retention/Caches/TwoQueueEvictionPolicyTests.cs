using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

public sealed partial class TwoQueueEvictionPolicyTests
{
    private static readonly Func<int, TwoQueueEvictionPolicy<int>> Create = capacity => new(capacity);

    [Fact]
    public void SelectVictim_OnAnyTrace_FollowsJohnsonAndShasha() =>
        EvictionPolicyLaws.FollowsItsPaper(Create, capacity => new Paper(capacity, Math.Max(1, capacity / 4), Math.Max(1, capacity / 2)));

    [Fact]
    public void OnRemove_AmongSetsAndReads_LeavesOnlyHeldKeysToName() => EvictionPolicyLaws.NamesOnlyHeldKeys(Create);

    [Fact]
    public void SelectVictim_OnAnyTrace_HitsNoMoreThanForesight() => EvictionPolicyLaws.HitsNoMoreThanForesight(Create);

    [Fact]
    public void OnInsert_AKeyThatCameBack_IsKeptThroughAScan() => Assert.Equal(40, EvictionPolicyLaws.KeptThroughAScan(Create));

    [Fact]
    public void OnAccess_WhileWaiting_CountsForNothing()
    {
        var policy = new TwoQueueEvictionPolicy<int>(mostWaiting: 1, mostRemembered: 4);
        policy.OnInsert(1);
        policy.OnInsert(2);
        policy.OnAccess(1);

        Assert.Equal(1, policy.SelectVictim(newcomer: 3));
    }

    [Fact]
    public void TwoQueueEvictionPolicy_NoRoom_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TwoQueueEvictionPolicy<int>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TwoQueueEvictionPolicy<int>(0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TwoQueueEvictionPolicy<int>(1, 0));
    }

    // The paper's figure: A1in and A1out first in first out, Am by recency; heads last here.
    private sealed class Paper(int capacity, int kin, int kout) : EvictionPolicyLaws.IPaperRule
    {
        private readonly List<int> _in = [];
        private readonly List<int> _out = [];
        private readonly List<int> _main = [];

        public int? Request(int key)
        {
            if (_main.Remove(key))
            {
                _main.Add(key);
                return null;
            }

            if (_in.Contains(key))
            {
                return null;
            }

            var isRemembered = _out.Contains(key);
            var victim = Reclaim();
            _out.Remove(key);
            (isRemembered ? _main : _in).Add(key);

            // One name over is allowed while the key it belongs to is being placed.
            if (_out.Count > kout)
            {
                _out.RemoveAt(0);
            }

            return victim;
        }

        private int? Reclaim()
        {
            if (_in.Count + _main.Count < capacity)
            {
                return null;
            }

            var from = _in.Count > kin || _main.Count == 0 ? _in : _main;
            var victim = from[0];
            from.RemoveAt(0);

            if (from == _in)
            {
                _out.Add(victim);
            }

            return victim;
        }
    }
}
