using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// ICompleteTreeHeap.ElementAt on the hand-written heap (program S, R4); the binary-heap contract suite
// holds it to the contract's laws.
public sealed partial class HeapTests
{
    private static readonly int[] ElementAtPushes = [7, 3, 9, 1, 5, 8];

    [Fact]
    public void ElementAt_AtTheRoot_ReadsWhatTryPeekReads()
    {
        var heap = new Heap<int, MinHeapOrder<int>>();

        foreach (var value in ElementAtPushes)
        {
            heap.Push(value);
        }

        Assert.True(heap.TryPeek(out var top));
        Assert.Equal(top, heap.ElementAt(0));
    }
}
