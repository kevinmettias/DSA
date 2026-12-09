using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The size index's own edges: a request takes the smallest run long enough even past an earlier larger one, a release
// merges with free runs on both sides into one, and a request longer than every run is refused. The law suite holds the
// rest.
public sealed partial class SizeIndexedBestFitAllocatorTests
{
    [Fact]
    public void TryAllocate_ASmallerRunLater_TakesIt()
    {
        var allocator = Create(12);
        allocator.TryAllocate(4, out var wide);
        allocator.TryAllocate(1, out _);
        allocator.TryAllocate(2, out var narrow);
        allocator.TryAllocate(5, out _);
        allocator.TryRelease(wide, 4);
        allocator.TryRelease(narrow, 2);

        Assert.Equal((true, narrow), (allocator.TryAllocate(2, out var start), start));
    }

    [Fact]
    public void TryRelease_BetweenTwoFreeRuns_MergesThemIntoOne()
    {
        var allocator = Create(6);
        var starts = new int[3];

        for (var run = 0; run < starts.Length; run++)
        {
            allocator.TryAllocate(2, out starts[run]);
        }

        foreach (var run in (int[])[0, 2, 1])
        {
            allocator.TryRelease(starts[run], 2);
        }

        Assert.Equal((true, starts[0]), (allocator.TryAllocate(6, out var start), start));
    }

    [Fact]
    public void TryAllocate_LongerThanEveryRun_IsRefused()
    {
        var allocator = Create(4);
        allocator.TryAllocate(1, out _);

        Assert.Equal((false, 3), (allocator.TryAllocate(4, out _), allocator.FreeCount));
    }

    [Fact]
    public void Capacity_IsTheUniverseItWasGiven() => Assert.Equal(9, Create(9).Capacity);

    [Fact]
    public void Constructor_ASetHoldingARun_Throws()
    {
        var set = new SortedArraySet<long>();
        set.Insert(1);

        Assert.Throws<ArgumentException>(() => new SizeIndexedBestFitAllocator<SortedArraySet<long>>(4, set));
    }

    private static SizeIndexedBestFitAllocator<SortedArraySet<long>> Create(int capacity) => new(capacity, new());
}
