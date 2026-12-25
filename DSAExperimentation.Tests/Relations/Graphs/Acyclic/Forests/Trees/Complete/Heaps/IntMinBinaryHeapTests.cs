using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The dedicated minimum binary heap (program S, R4) against the heap it replaces, Heap<int,
// MinHeapOrder<int>>: under seeded random scripts with ties it leaves Heap's array after every push and
// pop - which proves its comparison agrees with the order witness it eliminated and that its sift keeps
// Heap's tie rule - and so releases exactly what Heap releases. Scripts outgrow its first array, so the
// doubling is exercised; the empty heap reads and pops nothing.
public sealed partial class IntMinBinaryHeapTests
{
    private const int Seed = 2026;
    private const int Runs = 60;
    private const int Operations = 150;
    private const int Values = 30;
    private const int PopOneIn = 3;
    private const int Negative = -7;

    [Fact]
    public void Push_AndPops_LeaveHeapsArrayAfterEveryOperation()
    {
        var random = new Random(Seed);

        for (var run = 0; run < Runs; run++)
        {
            var dedicated = new IntMinBinaryHeap();
            var general = new Heap<int, MinHeapOrder<int>>();

            for (var operation = 0; operation < Operations; operation++)
            {
                if (general.Count > 0 && random.Next(PopOneIn) == 0)
                {
                    Assert.True(dedicated.TryPop(out var released));
                    Assert.True(general.TryPop(out var expected));
                    Assert.Equal(expected, released);
                }
                else
                {
                    var value = random.Next(Negative, Values);
                    dedicated.Push(value);
                    general.Push(value);
                }

                AssertSameArray(general, dedicated);
            }
        }
    }

    [Fact]
    public void Count_GrowsPastTheFirstArray_AndPopsInAscendingOrder()
    {
        var heap = new IntMinBinaryHeap();

        for (var value = Values; value > 0; value--)
        {
            heap.Push(value);
        }

        Assert.Equal(Values, heap.Count);

        for (var expected = 1; expected <= Values; expected++)
        {
            Assert.True(heap.TryPop(out var released));
            Assert.Equal(expected, released);
        }

        Assert.Equal(0, heap.Count);
    }

    [Fact]
    public void TryPeek_OnAnEmptyHeap_ReadsNothing()
    {
        var peeked = new IntMinBinaryHeap().TryPeek(out var item);

        Assert.False(peeked);
        Assert.Equal(default, item);
    }

    [Fact]
    public void TryPop_OnAnEmptyHeap_ReadsNothing()
    {
        var popped = new IntMinBinaryHeap().TryPop(out var item);

        Assert.False(popped);
        Assert.Equal(default, item);
    }

    [Fact]
    public void ElementAt_ReadsTheLeastAtTheRoot()
    {
        var heap = new IntMinBinaryHeap();

        foreach (var value in new[] { Values, Negative })
        {
            heap.Push(value);
        }

        var root = heap.ElementAt(0);

        Assert.Equal(Negative, root);
    }

    [Fact]
    public void ElementAt_OutsideTheTree_IsRefused()
    {
        var heap = new IntMinBinaryHeap();
        heap.Push(Values);

        Assert.Throws<ArgumentOutOfRangeException>(() => heap.ElementAt(heap.Count));
    }

    private static void AssertSameArray(Heap<int, MinHeapOrder<int>> general, IntMinBinaryHeap dedicated)
    {
        Assert.Equal(general.Count, dedicated.Count);

        for (var position = 0; position < general.Count; position++)
        {
            Assert.Equal(general.ElementAt(position), dedicated.ElementAt(position));
        }
    }
}
