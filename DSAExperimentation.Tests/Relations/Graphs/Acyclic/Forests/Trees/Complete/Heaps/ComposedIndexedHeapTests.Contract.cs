using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The composed indexed heap over a 3-ary shape and an array of positions, under the minimum order: each member once; the
// indexed priority queue's contract suite holds the laws.
public sealed partial class ComposedIndexedHeapTests
{
    private const int Capacity = 8;

    [Fact]
    public void Count_IsTheKeysHeld()
    {
        var queue = Build();
        queue.Push(1, 5);
        queue.Push(2, 3);

        Assert.Equal(2, queue.Count);
    }

    [Fact]
    public void Contains_IsWhetherAKeyIsHeld()
    {
        var queue = Build();
        queue.Push(4, 1);

        Assert.Equal((true, false), (queue.Contains(4), queue.Contains(5)));
    }

    [Fact]
    public void PriorityOf_IsTheLatestPriority()
    {
        var queue = Build();
        queue.Push(3, 9);
        queue.Update(3, 2);

        Assert.Equal(2, queue.PriorityOf(3));
    }

    [Fact]
    public void Push_AKeyAlreadyHeld_IsRefused()
    {
        var queue = Build();
        queue.Push(0, 1);

        Assert.Throws<ArgumentException>(() => queue.Push(0, 2));
    }

    [Fact]
    public void Update_AKeyNotHeld_IsRefused() => Assert.Throws<ArgumentException>(() => Build().Update(0, 1));

    [Fact]
    public void TryPeek_IsTheLeastPriority()
    {
        var queue = Build();
        queue.Push(5, 7);
        queue.Push(6, 4);

        Assert.True(queue.TryPeek(out var key, out var priority) && (key, priority) == (6, 4));
    }

    [Fact]
    public void TryPop_ReleasesInPriorityOrder()
    {
        var queue = Build();
        queue.Push(1, 8);
        queue.Push(2, 6);
        queue.Push(3, 7);

        Assert.Equal([2, 3, 1], PoppedKeys(queue));
    }

    [Fact]
    public void Clear_StopsHoldingEveryKey()
    {
        var queue = Build();
        queue.Push(1, 1);
        queue.Clear();

        Assert.Equal((0, false), (queue.Count, queue.Contains(1)));
    }

    private static List<int> PoppedKeys(IIndexedPriorityQueue<int, int, MinHeapOrder<int>> queue)
    {
        var keys = new List<int>();

        while (queue.TryPop(out var key, out _))
        {
            keys.Add(key);
        }

        return keys;
    }

    private static IIndexedPriorityQueue<int, int, MinHeapOrder<int>> Build() =>
        new ComposedIndexedHeap<int, int, MinHeapOrder<int>, DaryHeapIndex, FixedIndexedBuffer<(int Key, int Priority)>,
            DenseVertexMap<int, int, DenseRangeVertices>, HoleSift>(new(3), new(new (int, int)[Capacity]), new(new(Capacity)));
}
