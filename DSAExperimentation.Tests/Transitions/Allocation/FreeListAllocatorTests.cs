using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The free list's own rule: a fresh allocator hands out 0, then 1; the number released last comes back first; and a
// number never issued, or released already, is refused. AllocatorLaws holds it to IAllocator's laws, and
// GenerationalArenaTests to issuing the fused free-list arena's handles under the general arena.
public sealed partial class FreeListAllocatorTests
{
    [Fact]
    public void TryAllocate_Fresh_HandsOutFromZeroUpward()
    {
        var allocator = new FreeListAllocator();
        allocator.TryAllocate(out var first);
        allocator.TryAllocate(out var second);

        Assert.Equal((0, 1), (first, second));
    }

    [Fact]
    public void TryAllocate_AfterTwoReleases_HandsOutTheLastReleasedFirst()
    {
        var allocator = AllocatorHolding(3);
        allocator.TryRelease(0);
        allocator.TryRelease(2);
        allocator.TryAllocate(out var reused);

        Assert.Equal(2, reused);
    }

    [Fact]
    public void TryRelease_ANumberNeverIssued_IsFalse() => Assert.False(new FreeListAllocator().TryRelease(0));

    [Fact]
    public void TryRelease_TheSameNumberTwice_RefusesTheSecond()
    {
        var allocator = AllocatorHolding(1);

        Assert.Equal((true, false), (allocator.TryRelease(0), allocator.TryRelease(0)));
    }

    // A free list holding the numbers 0 through count - 1.
    private static FreeListAllocator AllocatorHolding(int count)
    {
        var allocator = new FreeListAllocator();

        for (var index = 0; index < count; index++)
        {
            allocator.TryAllocate(out _);
        }

        return allocator;
    }
}
