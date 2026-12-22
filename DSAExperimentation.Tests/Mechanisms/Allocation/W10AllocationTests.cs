using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// W10: buddy allocation splits to power-of-two blocks and coalesces released buddies; segregated
// free lists route requests to the smallest fitting size class; slot maps reject stale keys after
// removal and slot reuse.
public sealed class W10AllocationTests
{
    [Fact]
    public void BuddyAllocator_SplitsAndCoalesces()
    {
        var allocator = new BuddyAllocator(16);
        Assert.True(allocator.TryAllocate(4, out var first));
        Assert.True(allocator.TryAllocate(4, out var second));
        Assert.True(allocator.TryAllocate(8, out var third));

        Assert.True(allocator.Release(first));
        Assert.True(allocator.Release(second));
        Assert.True(allocator.Release(third));
        Assert.True(allocator.TryAllocate(16, out var whole));
        Assert.Equal(0, whole);
        Assert.True(allocator.Release(whole));
    }

    [Fact]
    public void SegregatedFreeLists_UseSmallestFittingClass()
    {
        var allocator = new SegregatedFreeListAllocator([8, 16, 32], 2);

        Assert.Equal(0, allocator.ClassOf(5));
        Assert.Equal(1, allocator.ClassOf(9));
        Assert.Equal(2, allocator.ClassOf(17));
        Assert.Equal(-1, allocator.ClassOf(33));
        Assert.True(allocator.TryAllocate(9, out var block));
        Assert.Equal(1, block / 1000 - 1);
        Assert.True(allocator.Release(block));
    }

    [Fact]
    public void SlotMap_RejectsStaleGenerationAfterReuse()
    {
        var map = new SlotMap<string>();
        var first = map.Insert("first");
        Assert.True(map.TryGet(first, out var value));
        Assert.Equal("first", value);
        Assert.True(map.Remove(first));
        Assert.False(map.TryGet(first, out _));

        var second = map.Insert("second");
        Assert.Equal(first.Index, second.Index);
        Assert.NotEqual(first.Generation, second.Generation);
        Assert.True(map.TryGet(second, out var reused));
        Assert.Equal("second", reused);
        Assert.False(map.TryGet(first, out _));
    }
}
