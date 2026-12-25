using DSAExperimentation.Algorithms.Sequences.Selection;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Selection;

// Heap selection against the sort it replaces: on random runs with repeats, the k values a min-first
// order releases last are the k largest, released ascending, and under a max-first order the k
// smallest, released descending - whatever queue holds them, including one heap over one fixed array
// reused across selections.
public sealed class HeapSelectionTests
{
    private const int RunCount = 200;
    private const int MaxLength = 30;
    private const int ValueRange = 10;
    private const int Seed = 2026;
    private const int WorkspaceSlots = 8;

    [Fact]
    public void Select_MinFirstOrder_KeepsTheLargestAscending()
    {
        var random = new Random(Seed);

        for (var run = 0; run < RunCount; run++)
        {
            var values = RandomValues(random);
            var k = random.Next(MaxLength + 2);

            var expected = values.Order().TakeLast(k).ToArray();

            Assert.Equal(expected, HeapSelection.Select<int, MinHeapOrder<int>>(values, k));
            Assert.Equal(expected, HeapSelection.Select<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>>(values, k, new()));
        }
    }

    [Fact]
    public void Select_MaxFirstOrder_KeepsTheSmallestDescending()
    {
        var random = new Random(Seed);

        for (var run = 0; run < RunCount; run++)
        {
            var values = RandomValues(random);
            var k = random.Next(MaxLength + 2);

            var expected = values.OrderDescending().TakeLast(k).ToArray();

            Assert.Equal(expected, HeapSelection.Select<int, MaxHeapOrder<int>>(values, k));
        }
    }

    [Fact]
    public void Select_OneFixedWorkspace_ServesManySelections()
    {
        var random = new Random(Seed);
        var workspace = new DaryHeap<int, MinHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>>(
            new BinaryHeapIndex(), new FixedIndexedBuffer<int>(new int[WorkspaceSlots]));

        for (var run = 0; run < RunCount; run++)
        {
            var values = RandomValues(random);

            var selected = HeapSelection.Select<int, MinHeapOrder<int>, DaryHeap<int, MinHeapOrder<int>, BinaryHeapIndex, FixedIndexedBuffer<int>>>(
                values, WorkspaceSlots, workspace);

            Assert.Equal(values.Order().TakeLast(WorkspaceSlots), selected);
            Assert.Equal(0, workspace.Count);
        }
    }

    [Fact]
    public void Select_ZeroOrNegativeK_SelectsNothingOrThrows()
    {
        Assert.Empty(HeapSelection.Select<int, MinHeapOrder<int>>([3, 1, 2], 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => HeapSelection.Select<int, MinHeapOrder<int>>([3, 1, 2], -1));
    }

    [Fact]
    public void Select_QueueAlreadyHoldingValues_Throws()
    {
        var queue = new Heap<int, MinHeapOrder<int>>();
        queue.Push(1);

        Assert.Throws<ArgumentException>(() => HeapSelection.Select<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>>([2], 1, queue));
    }

    private static int[] RandomValues(Random random)
        => [.. Enumerable.Range(0, random.Next(MaxLength)).Select(_ => random.Next(ValueRange))];
}
