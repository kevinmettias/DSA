using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The heap's operation counts on the priority order it claims (the review's complexity contracts): a push
// compares along its sift path, a peek compares nothing, and a pop compares the children it considers
// once. A mutant that compares twice per level or scans when peeking fails here while answers remain right.
public sealed partial class HeapTests
{
    [Fact]
    public void Push_EmptyHeap_MakesNoComparison()
    {
        CountingMinOrder.Reset();
        new Heap<int, CountingMinOrder>().Push(1);

        Assert.Equal(0, CountingMinOrder.Comparisons);
    }

    [Fact]
    public void Push_AscendingValues_ComparesOncePerAddedElement()
    {
        var heap = new Heap<int, CountingMinOrder>();
        CountingMinOrder.Reset();

        for (var value = 1; value <= 8; value++)
        {
            heap.Push(value);
        }

        Assert.Equal(7, CountingMinOrder.Comparisons);
    }

    [Fact]
    public void TryPeek_MakesNoComparison()
    {
        var heap = new Heap<int, CountingMinOrder>();
        heap.Push(5);
        heap.Push(1);
        CountingMinOrder.Reset();

        Assert.True(heap.TryPeek(out var value));

        Assert.Equal(1, value);
        Assert.Equal(0, CountingMinOrder.Comparisons);
    }

    [Fact]
    public void TryPop_TwoElementHeap_MakesNoComparison()
    {
        var heap = new Heap<int, CountingMinOrder>();
        heap.Push(1);
        heap.Push(2);
        CountingMinOrder.Reset();

        Assert.True(heap.TryPop(out var value));

        Assert.Equal(1, value);
        Assert.Equal(0, CountingMinOrder.Comparisons);
    }

    [Fact]
    public void TryPop_ThreeElementHeap_ComparesItsTwoChildrenOnce()
    {
        var heap = new Heap<int, CountingMinOrder>();
        heap.Push(1);
        heap.Push(3);
        heap.Push(2);
        CountingMinOrder.Reset();

        Assert.True(heap.TryPop(out var value));

        Assert.Equal(1, value);
        Assert.Equal(1, CountingMinOrder.Comparisons);
    }

    [Fact]
    public void TryPop_EmptyHeap_MakesNoComparison()
    {
        var heap = new Heap<int, CountingMinOrder>();
        CountingMinOrder.Reset();

        Assert.False(heap.TryPop(out _));
        Assert.Equal(0, CountingMinOrder.Comparisons);
    }

    private struct CountingMinOrder : IHeapOrder<int>
    {
        public static int Comparisons { get; private set; }

        public static void Reset() => Comparisons = 0;

        public static bool HasPriority(int candidate, int incumbent)
        {
            Comparisons++;
            return candidate < incumbent;
        }
    }
}
