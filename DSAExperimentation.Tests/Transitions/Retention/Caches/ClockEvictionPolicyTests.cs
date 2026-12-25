using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

public sealed partial class ClockEvictionPolicyTests
{
    private static readonly Func<int, ClockEvictionPolicy<int>> Create = _ => new();

    [Fact]
    public void SelectVictim_OnAnyTrace_FollowsAHandGoingRound() => EvictionPolicyLaws.FollowsItsPaper(Create, capacity => new Paper(capacity));

    [Fact]
    public void OnRemove_AmongSetsAndReads_LeavesOnlyHeldKeysToName() => EvictionPolicyLaws.NamesOnlyHeldKeys(Create);

    [Fact]
    public void SelectVictim_OnAnyTrace_HitsNoMoreThanForesight() => EvictionPolicyLaws.HitsNoMoreThanForesight(Create);

    [Fact]
    public void OnRemove_AUsedKey_ForgetsItsUse()
    {
        var policy = new ClockEvictionPolicy<int>();
        policy.OnInsert(1);
        policy.OnAccess(1);
        policy.OnRemove(1);
        policy.OnInsert(1);
        policy.OnInsert(2);

        Assert.Equal(1, policy.SelectVictim(newcomer: 3));
    }

    // The clock as drawn: a fixed ring of slots, a use bit each, and a hand.
    private sealed class Paper(int capacity) : EvictionPolicyLaws.IPaperRule
    {
        private readonly List<(int Key, bool IsUsed)> _ring = [];
        private int _hand;

        public int? Request(int key)
        {
            var slot = _ring.FindIndex(entry => entry.Key == key);

            if (slot >= 0)
            {
                _ring[slot] = (key, true);
                return null;
            }

            if (_ring.Count < capacity)
            {
                _ring.Add((key, false));
                return null;
            }

            while (_ring[_hand].IsUsed)
            {
                _ring[_hand] = (_ring[_hand].Key, false);
                _hand = (_hand + 1) % capacity;
            }

            var victim = _ring[_hand].Key;
            _ring[_hand] = (key, false);
            _hand = (_hand + 1) % capacity;

            return victim;
        }
    }
}
