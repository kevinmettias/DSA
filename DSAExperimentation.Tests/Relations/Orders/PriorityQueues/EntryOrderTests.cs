using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Orders.PriorityQueues;

// The lifted order reads priorities alone: the item an entry carries never decides.
public sealed class EntryOrderTests
{
    [Fact]
    public void HasPriority_ReadsThePrioritiesNotTheItems() =>
        Assert.Equal(
            (true, false),
            (EntryOrder<int, int, MaxHeapOrder<int>>.HasPriority((9, 5), (0, 3)), EntryOrder<int, int, MaxHeapOrder<int>>.HasPriority((0, 3), (9, 5))));
}
