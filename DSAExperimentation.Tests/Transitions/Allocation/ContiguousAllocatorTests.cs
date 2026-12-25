using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The review's contiguous allocation contract: runs of consecutive identities, exact release, and a
// selection rule whose two strategies differ observably on one call sequence.
public sealed partial class ContiguousAllocatorTests
{
    [Fact]
    public void TryAllocate_HandsOutConsecutiveRuns()
    {
        var allocator = new FirstFitContiguousAllocator(6);

        Assert.True(allocator.TryAllocate(2, out var first));
        Assert.True(allocator.TryAllocate(3, out var second));

        Assert.Equal(0, first);
        Assert.Equal(2, second);
        Assert.Equal(1, allocator.FreeCount);
        Assert.False(allocator.TryAllocate(2, out _));
    }

    [Fact]
    public void TryRelease_RejoinsNeighboursAndTheRunIsAllocatableAgain()
    {
        var allocator = new FirstFitContiguousAllocator(4);
        allocator.TryAllocate(1, out var start);
        allocator.TryRelease(start, 1);
        allocator.TryRelease(start, 1);

        Assert.Equal(4, allocator.FreeCount);
        Assert.True(allocator.TryAllocate(4, out var whole));
        Assert.Equal(0, whole);
    }

    [Fact]
    public void TryRelease_UnknownOrWrongLengthRun_AnswersFalse()
    {
        var allocator = new FirstFitContiguousAllocator(4);
        allocator.TryAllocate(2, out var start);

        Assert.False(allocator.TryRelease(start + 1, 2));
        Assert.False(allocator.TryRelease(start, 1));
        Assert.True(allocator.TryRelease(start, 2));
        Assert.False(allocator.TryRelease(start, 2));
    }

    [Fact]
    public void Strategies_ChooseDifferentRunsForTheSameState()
    {
        // Leave free runs of length 2 at 0 and length 1 at 3, separated by an allocated identity at 2.
        var firstFit = new FirstFitContiguousAllocator(6);
        var bestFit = new BestFitContiguousAllocator(6);

        foreach (var allocator in new IContiguousAllocator[] { firstFit, bestFit })
        {
            allocator.TryAllocate(2, out _);
            allocator.TryAllocate(1, out _);
            allocator.TryAllocate(1, out _);
            allocator.TryAllocate(2, out _);
            allocator.TryRelease(0, 2);
            allocator.TryRelease(3, 1);
        }

        Assert.True(firstFit.TryAllocate(1, out var firstFitStart));
        Assert.True(bestFit.TryAllocate(1, out var bestFitStart));

        Assert.Equal(0, firstFitStart);
        Assert.Equal(3, bestFitStart);
    }

    [Fact]
    public void Constructor_NonPositiveCapacity_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new FirstFitContiguousAllocator(0));

    [Fact]
    public void TryAllocate_NonPositiveLength_Throws()
    {
        var allocator = new FirstFitContiguousAllocator(4);

        Assert.Throws<ArgumentOutOfRangeException>(() => allocator.TryAllocate(0, out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => allocator.TryRelease(0, 0));
    }
}
