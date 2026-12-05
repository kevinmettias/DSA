using DSAExperimentation.Mechanisms.Allocation;
using SmallestFree = DSAExperimentation.Mechanisms.SmallestFreeAllocator.SmallestFreeAllocator;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The review's allocation family: the same relation as SmallestFreeAllocator over a bounded universe.
// The laws are smallest-free selection, refusal when exhausted, and refusal of an identity not held.
public sealed partial class BoundedAllocatorTests
{
    [Fact]
    public void TryAllocate_HandsOutTheSmallestFreeIdentity()
    {
        var allocator = new BoundedAllocator(3);
        allocator.TryAllocate(out var first);
        allocator.TryAllocate(out var second);

        Assert.True(allocator.TryRelease(first));
        Assert.True(allocator.TryAllocate(out var reused));

        Assert.Equal(0, first);
        Assert.Equal(1, second);
        Assert.Equal(0, reused);
    }

    [Fact]
    public void TryAllocate_Exhausted_RefusesAndChangesNothing()
    {
        var allocator = new BoundedAllocator(2);
        Assert.True(allocator.TryAllocate(out _));
        Assert.True(allocator.TryAllocate(out _));

        Assert.False(allocator.TryAllocate(out var refused));
        Assert.Equal(0, refused);
    }

    [Fact]
    public void TryRelease_UnknownOrAlreadyReleasedNumber_AnswersFalse()
    {
        var allocator = new BoundedAllocator(2);
        allocator.TryAllocate(out var held);

        Assert.False(allocator.TryRelease(5));
        Assert.False(allocator.TryRelease(-1));
        Assert.False(allocator.TryRelease(1));
        Assert.True(allocator.TryRelease(held));
        Assert.False(allocator.TryRelease(held));
    }

    [Fact]
    public void Constructor_CapacityBelowOne_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedAllocator(0));

    [Fact]
    public void Allocators_ShareTheContract()
    {
        IAllocator<int>[] allocators =
        [
            new SmallestFree(0),
            new BoundedAllocator(2),
        ];

        foreach (var allocator in allocators)
        {
            Assert.True(allocator.TryAllocate(out var first));
            Assert.True(allocator.TryAllocate(out var second));
            Assert.True(allocator.TryRelease(first));
            Assert.True(allocator.TryAllocate(out var reused));
            Assert.Equal(first, reused);
            Assert.False(allocator.TryRelease(second + 100));
        }
    }
}
