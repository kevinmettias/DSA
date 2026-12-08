using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Heaps;

// ICompleteTreeHeap.ElementAt on the partially specialized binary heap (program S, R4); the binary-heap
// contract suite holds it to the contract's laws.
public sealed partial class BinaryHeapTests
{
    private static readonly int[] Pushed = [7, 3, 9, 1, 5, 8];

    [Fact]
    public void ElementAt_AtTheRoot_ReadsWhatTryPeekReads()
    {
        var heap = new BinaryHeap<int, MinHeapOrder<int>, GrowableIndexedBuffer<int>>(new());

        foreach (var value in Pushed)
        {
            heap.Push(value);
        }

        Assert.True(heap.TryPeek(out var top));
        Assert.Equal(top, heap.ElementAt(0));
    }
}
