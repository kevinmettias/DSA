using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The scanned flags' own edges: a fresh allocator hands out its first number, a hole below held numbers is found before
// the next fresh one, and a number past those issued is refused. The law suite holds the rest.
public sealed partial class ScanSmallestFreeAllocatorTests
{
    [Fact]
    public void TryAllocate_Fresh_HandsOutTheFirstNumber() => Assert.Equal((true, 2), (new ScanSmallestFreeAllocator(2).TryAllocate(out var number), number));

    [Fact]
    public void TryAllocate_AHoleBelowHeldNumbers_IsFoundFirst()
    {
        var allocator = new ScanSmallestFreeAllocator(0);
        allocator.TryAllocate(out _);
        allocator.TryAllocate(out _);
        allocator.TryAllocate(out _);
        allocator.TryRelease(1);

        Assert.Equal((true, 1), (allocator.TryAllocate(out var number), number));
    }

    [Fact]
    public void TryRelease_ANumberPastThoseIssued_IsFalse()
    {
        var allocator = new ScanSmallestFreeAllocator(0);
        allocator.TryAllocate(out _);

        Assert.False(allocator.TryRelease(1));
    }
}
