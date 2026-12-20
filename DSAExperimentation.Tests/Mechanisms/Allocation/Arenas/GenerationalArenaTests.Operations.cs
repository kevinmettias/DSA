using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Mechanisms.Allocation.Arenas;
using DSAExperimentation.Tests.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.Allocation.Arenas;

// The arena's cost in its injected slot allocator's operations (the review's findings 7.1 and 7.3): each
// request makes a bounded number of calls on the allocator it composes - an insert allocates once,
// a removal releases the slot once when the generation rule advances, and reads, writes,
// containment checks and refusals make no allocator call. A mutant that allocates or releases extra
// slots, or calls the allocator on a read, fails here with its answers unchanged.
public sealed partial class GenerationalArenaTests
{
    [Fact]
    public void TryInsert_PerItem_AllocatesOnce()
    {
        var allocator = new CountingAllocator();
        var arena = new GenerationalArena<string, CountingAllocator, WrappingGenerations>(allocator);

        for (var item = 0; item < 20; item++)
        {
            var before = allocator.Counter.Snapshot();
            Assert.True(arena.TryInsert($"v{item}", out _));
            Assert.Equal(new Dictionary<string, int> { [nameof(IAllocator<int>.TryAllocate)] = 1 }, allocator.Counter.Since(before));
        }
    }

    [Fact]
    public void DenseArena_TryInsert_PerItem_AllocatesOnce()
    {
        var allocator = new CountingAllocator();
        var arena = new DenseGenerationalArena<string, CountingAllocator>(allocator);

        for (var item = 0; item < 20; item++)
        {
            var before = allocator.Counter.Snapshot();
            Assert.True(arena.TryInsert($"v{item}", out _));
            Assert.Equal(new Dictionary<string, int> { [nameof(IAllocator<int>.TryAllocate)] = 1 }, allocator.Counter.Since(before));
        }
    }

    [Fact]
    public void DenseArena_ReadsWritesAndRemove_UseTheAllocatorAsTheSlotArenaDoes()
    {
        var allocator = new CountingAllocator();
        var arena = new DenseGenerationalArena<string, CountingAllocator>(allocator);
        Assert.True(arena.TryInsert("a", out var first));
        Assert.True(arena.TryInsert("b", out _));
        var before = allocator.Counter.Snapshot();

        Assert.True(arena.TryGet(first, out _));
        Assert.True(arena.TrySet(first, "w"));
        Assert.True(arena.Contains(first));
        Assert.Empty(allocator.Counter.Since(before));

        Assert.True(arena.Remove(first));
        Assert.Equal(new Dictionary<string, int> { [nameof(IAllocator<int>.TryRelease)] = 1 }, allocator.Counter.Since(before));

        var stale = allocator.Counter.Snapshot();
        Assert.False(arena.Remove(first));
        Assert.Empty(allocator.Counter.Since(stale));
    }

    [Fact]
    public void ReadsWritesContainmentAndRefusals_MakeNoAllocatorCall()
    {
        var allocator = new CountingAllocator();
        var arena = new GenerationalArena<string, CountingAllocator, WrappingGenerations>(allocator);
        Assert.True(arena.TryInsert("v", out var handle));
        var before = allocator.Counter.Snapshot();

        Assert.True(arena.TryGet(handle, out _));
        Assert.True(arena.TrySet(handle, "w"));
        Assert.True(arena.Contains(handle));
        Assert.False(arena.TryGet(default, out _));
        Assert.False(arena.TrySet(default, "x"));
        Assert.False(arena.Remove(default));
        Assert.Empty(allocator.Counter.Since(before));
    }

    [Fact]
    public void Remove_WithWrappingGenerations_ReleasesTheSlotOnce()
    {
        var allocator = new CountingAllocator();
        var arena = new GenerationalArena<string, CountingAllocator, WrappingGenerations>(allocator);
        Assert.True(arena.TryInsert("v", out var handle));
        var before = allocator.Counter.Snapshot();

        Assert.True(arena.Remove(handle));
        Assert.Equal(new Dictionary<string, int> { [nameof(IAllocator<int>.TryRelease)] = 1 }, allocator.Counter.Since(before));

        var stale = allocator.Counter.Snapshot();
        Assert.False(arena.Remove(handle));
        Assert.Empty(allocator.Counter.Since(stale));
    }

    // A smallest-free allocator that counts the calls made on it through the allocator contract.
    private sealed class CountingAllocator : IAllocator<int>
    {
        private readonly SmallestFreeAllocator _allocator = new(0);

        public CallCounter Counter { get; } = new();

        public bool TryAllocate(out int number)
        {
            Counter.Count(nameof(TryAllocate));
            return _allocator.TryAllocate(out number);
        }

        public bool TryRelease(int number)
        {
            Counter.Count(nameof(TryRelease));
            return _allocator.TryRelease(number);
        }
    }
}
