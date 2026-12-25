using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

public sealed partial class LirsEvictionPolicyTests
{
    private static readonly Func<int, LirsEvictionPolicy<int>> Create = capacity => new(capacity);

    [Fact]
    public void SelectVictim_OnAnyTrace_FollowsJiangAndZhang() => EvictionPolicyLaws.FollowsItsPaper(Create, capacity => new Paper(capacity, 1, 2 * capacity));

    [Fact]
    public void OnRemove_AmongSetsAndReads_LeavesOnlyHeldKeysToName() => EvictionPolicyLaws.NamesOnlyHeldKeys(Create);

    [Fact]
    public void SelectVictim_OnAnyTrace_HitsNoMoreThanForesight() => EvictionPolicyLaws.HitsNoMoreThanForesight(Create);

    [Fact]
    public void OnAccess_AKeyUsedAgain_IsKeptThroughAScan() => Assert.Equal(40, EvictionPolicyLaws.KeptThroughAScan(Create));

    [Fact]
    public void SelectVictim_ALoopTooLongToFit_KeepsAllButOneEntryHitting()
    {
        // 151 keys round and round in 100 places: recency hits none, and 99 low keys hit every time round.
        var loop = EvictionPolicyLaws.Loop(100);

        Assert.Equal(0, EvictionPolicyLaws.Hits(_ => new LruEvictionPolicy<int>(), 100, loop));
        Assert.Equal(loop.Skip(151).Count(key => key < 99), EvictionPolicyLaws.Hits(Create, 100, loop));
    }

    [Fact]
    public void LirsEvictionPolicy_NoRoom_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LirsEvictionPolicy<int>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LirsEvictionPolicy<int>(1, -1));
    }

    // The stack S and the queue Q of the paper, S with its status letters; tops and ends last.
    private sealed class Paper(int capacity, int resident, int mostNames) : EvictionPolicyLaws.IPaperRule
    {
        private readonly List<int> _s = [];
        private readonly List<int> _q = [];
        private readonly HashSet<int> _lir = [];
        private readonly List<int> _names = [];

        public int? Request(int x)
        {
            int? victim = null;

            if (_lir.Contains(x))
            {
                Push(x);
            }
            else
            {
                var isHeld = _q.Contains(x);

                if (!isHeld && _lir.Count + _q.Count == capacity)
                {
                    victim = _q[0];
                    _q.RemoveAt(0);

                    if (_s.Contains(victim.Value))
                    {
                        _names.Add(victim.Value);
                    }
                }

                _names.Remove(x);
                var isInStack = _s.Contains(x);
                Push(x);

                if (_lir.Count < capacity - resident)
                {
                    _lir.Add(x);
                }
                else if (isInStack && capacity > resident)
                {
                    _q.Remove(x);
                    _lir.Add(x);
                    _lir.Remove(_s[0]);
                    _q.Add(_s[0]);
                }
                else
                {
                    _q.Remove(x);
                    _q.Add(x);
                }
            }

            Prune();

            if (_names.Count > mostNames)
            {
                _s.Remove(_names[0]);
                _names.RemoveAt(0);
            }

            return victim;
        }

        private void Push(int x)
        {
            _s.Remove(x);
            _s.Add(x);
        }

        private void Prune()
        {
            while (_s.Count > 0 && !_lir.Contains(_s[0]))
            {
                _names.Remove(_s[0]);
                _s.RemoveAt(0);
            }
        }
    }
}
