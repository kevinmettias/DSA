using DSAExperimentation.Products.Sequences.Deques;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using Queues = DSAExperimentation.Products.Sequences.Deques.Queues;

namespace DSAExperimentation.Tests.Relations.Graphs.Searching;

// What each collection of open vertices gives, and when it says that a way is no better. The searches over them are held to
// their answers elsewhere; here is the order itself.
public sealed class OpenVerticesTests
{
    [Fact]
    public void HeapedVertices_AVertexOfferedAgain_IsTakenOnceAtItsBestValue()
    {
        var open = new HeapedVertices<
            char, int, int, EveryVertex<char, int>, LesserNumber<int>, Heap<(char Node, int Priority), ByPriorityOrder<char, int>>,
            HashVertexMap<char, int>, HashVertexSet<char>>(new(), default, new(), new());

        Assert.True(open.Offer('a', 5));
        Assert.True(open.Offer('b', 4));
        Assert.False(open.Offer('a', 5));
        Assert.True(open.Offer('a', 3));

        Assert.Equal([('a', 3), ('b', 4)], TakeAll(open));

        Assert.True(open.Offer('b', 1));
        Assert.Empty(TakeAll(open));
    }

    [Fact]
    public void ReopenableVertices_AVertexImprovedAfterItWasTaken_IsTakenAgain()
    {
        var open = new ReopenableVertices<
            char, int, int, EveryVertex<char, int>, LesserNumber<int>, Heap<(char Node, int Priority), ByPriorityOrder<char, int>>,
            HashVertexMap<char, int>>(new(), default, new());

        Assert.True(open.Offer('a', 5));
        Assert.True(open.Offer('a', 3));
        Assert.True(open.Offer('b', 4));
        Assert.Equal([('a', 3), ('b', 4)], TakeAll(open));

        Assert.False(open.Offer('b', 4));
        Assert.True(open.Offer('b', 1));
        Assert.Equal([('b', 1)], TakeAll(open));
    }

    [Fact]
    public void IndexedVertices_AVertexOfferedAgain_WaitsOnceAndIsRefusedOnceTaken()
    {
        var queue = new IndexedHeap<int, MinHeapOrder<int>>(4);
        var open = new IndexedVertices<
            int, int, int, SelfKeying<int>, MinHeapOrder<int>, IndexedHeap<int, MinHeapOrder<int>>, HashVertexMap<int, int>>(queue, default, new());

        Assert.True(open.Offer(1, 5));
        Assert.True(open.Offer(2, 4));
        Assert.False(open.Offer(1, 5));
        Assert.True(open.Offer(1, 3));
        Assert.Equal(2, queue.Count);
        Assert.Equal([(1, 3), (2, 4)], TakeAll(open));

        Assert.False(open.Offer(1, 0));
        Assert.Empty(TakeAll(open));
    }

    [Fact]
    public void QueuedVertices_KeepsTheFirstWayAndTheOrderOfArrival()
    {
        var open = new QueuedVertices<char, int, Queues.Queue<char>, HashVertexMap<char, int>>(new(), new());

        Assert.True(open.Offer('b', 9));
        Assert.True(open.Offer('a', 1));
        Assert.False(open.Offer('b', 0));

        Assert.Equal([('b', 9), ('a', 1)], TakeAll(open));
        Assert.False(open.Offer('a', 0));
    }

    [Fact]
    public void DequeVertices_AVertexAsNearAsTheLastTaken_GoesInFront()
    {
        var open = new DequeVertices<char, Deque<(char Vertex, int Distance)>, HashVertexMap<char, int>>(new(), new());

        Assert.True(open.Offer('s', 0));
        Assert.True(open.TryTake(out _, out _));
        Assert.True(open.Offer('a', 1));
        Assert.True(open.Offer('b', 1));
        Assert.True(open.Offer('c', 0));
        Assert.True(open.TryTake(out var first, out _));
        Assert.Equal('c', first);

        Assert.True(open.Offer('b', 0));
        Assert.False(open.Offer('b', 0));
        Assert.Equal([('b', 0), ('a', 1)], TakeAll(open));
    }

    private static List<(TVertex Vertex, int Value)> TakeAll<TVertex>(IOpenVertices<TVertex, int> open)
        where TVertex : notnull
    {
        var taken = new List<(TVertex Vertex, int Value)>();

        while (open.TryTake(out var vertex, out var value))
        {
            taken.Add((vertex, value));
        }

        return taken;
    }
}
