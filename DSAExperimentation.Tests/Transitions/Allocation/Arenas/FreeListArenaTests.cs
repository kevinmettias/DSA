using DSAExperimentation.Transitions.Allocation.Arenas;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The free-list arena's own edges: an insertion reuses the most recently freed slot at a new generation, so the old
// handle stays stale; the default handle never resolves; a removal succeeds once; and a removed value is gone. The law
// suite holds the rest.
public sealed partial class FreeListArenaTests
{
    [Fact]
    public void TryInsert_AfterTwoRemovals_ReusesTheLastFreedSlotAtANewGeneration()
    {
        var arena = new FreeListArena<int>();
        var freedLast = InsertTwoAndRemoveBoth(arena);
        arena.TryInsert(3, out var reused);

        Assert.Equal((freedLast.Index, freedLast.Generation + 1, false), (reused.Index, reused.Generation, arena.Contains(freedLast)));
    }

    [Fact]
    public void Contains_TheDefaultHandle_IsFalse()
    {
        var arena = new FreeListArena<int>();
        arena.TryInsert(5, out _);

        Assert.False(arena.Contains(default));
    }

    [Fact]
    public void Remove_ALiveHandle_SucceedsOnceOnly()
    {
        var arena = new FreeListArena<int>();
        arena.TryInsert(5, out var handle);

        Assert.Equal((true, false), (arena.Remove(handle), arena.Remove(handle)));
    }

    [Fact]
    public void TryGet_AfterRemove_IsFalse()
    {
        var arena = new FreeListArena<int>();
        arena.TryInsert(5, out var handle);
        arena.Remove(handle);

        Assert.Equal((false, 0), (arena.TryGet(handle, out _), arena.Count));
    }

    [Fact]
    public void TrySet_ALiveHandle_ReplacesItsValue()
    {
        var arena = new FreeListArena<int>();
        arena.TryInsert(5, out var handle);
        arena.TrySet(handle, 8);

        Assert.Equal((true, 8), (arena.TryGet(handle, out var value), value));
    }

    [Fact]
    public void FreeListArena_ACallerScope_StampsEveryHandle()
    {
        var arena = new FreeListArena<int>(7);
        arena.TryInsert(5, out var handle);

        Assert.Equal(7, handle.Scope);
    }

    [Fact]
    public void FreeListArena_ScopeZero_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new FreeListArena<int>(0));

    // Inserts two values and removes the first and then the second, answering the second's handle.
    private static ArenaHandle InsertTwoAndRemoveBoth(FreeListArena<int> arena)
    {
        var handles = new ArenaHandle[2];

        for (var value = 0; value < handles.Length; value++)
        {
            arena.TryInsert(value, out handles[value]);
        }

        foreach (var handle in handles)
        {
            arena.Remove(handle);
        }

        return handles[^1];
    }
}
