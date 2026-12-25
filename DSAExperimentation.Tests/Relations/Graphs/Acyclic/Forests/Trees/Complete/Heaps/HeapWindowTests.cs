using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// HeapWindow under the minimum order: each member once, and an evicted extremum dropped though it is buried; the
// sliding-window contract suite holds the laws under maximum.
public sealed partial class HeapWindowTests
{
    [Fact]
    public void Push_ThenTryPeek_IsTheMinimum()
    {
        var window = new HeapWindow<int, MinHeapOrder<int>>();
        window.Push(0, 4);
        window.Push(1, 2);

        Assert.True(window.TryPeek(out var minimum) && minimum == 2);
    }

    [Fact]
    public void EvictBefore_TheMinimumsPosition_SurfacesTheNext()
    {
        var window = new HeapWindow<int, MinHeapOrder<int>>();
        window.Push(0, 1);
        window.Push(1, 9);
        window.Push(2, 3);
        window.EvictBefore(1);

        Assert.True(window.TryPeek(out var minimum) && minimum == 3);
    }

    [Fact]
    public void TryPeek_AnEmptyWindow_IsFalse() => Assert.False(new HeapWindow<int, MinHeapOrder<int>>().TryPeek(out _));
}
