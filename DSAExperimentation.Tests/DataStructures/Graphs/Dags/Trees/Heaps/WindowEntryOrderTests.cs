using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Heaps;

// The window's entry order reads keys alone: positions never decide priority.
public sealed partial class WindowEntryOrderTests
{
    [Fact]
    public void HasPriority_ReadsTheKeysNotThePositions() =>
        Assert.Equal(
            (true, false),
            (WindowEntryOrder<int, MaxHeapOrder<int>>.HasPriority((9, 5), (0, 3)), WindowEntryOrder<int, MaxHeapOrder<int>>.HasPriority((0, 3), (9, 5))));
}
