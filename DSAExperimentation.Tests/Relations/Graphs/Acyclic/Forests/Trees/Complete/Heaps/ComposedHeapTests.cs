using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// ICompleteTreeHeap.ElementAt on the fully composed heap (program S, R4); the binary-heap contract suite
// holds it to the contract's laws under every sift.
public sealed partial class ComposedHeapTests
{
    private static readonly int[] Pushed = [7, 3, 9, 1, 5, 8];

    [Fact]
    public void ElementAt_AtTheRoot_ReadsWhatTryPeekReads()
    {
        var heap = new ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, SwapSift>(new BinaryHeapIndex(), new());

        foreach (var value in Pushed)
        {
            heap.Push(value);
        }

        Assert.True(heap.TryPeek(out var top));
        Assert.Equal(top, heap.ElementAt(0));
    }
}
