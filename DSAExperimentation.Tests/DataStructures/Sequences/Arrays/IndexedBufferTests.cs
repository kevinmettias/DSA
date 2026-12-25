using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Arrays;

// The review's storage mechanics: the neutral primitive is extracted only where families repeat it.
// DynamicArrayStorage and HeapArray own the same indexed buffer, and the public growable and fixed
// buffers are its witnesses for a structure that takes its buffer as a type argument. Every witness is
// held to a list model; the fixed one also refuses to grow past the array it was given.
public sealed class IndexedBufferTests
{
    private const int Operations = 600;
    private const int Capacity = 64;
    private const int Seed = 2026;
    private const int OperationKinds = 4;

    [Fact]
    public void EveryWitness_AnswersAsAListModel()
    {
        AssertListModel(new HeapArray<int>());
        AssertListModel(new DynamicArrayStorage<int>());
        AssertListModel(new GrowableIndexedBuffer<int>());
        AssertListModel(new FixedIndexedBuffer<int>(new int[Capacity]));
    }

    [Fact]
    public void FixedIndexedBuffer_AtCapacity_RefusesToAppend()
    {
        var buffer = new FixedIndexedBuffer<int>(new int[2]);
        buffer.Add(1);
        buffer.Add(2);

        Assert.Throws<InvalidOperationException>(() => buffer.Add(3));
        Assert.Equal(2, buffer.Count);
        Assert.Equal(2, buffer.Capacity);
    }

    [Fact]
    public void FixedIndexedBuffer_Copies_ShareTheArrayAndTheCount()
    {
        var items = new int[4];
        var buffer = new FixedIndexedBuffer<int>(items);
        var copy = buffer;

        buffer.Add(7);

        Assert.Equal(1, copy.Count);
        Assert.Equal(7, items[0]);
    }

    [Fact]
    public void DaryHeap_OverAFullFixedBuffer_RefusesAPush()
    {
        var heap = new DaryHeap<int, MinHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>>(
            new BinaryHeapIndex(), new FixedIndexedBuffer<int>(new int[1]));
        heap.Push(5);

        Assert.Throws<InvalidOperationException>(() => heap.Push(3));
    }

    [Fact]
    public void DaryHeap_OverABufferAlreadyHoldingElements_Throws()
    {
        var buffer = new GrowableIndexedBuffer<int>();
        buffer.Add(1);

        Assert.Throws<ArgumentException>(
            () => new DaryHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>>(new BinaryHeapIndex(), buffer));
    }

    // Random appends, end removals, replacements and reads, never removing from an empty buffer and never
    // exceeding the fixed witness's capacity.
    private static void AssertListModel<TBuffer>(TBuffer buffer)
        where TBuffer : IIndexedBuffer<int>
    {
        var random = new Random(Seed);
        var model = new List<int>();

        for (var operation = 0; operation < Operations; operation++)
        {
            switch (random.Next(OperationKinds))
            {
                case 0 when model.Count < Capacity:
                    var value = random.Next();
                    model.Add(value);
                    buffer.Add(value);
                    break;
                case 1 when model.Count > 0:
                    model.RemoveAt(model.Count - 1);
                    buffer.RemoveLast();
                    break;
                case 2 when model.Count > 0:
                    var index = random.Next(model.Count);
                    var replacement = random.Next();
                    model[index] = replacement;
                    buffer.Set(index, replacement);
                    break;
                default:
                    Assert.Equal(model.Count, buffer.Count);
                    Assert.All(Enumerable.Range(0, model.Count), at => Assert.Equal(model[at], buffer.Get(at)));
                    break;
            }
        }
    }
}
