using DSAExperimentation.Products.Sequences.Arrays;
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

    [Fact]
    public void Replace_AtEveryPositionByEverySize_LeavesTheHeapInOrder_UnderEverySift()
    {
        ReplaceEverywhere<SwapSift>();
        ReplaceEverywhere<HoleSift>();
        ReplaceEverywhere<BottomUpSift>();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void Replace_OutsideTheHeap_Throws(int position) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Filled<SwapSift>().Replace(position, 0));

    // Every value from below the least to above the greatest, so each position sees one that rises, one that sinks and one
    // that stays.
    private static void ReplaceEverywhere<TSift>()
        where TSift : struct, IHeapMaintenance
    {
        for (var position = 0; position < Pushed.Length; position++)
        {
            for (var value = 0; value <= 10; value++)
            {
                var heap = Filled<TSift>();
                var expected = Pushed.Append(value).ToList();
                expected.Remove(heap.ElementAt(position));

                heap.Replace(position, value);

                Assert.Equal(expected.Order(), Drained(heap));
            }
        }
    }

    private static ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, TSift> Filled<TSift>()
        where TSift : struct, IHeapMaintenance
    {
        var heap = new ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, TSift>(new BinaryHeapIndex(), new());

        foreach (var value in Pushed)
        {
            heap.Push(value);
        }

        return heap;
    }

    private static List<int> Drained<TSift>(ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, TSift> heap)
        where TSift : struct, IHeapMaintenance
    {
        var values = new List<int>();

        while (heap.TryPop(out var value))
        {
            values.Add(value);
        }

        return values;
    }
}
