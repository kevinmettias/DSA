using DSAExperimentation.Transitions.Allocation;
using DSAExperimentation.Transitions.Allocation.Arenas;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The general arena over the free-list allocator against the fused free-list arena (the review of 2026-12-09, its
// composition boundaries): under one caller scope a fixed churn issues equal handles from both - the same slots, by the
// same rule, in the same order - so GenerationalArenaBenchmarks' free-list pair differs by the composition alone.
public sealed partial class GenerationalArenaTests
{
    private const int ChurnSize = 3;

    [Fact]
    public void TryInsert_OverTheFreeListAllocator_IssuesTheFusedArenasHandles()
    {
        var composed = new GenerationalArena<int, FreeListAllocator, WrappingGenerations>(new FreeListAllocator(), CallerScope);
        var fused = new FreeListArena<int>(CallerScope);

        Assert.Equal(HandlesOf(fused), HandlesOf(composed));
    }

    // The handles one fixed churn issues: three values in, the first and third out, then three more in.
    private static ArenaHandle[] HandlesOf(IGenerationalArena<int> arena)
    {
        var first = InsertChurn(arena);
        arena.Remove(first[0]);
        arena.Remove(first[^1]);

        return [.. first, .. InsertChurn(arena)];
    }

    // Inserts the churn's values, answering the handle each was issued.
    private static ArenaHandle[] InsertChurn(IGenerationalArena<int> arena)
    {
        var handles = new ArenaHandle[ChurnSize];

        for (var value = 0; value < ChurnSize; value++)
        {
            arena.TryInsert(value, out handles[value]);
        }

        return handles;
    }
}
