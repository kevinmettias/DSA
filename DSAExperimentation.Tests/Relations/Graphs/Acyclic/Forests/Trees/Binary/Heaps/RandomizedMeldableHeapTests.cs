using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// The randomized heap's coin decides where each merge descends, never what is released: seeded values with ties come
// out in order under both orders, a meld releases the union, and the height stays far below the path a coin that
// always chose one child would build. The contract suites hold the rest.
public sealed partial class RandomizedMeldableHeapTests
{
    private const int Seed = 31;
    private const int Pushes = 200;
    private const int ValueRange = 40;
    private const int Universe = 1_024;

    // Ascending pushes under the minimum order descend from the root every time, so a merge that always took the same
    // child would build a path of every element; the coin keeps the height within an eighth of that, far above the
    // logarithm it is expected to stay near.
    private const int PathFraction = 8;

    [Fact]
    public void Push_SeededValuesWithTies_PopsThemInAscendingOrder()
    {
        var random = new Random(Seed);
        int[] values = [.. Enumerable.Range(0, Pushes).Select(_ => random.Next(ValueRange))];

        Assert.Equal(values.Order(), Drain(Filled<MinHeapOrder<int>>(values)));
    }

    [Fact]
    public void TryPop_UnderTheMaximumOrder_ReleasesLargestFirst() =>
        Assert.Equal([9, 8, 5, 5, 1], Drain(Filled<MaxHeapOrder<int>>([5, 1, 9, 5, 8])));

    [Fact]
    public void Height_AfterAscendingPushes_StaysFarBelowAPath()
    {
        var heap = Filled<MinHeapOrder<int>>([.. Enumerable.Range(0, Universe)]);

        Assert.True(heap.Height() <= Universe / PathFraction);
    }

    [Fact]
    public void TryPeek_AnEmptyHeap_IsFalse() => Assert.False(new RandomizedMeldableHeap<int, MinHeapOrder<int>>().TryPeek(out _));

    [Fact]
    public void Meld_TwoHeaps_ReleasesTheUnionInOrder()
    {
        var heap = Filled<MinHeapOrder<int>>([10, 50, 30]);

        heap.Meld(Filled<MinHeapOrder<int>>([40, 20]));

        Assert.Equal([10, 20, 30, 40, 50], Drain(heap));
    }

    [Fact]
    public void Count_FollowsPushesAndPops()
    {
        var heap = Filled<MinHeapOrder<int>>([3, 1, 2]);
        heap.TryPop(out _);

        Assert.Equal(2, heap.Count);
    }

    private static RandomizedMeldableHeap<int, TOrder> Filled<TOrder>(int[] values)
        where TOrder : struct, IHeapOrder<int>
    {
        var heap = new RandomizedMeldableHeap<int, TOrder>();

        foreach (var value in values)
        {
            heap.Push(value);
        }

        return heap;
    }

    private static List<int> Drain<TOrder>(RandomizedMeldableHeap<int, TOrder> heap)
        where TOrder : struct, IHeapOrder<int>
    {
        var released = new List<int>();

        while (heap.TryPop(out var item))
        {
            released.Add(item);
        }

        return released;
    }
}
