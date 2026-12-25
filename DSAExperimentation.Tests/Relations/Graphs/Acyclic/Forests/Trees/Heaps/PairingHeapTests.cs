using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Heaps;

// What the pairing heap adds beyond the priority-queue contract it shares with the array heaps: Meld,
// which must leave one heap holding both heaps' elements and the other empty, and a pop path that stays
// iterative when the root's child list is as long as the heap.
public sealed class PairingHeapTests
{
    private const int MeldRuns = 50;
    private const int MaxSize = 40;
    private const int ValueRange = 30;
    private const int Seed = 2026;
    private const int ChainLength = 100_000;

    [Fact]
    public void Meld_TwoRandomHeaps_DrainsTheSortedUnionAndEmptiesTheOther()
    {
        var random = new Random(Seed);

        for (var run = 0; run < MeldRuns; run++)
        {
            var left = RandomValues(random);
            var right = RandomValues(random);
            var heap = Filled(left);
            var other = Filled(right);

            heap.Meld(other);

            Assert.Equal(0, other.Count);
            Assert.False(other.TryPeek(out _));
            Assert.Equal(left.Length + right.Length, heap.Count);
            Assert.Equal(left.Concat(right).Order(), Drain(heap));
        }
    }

    [Fact]
    public void Meld_WithItself_Throws()
    {
        var heap = new PairingHeap<int, MinHeapOrder<int>>();

        Assert.Throws<ArgumentException>(() => heap.Meld(heap));
    }

    // Pushing in priority order puts every later element directly under the root, so the first pop merges
    // a child list as long as the heap: the merge must not recurse once per child.
    [Fact]
    public void TryPop_AfterPushesInPriorityOrder_DrainsInOrderWithoutRecursingPerChild()
    {
        var heap = new PairingHeap<int, MinHeapOrder<int>>();

        for (var value = 0; value < ChainLength; value++)
        {
            heap.Push(value);
        }

        Assert.Equal(Enumerable.Range(0, ChainLength), Drain(heap));
    }

    private static PairingHeap<int, MinHeapOrder<int>> Filled(int[] values)
    {
        var heap = new PairingHeap<int, MinHeapOrder<int>>();
        foreach (var value in values)
        {
            heap.Push(value);
        }

        return heap;
    }

    private static List<int> Drain(PairingHeap<int, MinHeapOrder<int>> heap)
    {
        var drained = new List<int>();
        while (heap.TryPop(out var value))
        {
            drained.Add(value);
        }

        return drained;
    }

    private static int[] RandomValues(Random random)
        => [.. Enumerable.Range(0, random.Next(MaxSize)).Select(_ => random.Next(ValueRange))];
}
