using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The cell scan's own edges: a request skips a hole too short for it, a release must name the run's start and length, and
// the free count follows both. The law suite holds the rest.
public sealed partial class CellScanContiguousAllocatorTests
{
    [Fact]
    public void TryAllocate_PastAHoleTooShort_TakesTheFirstLongEnough()
    {
        var allocator = new CellScanContiguousAllocator(10);
        allocator.TryAllocate(2, out var first);
        allocator.TryAllocate(3, out _);
        allocator.TryRelease(first, 2);

        Assert.Equal((true, 5), (allocator.TryAllocate(3, out var start), start));
    }

    [Fact]
    public void TryRelease_TheRightStartAtAnotherLength_IsFalse()
    {
        var allocator = new CellScanContiguousAllocator(6);
        allocator.TryAllocate(3, out var start);

        Assert.False(allocator.TryRelease(start, 2));
    }

    [Fact]
    public void FreeCount_AfterARequestAndItsRelease_IsTheCapacityAgain()
    {
        var allocator = new CellScanContiguousAllocator(6);
        allocator.TryAllocate(4, out var start);
        allocator.TryRelease(start, 4);

        Assert.Equal((6, 6), (allocator.FreeCount, allocator.Capacity));
    }
}
