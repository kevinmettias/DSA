using DSAExperimentation.Mechanisms.Caches;

namespace DSAExperimentation.Tests.Mechanisms.Caches;

public sealed partial class ClockProEvictionPolicyTests
{
    private static readonly Func<int, ClockProEvictionPolicy<int>> Create = capacity => new(capacity);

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
}
