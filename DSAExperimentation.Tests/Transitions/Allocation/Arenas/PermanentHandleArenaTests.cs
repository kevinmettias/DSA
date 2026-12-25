using DSAExperimentation.Transitions.Allocation;
using DSAExperimentation.Transitions.Allocation.Arenas;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The refinement's laws (program S, R9): every handle carries the caller's scope, the default scope is refused, a handle
// never resolves once its value is removed - checked under a retiring rule that spends a slot's generations in two
// removals, so slots retire throughout a seeded script - and two arenas with one scope, fed one script, issue one
// sequence of handles: identities that replay.
public sealed partial class PermanentHandleArenaTests
{
    private const int Seed = 2026;
    private const int Steps = 2_000;
    private const int CallersScope = 42;

    [Fact]
    public void Scope_IsTheCallersAndEveryHandleCarriesIt()
    {
        var arena = new PermanentHandleArena<int, SmallestFreeAllocator, RetiringGenerations>(new SmallestFreeAllocator(0), CallersScope);

        var handles = Run(arena, new Random(Seed));

        Assert.Equal(CallersScope, arena.Scope);
        Assert.All(handles, handle => Assert.Equal(CallersScope, handle.Scope));
    }

    [Fact]
    public void PermanentHandleArena_RefusesTheDefaultScope() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PermanentHandleArena<int, SmallestFreeAllocator, RetiringGenerations>(new SmallestFreeAllocator(0), 0));

    // A wrap would go back to the first generation, far below the spent handles' generations, so no script short of 2^31
    // reuses could watch an old handle match again; what a script can watch is the cause - a slot's generations strictly
    // increasing, so a spent slot is never issued again.
    [Fact]
    public void Remove_AHandle_NeverResolvesAgainAsSlotsRetire()
    {
        var arena = new PermanentHandleArena<int, SmallestFreeAllocator, NearlySpentRetiring>(new SmallestFreeAllocator(0), CallersScope);
        var random = new Random(Seed);
        var live = new List<ArenaHandle>();
        var removed = new List<ArenaHandle>();
        var lastGeneration = new Dictionary<int, int>();

        for (var step = 0; step < Steps; step++)
        {
            Step(arena, random, live, removed);
            Assert.DoesNotContain(removed, arena.Contains);
            AssertGenerationsRise(live, lastGeneration);
        }
    }

    // The newest live handle's generation is above every generation its slot was issued before.
    private static void AssertGenerationsRise(List<ArenaHandle> live, Dictionary<int, int> lastGeneration)
    {
        if (live.Count == 0)
        {
            return;
        }

        var newest = live[^1];

        if (lastGeneration.TryGetValue(newest.Index, out var before) && before != newest.Generation)
        {
            Assert.True(newest.Generation > before, $"slot {newest.Index} reissued at {newest.Generation} after {before}");
        }

        lastGeneration[newest.Index] = newest.Generation;
    }

    [Fact]
    public void TryInsert_ReplayedWithTheSameScope_IssuesTheSameHandles()
    {
        var first = new PermanentHandleArena<int, SmallestFreeAllocator, RetiringGenerations>(new SmallestFreeAllocator(0), CallersScope);
        var second = new PermanentHandleArena<int, SmallestFreeAllocator, RetiringGenerations>(new SmallestFreeAllocator(0), CallersScope);

        Assert.Equal(Run(first, new Random(Seed)), Run(second, new Random(Seed)));
    }

    // A seeded script of insertions and removals, two in three inserting; answers every handle issued, the live ones in
    // the order they were issued and then the removed ones in the order they were removed.
    private static List<ArenaHandle> Run<TGenerations>(PermanentHandleArena<int, SmallestFreeAllocator, TGenerations> arena, Random random)
        where TGenerations : struct, IRetiringGenerationRule
    {
        var live = new List<ArenaHandle>();
        var removed = new List<ArenaHandle>();

        for (var step = 0; step < Steps; step++)
        {
            Step(arena, random, live, removed);
        }

        return [.. live, .. removed];
    }

    // One step: insert a value, or remove a live handle chosen at random.
    private static void Step<TGenerations>(
        PermanentHandleArena<int, SmallestFreeAllocator, TGenerations> arena, Random random, List<ArenaHandle> live, List<ArenaHandle> removed)
        where TGenerations : struct, IRetiringGenerationRule
    {
        if (live.Count == 0 || random.Next(3) > 0)
        {
            Assert.True(arena.TryInsert(random.Next(), out var handle));
            live.Add(handle);
            return;
        }

        var index = random.Next(live.Count);
        Assert.True(arena.Remove(live[index]));
        removed.Add(live[index]);
        live.RemoveAt(index);
    }

    // The retiring rule, starting one generation short of int.MaxValue, so a slot retires after two removals.
    private readonly struct NearlySpentRetiring : IRetiringGenerationRule
    {
        public static int First => int.MaxValue - 1;

        public static bool TryAdvance(int generation, out int next) => RetiringGenerations.TryAdvance(generation, out next);
    }
}
