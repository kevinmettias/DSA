using System.Reflection;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Heaps;

// HeapByTopology is held to Heap's answers rather than to a second statement of what a heap is: a
// heap's array is not observable from its public surface, so the two are compared by their removal
// order and by their storage, the latter read through each class's own private field.
public sealed partial class HeapByTopologyTests
{
    private const int SequenceSeed = 20261204;
    private const int SequenceLength = 500;
    private const int ValueBound = 1_000;

    private static readonly FieldInfo HandWrittenStore =
        RequiredField(typeof(Heap<int, MinHeapOrder<int>>), "_store");

    private static readonly FieldInfo TopologyStore =
        RequiredField(typeof(HeapByTopology<int, MinHeapOrder<int>>), "_store");

    [Fact]
    public void Push_Pop_MinHeap_ReturnsElementsInAscendingOrder()
    {
        var heap = new HeapByTopology<int, MinHeapOrder<int>>();
        int[] values = [5, 3, 8, 1, 9, 2, 7];

        foreach (var value in values)
        {
            heap.Push(value);
        }

        Assert.Equal(values.OrderBy(value => value), PopAll(heap));
    }

    [Fact]
    public void Push_Pop_MaxHeap_ReturnsElementsInDescendingOrder()
    {
        var heap = new HeapByTopology<int, MaxHeapOrder<int>>();
        int[] values = [5, 3, 8, 1, 9, 2, 7];

        foreach (var value in values)
        {
            heap.Push(value);
        }

        Assert.Equal(values.OrderByDescending(value => value), PopAll(heap));
    }

    [Fact]
    public void Push_Pop_WithDuplicatePriorities_ReturnsAllOccurrencesInHeapOrder()
    {
        var heap = new HeapByTopology<int, MinHeapOrder<int>>();
        int[] values = [3, 1, 3, 1, 3];

        foreach (var value in values)
        {
            heap.Push(value);
        }

        Assert.Equal(values.OrderBy(value => value), PopAll(heap));
    }

    [Fact]
    public void TryPeek_EmptyHeap_ReturnsFalse()
    {
        var heap = new HeapByTopology<int, MinHeapOrder<int>>();

        Assert.False(heap.TryPeek(out _));
    }

    [Fact]
    public void TryPop_EmptyHeap_ReturnsFalse()
    {
        var heap = new HeapByTopology<int, MinHeapOrder<int>>();

        Assert.False(heap.TryPop(out _));
    }

    [Fact]
    public void TryPeek_NonEmptyHeap_ReturnsTrueAndDoesNotRemoveElement()
    {
        var heap = new HeapByTopology<int, MinHeapOrder<int>>();
        heap.Push(5);
        heap.Push(1);

        var first = heap.TryPeek(out var firstValue);
        var second = heap.TryPeek(out var secondValue);

        Assert.True(first);
        Assert.True(second);
        Assert.Equal(1, firstValue);
        Assert.Equal(1, secondValue);
        Assert.Equal(2, heap.Count);
    }

    [Fact]
    public void Count_ReflectsPushesAndPops()
    {
        var heap = new HeapByTopology<int, MinHeapOrder<int>>();

        Assert.Equal(0, heap.Count);

        heap.Push(1);
        heap.Push(2);

        Assert.Equal(2, heap.Count);

        heap.TryPop(out _);

        Assert.Equal(1, heap.Count);
    }

    // The item's agreement: after every operation the two forms answer the same count and peek, and
    // hold the same array, so the walk's swaps follow the hand-written sift position for position
    // rather than merely yielding the same removals.
    [Fact]
    public void Push_And_TryPop_AgreeWithHeapAfterEveryOperationAndOnTheFinalArray()
    {
        var random = new Random(SequenceSeed);
        var handWritten = new Heap<int, MinHeapOrder<int>>();
        var byTopology = new HeapByTopology<int, MinHeapOrder<int>>();

        for (var step = 0; step < SequenceLength; step++)
        {
            if (handWritten.Count == 0 || random.Next(2) == 0)
            {
                var value = random.Next(-ValueBound, ValueBound);

                handWritten.Push(value);
                byTopology.Push(value);
            }
            else
            {
                Assert.Equal(handWritten.TryPop(out var expected), byTopology.TryPop(out var actual));
                Assert.Equal(expected, actual);
            }

            Assert.Equal(handWritten.Count, byTopology.Count);
            Assert.Equal(PeekOf(handWritten), PeekOf(byTopology));
            Assert.Equal(ArrayOf(handWritten), ArrayOf(byTopology));
        }

        Assert.Equal(ArrayOf(handWritten), ArrayOf(byTopology));
    }

    private static List<Element> PopAll<Element, TOrder>(HeapByTopology<Element, TOrder> heap)
        where TOrder : struct, IHeapOrder<Element>
    {
        var popped = new List<Element>();

        while (heap.TryPop(out var item))
        {
            popped.Add(item);
        }

        return popped;
    }

    private static (bool Found, int Value) PeekOf(Heap<int, MinHeapOrder<int>> heap)
    {
        var found = heap.TryPeek(out var value);

        return (found, value);
    }

    private static (bool Found, int Value) PeekOf(HeapByTopology<int, MinHeapOrder<int>> heap)
    {
        var found = heap.TryPeek(out var value);

        return (found, value);
    }

    // No public surface reads a heap's backing array, so the final-array agreement reads each class's
    // own storage field; HeapArray's Get is internal to the test project through InternalsVisibleTo.
    private static int[] ArrayOf(Heap<int, MinHeapOrder<int>> heap)
        => ElementsOf(StoreOf(HandWrittenStore, heap));

    private static int[] ArrayOf(HeapByTopology<int, MinHeapOrder<int>> heap)
        => ElementsOf(StoreOf(TopologyStore, heap));

    // The storage field is each class's own private state, fixed by the source this test sits beside:
    // a name or a type that no longer matches is a failure that says which, not a null to interpret.
    private static FieldInfo RequiredField(Type type, string name) =>
        type.GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new InvalidOperationException($"{type.Name} no longer declares the private field {name}.");

    private static HeapArray<int> StoreOf(FieldInfo field, object heap) =>
        field.GetValue(heap) as HeapArray<int>
        ?? throw new InvalidOperationException($"The heap's {field.Name} is not its HeapArray storage.");

    private static int[] ElementsOf(HeapArray<int> store)
    {
        var elements = new int[store.Count];

        for (var position = 0; position < store.Count; position++)
        {
            elements[position] = store.Get(position);
        }

        return elements;
    }
}
