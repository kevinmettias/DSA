using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

public sealed partial class ClockProEvictionPolicyTests
{
    private static readonly Func<int, ClockProEvictionPolicy<int>> Create = capacity => new(capacity);

    [Fact]
    public void SelectVictim_OnAnyTrace_FollowsJiangChenAndZhang() => EvictionPolicyLaws.FollowsItsPaper(Create, capacity => new Paper(capacity));

    [Fact]
    public void SelectVictim_KeysThatNeverComeBack_LeaveInTheOrderTheyCame()
    {
        var policy = new ClockProEvictionPolicy<int>(3);
        policy.OnInsert(1);
        policy.OnInsert(2);
        policy.OnInsert(3);

        Assert.Equal(1, policy.SelectVictim(newcomer: 4));
        policy.OnInsert(4);
        Assert.Equal(2, policy.SelectVictim(newcomer: 5));
    }

    [Fact]
    public void OnInsert_AKeyStillOnTrial_IsHotAndOutlastsTheColdOnes()
    {
        var policy = new ClockProEvictionPolicy<int>(3);
        policy.OnInsert(1);
        policy.OnInsert(2);
        policy.OnInsert(3);
        Assert.Equal(1, policy.SelectVictim(newcomer: 4));
        policy.OnInsert(4);

        // 1 comes back while its name is kept, for 2; then 3, 4 and all that follow go before it does.
        Assert.Equal(2, policy.SelectVictim(newcomer: 1));
        policy.OnInsert(1);
        Assert.Equal(3, policy.SelectVictim(newcomer: 5));
        policy.OnInsert(5);
        Assert.Equal(4, policy.SelectVictim(newcomer: 6));
        policy.OnInsert(6);
        Assert.Equal(5, policy.SelectVictim(newcomer: 7));
    }

    [Fact]
    public void OnAccess_AMarkedColdKey_TurnsHotInsteadOfLeaving()
    {
        var policy = new ClockProEvictionPolicy<int>(3);
        policy.OnInsert(1);
        policy.OnInsert(2);
        policy.OnInsert(3);
        policy.OnAccess(1);

        Assert.Equal(2, policy.SelectVictim(newcomer: 4));
        policy.OnInsert(4);
        Assert.Equal(3, policy.SelectVictim(newcomer: 5));
        policy.OnInsert(5);
        Assert.Equal(4, policy.SelectVictim(newcomer: 6));
    }

    [Fact]
    public void OnRemove_AmongSetsAndReads_LeavesOnlyHeldKeysToName() => EvictionPolicyLaws.NamesOnlyHeldKeys(Create);

    [Fact]
    public void SelectVictim_OnAnyTrace_HitsNoMoreThanForesight() => EvictionPolicyLaws.HitsNoMoreThanForesight(Create);

    [Fact]
    public void OnAccess_AKeyUsedAgain_IsKeptThroughAScan() => Assert.Equal(40, EvictionPolicyLaws.KeptThroughAScan(Create));

    [Fact]
    public void SelectVictim_ALoopTooLongToFit_StillHitsManyTimes()
    {
        // As LIRS does and recency and the plain clock do not, which is what it was made for.
        var loop = EvictionPolicyLaws.Loop(100);
        var most = CacheReadings.MostHits(loop, 100);

        Assert.Equal(0, EvictionPolicyLaws.Hits(_ => new ClockEvictionPolicy<int>(), 100, loop));
        Assert.InRange(EvictionPolicyLaws.Hits(Create, 100, loop), most / 2, most);
    }

    [Fact]
    public void ClockProEvictionPolicy_NoRoom_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new ClockProEvictionPolicy<int>(0));

    // The clock as drawn: pages that stay where they are on a ring, and three hands given by their places on it.
    private sealed class Paper(int capacity) : EvictionPolicyLaws.IPaperRule
    {
        private const int Hot = 0;
        private const int Cold = 1;
        private const int Trial = 2;
        private readonly List<Page> _ring = [];
        private readonly int[] _hands = new int[3];
        private int _coldShare = 1;

        public int? Request(int key)
        {
            if (_ring.Find(page => page.Key == key && page.IsHeld) is { } held)
            {
                held.IsUsed = true;
                return null;
            }

            int? victim = _ring.Count(page => page.IsHeld) == capacity ? GiveUp() : null;
            var name = _ring.FindIndex(page => page.Key == key);

            if (name >= 0)
            {
                RemoveAt(name);
                GrowColdShare();
            }

            AddBehindTheHotHand(new() { Key = key, IsHot = name >= 0, IsOnTrial = name < 0 });
            CoolHotPages();

            while (_ring.Count(page => !page.IsHeld) > capacity)
            {
                MoveUntil(Trial, page => page.IsOnTrial);
                EndTrial(Trial);
            }

            return victim;
        }

        private int GiveUp()
        {
            while (true)
            {
                if (!_ring.Exists(page => page.IsHeld && !page.IsHot))
                {
                    CoolOne();
                }

                MoveUntil(Cold, page => page.IsHeld && !page.IsHot);
                var page = _ring[_hands[Cold]];

                if (!page.IsUsed)
                {
                    page.IsHeld = false;
                    LeaveIfOver(Cold);
                    return page.Key;
                }

                RemoveAt(_hands[Cold]);

                if (page.IsOnTrial)
                {
                    GrowColdShare();
                }

                AddBehindTheHotHand(new() { Key = page.Key, IsHot = page.IsOnTrial, IsOnTrial = !page.IsOnTrial });
                CoolHotPages();
            }
        }

        private void GrowColdShare() => _coldShare = Math.Min(Math.Max(1, capacity - 1), _coldShare + 1);

        private void CoolHotPages()
        {
            while (_ring.Count(page => page.IsHot) > capacity - _coldShare)
            {
                CoolOne();
            }
        }

        private void CoolOne()
        {
            while (true)
            {
                var page = _ring[_hands[Hot]];
                var wasUsed = page.IsUsed;

                if (page.IsOnTrial)
                {
                    var isName = !page.IsHeld;
                    EndTrial(Hot);

                    if (isName)
                    {
                        continue;
                    }
                }

                var place = _hands[Hot];

                foreach (var hand in new[] { Hot, Cold, Trial })
                {
                    _hands[hand] = _hands[hand] == place ? (place + 1) % _ring.Count : _hands[hand];
                }

                if (!page.IsHot)
                {
                    continue;
                }

                page.IsUsed = false;

                if (!wasUsed)
                {
                    page.IsHot = false;
                    return;
                }
            }
        }

        private void EndTrial(int hand)
        {
            var page = _ring[_hands[hand]];
            page.IsOnTrial = false;
            _coldShare = page.IsUsed ? _coldShare : Math.Max(1, _coldShare - 1);

            if (hand == Trial || !page.IsHeld)
            {
                LeaveIfOver(hand);
            }
        }

        // The hand goes on to the next page, whether this one stays, held or as a name, or goes.
        private void LeaveIfOver(int hand)
        {
            var place = _hands[hand];

            if (!_ring[place].IsHeld && !_ring[place].IsOnTrial)
            {
                RemoveAt(place);
            }
            else
            {
                _hands[hand] = (place + 1) % _ring.Count;
            }
        }

        private void MoveUntil(int hand, Predicate<Page> isWanted)
        {
            while (!isWanted(_ring[_hands[hand]]))
            {
                _hands[hand] = (_hands[hand] + 1) % _ring.Count;
            }
        }

        private void AddBehindTheHotHand(Page page)
        {
            var place = _hands[Hot];
            _ring.Insert(place, page);

            if (_ring.Count == 1)
            {
                return;
            }

            foreach (var hand in new[] { Hot, Cold, Trial })
            {
                _hands[hand] += _hands[hand] >= place ? 1 : 0;
            }
        }

        private void RemoveAt(int place)
        {
            _ring.RemoveAt(place);

            foreach (var hand in new[] { Hot, Cold, Trial })
            {
                _hands[hand] -= _hands[hand] > place ? 1 : 0;
                _hands[hand] = _hands[hand] == _ring.Count ? 0 : _hands[hand];
            }
        }

        private sealed class Page
        {
            public required int Key { get; init; }
            public bool IsHeld { get; set; } = true;
            public required bool IsHot { get; set; }
            public required bool IsOnTrial { get; set; }
            public bool IsUsed { get; set; }
        }
    }
}
