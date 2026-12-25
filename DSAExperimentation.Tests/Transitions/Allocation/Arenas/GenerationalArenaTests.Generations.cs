using DSAExperimentation.Transitions.Allocation.Arenas;
using SmallestFree = DSAExperimentation.Transitions.Allocation.SmallestFreeAllocator;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The general arena under its two generation rules (the review of 2026-12-09, its identity strategies): a rule that starts
// one generation short of int.MaxValue spends a slot's generations in two removals, so the retiring rule's refusal - the
// slot never handed out again, its handles stale for good - and the wrapping rule's return to the first generation show.
public sealed partial class GenerationalArenaTests
{
    [Fact]
    public void Remove_UnderTheRetiringRule_RetiresASpentSlotForGood()
    {
        var arena = new GenerationalArena<int, SmallestFree, NearlySpentRetiring>(new SmallestFree(0));
        var spent = SpendTheFirstSlot(arena);
        arena.TryInsert(3, out var next);

        Assert.Equal((0, 1, false), (spent.Index, next.Index, arena.Contains(spent)));
    }

    [Fact]
    public void Remove_UnderTheWrappingRule_ReusesASpentSlotAtTheFirstGeneration()
    {
        var arena = new GenerationalArena<int, SmallestFree, NearlySpentWrapping>(new SmallestFree(0));
        var spent = SpendTheFirstSlot(arena);
        arena.TryInsert(3, out var next);

        Assert.Equal((spent.Index, 1), (next.Index, next.Generation));
    }

    // Inserts into and removes from the first slot twice, so a nearly spent rule spends it; answers the last handle removed.
    private static ArenaHandle SpendTheFirstSlot<TGenerations>(GenerationalArena<int, SmallestFree, TGenerations> arena)
        where TGenerations : struct, IGenerationRule
    {
        ArenaHandle spent = default;

        for (var round = 0; round < 2; round++)
        {
            arena.TryInsert(round, out spent);
            arena.Remove(spent);
        }

        return spent;
    }

    // The retiring rule, starting one generation short of int.MaxValue.
    private readonly struct NearlySpentRetiring : IGenerationRule
    {
        public static int First => int.MaxValue - 1;

        public static bool TryAdvance(int generation, out int next) => RetiringGenerations.TryAdvance(generation, out next);
    }

    // The wrapping rule, starting one generation short of int.MaxValue.
    private readonly struct NearlySpentWrapping : IGenerationRule
    {
        public static int First => int.MaxValue - 1;

        public static bool TryAdvance(int generation, out int next) => WrappingGenerations.TryAdvance(generation, out next);
    }
}
