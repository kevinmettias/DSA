using DSAExperimentation.Transitions.Allocation.Arenas;
using SmallestFree = DSAExperimentation.Transitions.Allocation.SmallestFreeAllocator;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The general arena under a caller's scope (the review of 2026-12-09, its caller-defined identity scopes): the scope
// stamps every handle, so a replayed sequence of operations issues equal handles with no shared counter behind them, and
// scope 0, the default handle's, is refused.
public sealed partial class GenerationalArenaTests
{
    private const int CallerScope = 7;

    [Fact]
    public void Constructor_ACallerScope_StampsEveryHandle()
    {
        var arena = new GenerationalArena<int, SmallestFree, WrappingGenerations>(new SmallestFree(0), CallerScope);
        arena.TryInsert(1, out var handle);

        Assert.Equal(CallerScope, handle.Scope);
    }

    [Fact]
    public void Constructor_TheSameCallerScopeReplayed_IssuesEqualHandles() => Assert.Equal(Replay(), Replay());

    [Fact]
    public void Constructor_ScopeZero_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GenerationalArena<int, SmallestFree, WrappingGenerations>(new SmallestFree(0), 0));

    // One insertion, its removal and a second insertion in a fresh arena under the caller's scope; answers both handles.
    private static (ArenaHandle First, ArenaHandle Second) Replay()
    {
        var arena = new GenerationalArena<int, SmallestFree, WrappingGenerations>(new SmallestFree(0), CallerScope);
        arena.TryInsert(1, out var first);
        arena.Remove(first);
        arena.TryInsert(2, out var second);
        return (first, second);
    }
}
