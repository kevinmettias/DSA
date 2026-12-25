using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The ordered-set arm's own edges: a fresh allocator hands out its first number, the smallest of several released numbers
// comes back first, and a number below the first is refused. The law suite holds the rest.
public sealed partial class OrderedSmallestFreeAllocatorTests
{
    [Fact]
    public void TryAllocate_Fresh_HandsOutTheFirstNumber() => Assert.Equal((true, 4), (Create(4).TryAllocate(out var number), number));

    [Fact]
    public void TryAllocate_AfterReleasesOutOfOrder_HandsOutTheSmallest()
    {
        var allocator = Create(0);
        allocator.TryAllocate(out _);
        allocator.TryAllocate(out _);
        allocator.TryAllocate(out _);
        allocator.TryRelease(2);
        allocator.TryRelease(1);

        Assert.Equal((true, 1), (allocator.TryAllocate(out var number), number));
    }

    [Fact]
    public void TryRelease_ANumberBelowTheFirst_IsFalse()
    {
        var allocator = Create(3);
        allocator.TryAllocate(out _);

        Assert.False(allocator.TryRelease(2));
    }

    [Fact]
    public void Constructor_ASetHoldingANumber_Throws()
    {
        var set = new AvlTree<int>();
        set.Insert(3);

        Assert.Throws<ArgumentException>(() => new OrderedSmallestFreeAllocator<AvlTree<int>>(0, set));
    }

    private static OrderedSmallestFreeAllocator<AvlTree<int>> Create(int first) => new(first, new());
}
