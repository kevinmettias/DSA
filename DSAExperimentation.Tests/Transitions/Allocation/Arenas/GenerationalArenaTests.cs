using DSAExperimentation.Transitions.Allocation;
using DSAExperimentation.Transitions.Allocation.Arenas;
using SmallestFree = DSAExperimentation.Transitions.Allocation.SmallestFreeAllocator;

using StringArena = DSAExperimentation.Transitions.Allocation.Arenas.GenerationalArena<
    string, DSAExperimentation.Transitions.Allocation.SmallestFreeAllocator,
    DSAExperimentation.Transitions.Allocation.Arenas.WrappingGenerations>;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The arena's law: a handle resolves exactly while its value is held. Under random inserts, reads,
// replacements and removals the arena answers as a dictionary keyed by handle, and every handle ever
// removed stays stale even after its slot has been reused - which the run checks actually happened.
public sealed partial class GenerationalArenaTests
{
    private const int Operations = 4000;
    private const int OperationKinds = 4;
    private const int Seed = 2026;
    private const int BoundedCapacity = 2;

    [Fact]
    public void Arena_UnderRandomOperations_AnswersAsADictionaryAndKeepsRemovedHandlesStale()
    {
        var arena = new StringArena(new SmallestFree(0));
        var model = new Dictionary<ArenaHandle, string>();
        var removed = new List<ArenaHandle>();
        var random = new Random(Seed);
        var reusedSlot = false;

        for (var operation = 0; operation < Operations; operation++)
        {
            var kind = model.Count == 0 ? 0 : random.Next(OperationKinds);
            var held = model.Count == 0 ? default : model.Keys.ElementAt(random.Next(model.Count));

            switch (kind)
            {
                case 0:
                    Assert.True(arena.TryInsert($"v{operation}", out var handle));
                    Assert.False(model.ContainsKey(handle));
                    reusedSlot |= removed.Any(old => old.Index == handle.Index);
                    model[handle] = $"v{operation}";
                    break;
                case 1:
                    Assert.True(arena.TryGet(held, out var value));
                    Assert.Equal(model[held], value);
                    break;
                case 2:
                    Assert.True(arena.TrySet(held, $"w{operation}"));
                    model[held] = $"w{operation}";
                    break;
                default:
                    Assert.True(arena.Remove(held));
                    model.Remove(held);
                    removed.Add(held);
                    break;
            }

            Assert.Equal(model.Count, arena.Count);
        }

        Assert.True(reusedSlot);
        Assert.All(removed, stale =>
        {
            Assert.False(arena.Contains(stale));
            Assert.False(arena.TryGet(stale, out _));
            Assert.False(arena.TrySet(stale, "x"));
            Assert.False(arena.Remove(stale));
        });
    }

    [Fact]
    public void Arena_DefaultHandle_NeverResolves()
    {
        var arena = new StringArena(new SmallestFree(0));
        arena.TryInsert("first", out var first);

        Assert.Equal(0, first.Index);
        Assert.False(arena.Contains(default));
        Assert.False(arena.TryGet(default, out _));
    }

    [Fact]
    public void Arena_RemovedSlotReused_TheOldHandleDoesNotReachTheNewValue()
    {
        var arena = new StringArena(new SmallestFree(0));
        arena.TryInsert("old", out var old);
        arena.Remove(old);

        arena.TryInsert("new", out var reused);

        Assert.Equal(old.Index, reused.Index);
        Assert.NotEqual(old.Generation, reused.Generation);
        Assert.False(arena.TryGet(old, out _));
        Assert.True(arena.TryGet(reused, out var value));
        Assert.Equal("new", value);
    }

    [Fact]
    public void Arena_OverABoundedAllocator_RefusesWhenFullAndAcceptsAfterARemoval()
    {
        var arena = new GenerationalArena<int, BoundedAllocator, WrappingGenerations>(new BoundedAllocator(BoundedCapacity));
        Assert.True(arena.TryInsert(1, out var first));
        Assert.True(arena.TryInsert(2, out _));

        Assert.False(arena.TryInsert(3, out var refused));
        Assert.Equal(default, refused);

        arena.Remove(first);
        Assert.True(arena.TryInsert(3, out var third));
        Assert.Equal(first.Index, third.Index);
        Assert.Equal(BoundedCapacity, arena.Count);
    }
}
