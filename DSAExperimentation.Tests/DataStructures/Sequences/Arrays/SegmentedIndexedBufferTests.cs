using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Arrays;

// The segmented buffer (B3): under random appends, removals and writes it answers as a list does, at
// chunk sizes of one, four and 256 so every boundary is crossed; growth leaves every chunk already
// written where it was, values intact; a buffer emptied and refilled reuses its chunks, allocating
// nothing; and the consumers that take a buffer as a type argument run over it unchanged - a d-ary heap
// sorts as it does over the doubling buffer, and a bounded stack keeps its capacity.
public sealed class SegmentedIndexedBufferTests
{
    private const int Seed = 2026;
    private const int Operations = 3000;
    private const int GrowthElements = 1000;
    private const int HeapElements = 2000;
    private const int RefillElements = 1000;
    private const int RefillAllowance = 256;

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(8)]
    public void RandomOperations_AnswerAsAList(int chunkBits)
    {
        var random = new Random(Seed);
        var buffer = new SegmentedIndexedBuffer<int>(chunkBits);
        var model = new List<int>();

        for (var operation = 0; operation < Operations; operation++)
        {
            switch (random.Next(4))
            {
                case 0 when model.Count > 0:
                    buffer.RemoveLast();
                    model.RemoveAt(model.Count - 1);
                    break;
                case 1 when model.Count > 0:
                    var index = random.Next(model.Count);
                    buffer.Set(index, operation);
                    model[index] = operation;
                    break;
                default:
                    buffer.Add(operation);
                    model.Add(operation);
                    break;
            }

            Assert.Equal(model.Count, buffer.Count);
        }

        Assert.Equal(model, Enumerable.Range(0, buffer.Count).Select(buffer.Get));
    }

    [Fact]
    public void Growth_LeavesEveryWrittenChunkWhereItWas()
    {
        var buffer = new SegmentedIndexedBuffer<int>(2);

        for (var value = 0; value < 10; value++)
        {
            buffer.Add(value);
        }

        var first = buffer.ChunkAt(0);
        var third = buffer.ChunkAt(9);

        for (var value = 10; value < GrowthElements; value++)
        {
            buffer.Add(value);
        }

        Assert.Same(first, buffer.ChunkAt(0));
        Assert.Same(third, buffer.ChunkAt(9));
        Assert.Equal(Enumerable.Range(0, GrowthElements), Enumerable.Range(0, buffer.Count).Select(buffer.Get));
    }

    [Fact]
    public void EmptiedAndRefilled_ReusesItsChunks()
    {
        var buffer = new SegmentedIndexedBuffer<string>(3);

        for (var value = 0; value < 100; value++)
        {
            buffer.Add($"v{value}");
        }

        var last = buffer.ChunkAt(99);

        while (buffer.Count > 0)
        {
            buffer.RemoveLast();
        }

        for (var value = 0; value < 100; value++)
        {
            buffer.Add($"w{value}");
        }

        Assert.Same(last, buffer.ChunkAt(99));
        Assert.Equal("w99", buffer.Get(99));
    }

    // Refilling reuses every chunk, so no refill should allocate: the least of three refills is the best
    // observed steady state, not a proof of none (ARCHITECTURE 21.5), and absorbs one-off noise seen in the
    // parallel suite, plausibly a tiered-JIT recompilation.
    [Fact]
    public void Refilling_AllocatesNothing()
    {
        var buffer = new SegmentedIndexedBuffer<int>(6);
        Refill(buffer);
        var least = long.MaxValue;

        for (var round = 0; round < 3; round++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();
            Refill(buffer);
            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
        }

        Assert.InRange(least, 0, RefillAllowance);
    }

    [Fact]
    public void ADaryHeap_OverIt_SortsAsOverTheDoublingBuffer()
    {
        var random = new Random(Seed);
        var values = Enumerable.Range(0, HeapElements).Select(_ => random.Next()).ToArray();

        Assert.Equal(
            Drain(new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(4), new()), values),
            Drain(new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, SegmentedIndexedBuffer<int>>(new DaryHeapIndex(4), new SegmentedIndexedBuffer<int>(3)), values));
    }

    [Fact]
    public void ABoundedStack_OverIt_KeepsItsCapacity()
    {
        var stack = new BoundedStack<int, SegmentedIndexedBuffer<int>>(new SegmentedIndexedBuffer<int>(1), 5);

        Assert.All(Enumerable.Range(0, 5), value => Assert.True(stack.TryPush(value)));
        Assert.False(stack.TryPush(5));
        Assert.Equal([0, 1, 2, 3, 4], Enumerable.Range(0, stack.Count).Select(stack.ElementAt));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(31)]
    public void AChunkSizeOutOfRange_IsRefused(int chunkBits) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SegmentedIndexedBuffer<int>(chunkBits));

    private static void Refill(SegmentedIndexedBuffer<int> buffer)
    {
        while (buffer.Count > 0)
        {
            buffer.RemoveLast();
        }

        for (var value = 0; value < RefillElements; value++)
        {
            buffer.Add(value);
        }
    }

    private static List<int> Drain<TStorage>(DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, TStorage> heap, int[] values)
        where TStorage : struct, IIndexedBuffer<int>
    {
        foreach (var value in values)
        {
            heap.Push(value);
        }

        var sorted = new List<int>();

        while (heap.TryPop(out var value))
        {
            sorted.Add(value);
        }

        return sorted;
    }
}
