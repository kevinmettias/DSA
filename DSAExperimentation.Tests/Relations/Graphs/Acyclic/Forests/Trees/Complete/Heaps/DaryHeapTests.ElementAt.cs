using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// ICompleteTreeHeap.ElementAt on the heap with its maintenance eliminated (program S, R4), at a ternary
// shape: the contract is over any complete-tree shape, its binary instance being the narrow boundary.
public sealed partial class DaryHeapTests
{
    private const int ElementAtArity = 3;

    [Fact]
    public void ElementAt_AtTheRoot_ReadsWhatTryPeekReads()
    {
        var heap = new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(ElementAtArity), new());

        foreach (var value in Values)
        {
            heap.Push(value);
        }

        Assert.True(heap.TryPeek(out var top));
        Assert.Equal(top, heap.ElementAt(0));
    }
}
