using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The decrease-key queue's laws (IIndexedPriorityQueue; program S, S2), held by both sides of its key
// identity dimension: IndexedHeap (dense int keys, arrays) under both orders, and KeyedIndexedHeap over
// hashed and over stamped dense maps. A present key is refused by Push and an absent one by Update and
// PriorityOf; under random pushes, updates, pops and lookups each answers as a dictionary of priorities
// does - every pop a key of the best priority held - and Clear empties it for reuse.
public abstract class IndexedPriorityQueueContractTests<TOrder>
    where TOrder : struct, IHeapOrder<int>
{
    protected const int Keys = 40;
    private const int Operations = 4000;
    private const int Priorities = 15;
    private const int Seed = 2026;

    [Fact]
    public void PushAndUpdate_RefuseAKeyPresentOrAbsent()
    {
        var queue = Create();
        queue.Push(3, 5);

        Assert.Throws<ArgumentException>(() => queue.Push(3, 1));
        Assert.Throws<ArgumentException>(() => queue.Update(4, 1));
        Assert.Throws<ArgumentException>(() => queue.PriorityOf(4));
    }

    [Fact]
    public void RandomOperations_AnswerAsADictionaryOfPriorities()
    {
        var queue = Create();
        var model = new Dictionary<int, int>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(Keys);
            var priority = random.Next(Priorities);

            switch (random.Next(4))
            {
                case 0 when !model.ContainsKey(key):
                    queue.Push(key, priority);
                    model[key] = priority;
                    break;
                case 1 when model.ContainsKey(key):
                    queue.Update(key, priority);
                    model[key] = priority;
                    break;
                case 2:
                    Assert.Equal(model.Count > 0, queue.TryPop(out var popped, out var poppedPriority));

                    if (model.Count > 0)
                    {
                        Assert.True(model.TryGetValue(popped, out var held));
                        Assert.Equal(held, poppedPriority);
                        Assert.All(model.Values, other => Assert.False(TOrder.HasPriority(other, poppedPriority)));
                        model.Remove(popped);
                    }

                    break;
                default:
                    Assert.Equal(model.ContainsKey(key), queue.Contains(key));
                    break;
            }

            Assert.Equal(model.Count, queue.Count);

            if (model.TryGetValue(key, out var expected))
            {
                Assert.Equal(expected, queue.PriorityOf(key));
            }
        }
    }

    [Fact]
    public void Clear_StopsHoldingEveryKey_AndTheQueueIsReusable()
    {
        var queue = Create();
        queue.Push(1, 9);
        queue.Push(2, 8);

        queue.Clear();

        Assert.Equal((0, false, false), (queue.Count, queue.Contains(1), queue.TryPeek(out _, out _)));
        queue.Push(1, 4);
        Assert.True(queue.TryPop(out var key, out var priority));
        Assert.Equal((1, 4), (key, priority));
    }

    protected abstract IIndexedPriorityQueue<int, int, TOrder> Create();
}

public sealed class IndexedHeapByMinimumContract : IndexedPriorityQueueContractTests<MinHeapOrder<int>>
{
    protected override IIndexedPriorityQueue<int, int, MinHeapOrder<int>> Create() => new IndexedHeap<int, MinHeapOrder<int>>(Keys);
}

public sealed class IndexedHeapByMaximumContract : IndexedPriorityQueueContractTests<MaxHeapOrder<int>>
{
    protected override IIndexedPriorityQueue<int, int, MaxHeapOrder<int>> Create() => new IndexedHeap<int, MaxHeapOrder<int>>(Keys);
}

public sealed class KeyedIndexedHeapOverHashedMapsContract : IndexedPriorityQueueContractTests<MinHeapOrder<int>>
{
    protected override IIndexedPriorityQueue<int, int, MinHeapOrder<int>> Create() =>
        new KeyedIndexedHeap<int, int, MinHeapOrder<int>, GrowableIndexedBuffer<int>, HashVertexMap<int, int>, HashVertexMap<int, int>>(new(), new(), new());
}

public sealed class KeyedIndexedHeapOverStampedMapsContract : IndexedPriorityQueueContractTests<MaxHeapOrder<int>>
{
    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, Keys)]);

    protected override IIndexedPriorityQueue<int, int, MaxHeapOrder<int>> Create() =>
        new KeyedIndexedHeap<int, int, MaxHeapOrder<int>, SegmentedIndexedBuffer<int>,
            StampedDenseVertexMap<int, int, ArrayVertices<int>>, StampedDenseVertexMap<int, int, ArrayVertices<int>>>(
            new SegmentedIndexedBuffer<int>(3), new(Universe), new(Universe));
}
