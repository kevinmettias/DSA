using DSAExperimentation.Algorithms.Sequences.Selection;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The binary-heap contract's laws (ICompleteTreeHeap over BinaryHeapIndex; program S, R4), held by every
// heap that declares it, from the fully composed one to the dedicated integer heap. After every push and
// pop of seeded random scripts, with ties: the positions 0 to Count - 1 hold exactly the model's multiset,
// no position outranks its parent, and position 0 is what TryPeek reads. Positions outside the tree are
// refused. And the one consumer written against the contract, HeapTreeSelection.Best, reads from each the
// k best elements for every k, best first, without changing a single position.
public abstract class CompleteTreeHeapContractTests<THeap, TOrder>
    where THeap : ICompleteTreeHeap<int, TOrder, BinaryHeapIndex>
    where TOrder : struct, IHeapOrder<int>
{
    private const int Seed = 2026;
    private const int Runs = 40;
    private const int Operations = 120;
    private const int Values = 25;
    private const int PopOneIn = 3;
    private const int SelectionRuns = 10;
    private const int PastCount = 3;

    [Fact]
    public void ElementAt_AfterEveryOperation_IsTheModelsMultisetInHeapOrder()
    {
        var random = new Random(Seed);

        for (var run = 0; run < Runs; run++)
        {
            var heap = Create(Operations);
            var model = new List<int>();

            for (var operation = 0; operation < Operations; operation++)
            {
                Step(heap, model, random);
                AssertHoldsTheModelInHeapOrder(heap, model);
                AssertPeeksTheRoot(heap);
            }
        }
    }

    [Fact]
    public void ElementAt_OutsideTheTree_IsRefused()
    {
        var heap = Create(Operations);
        heap.Push(Values);

        Assert.Throws<ArgumentOutOfRangeException>(() => heap.ElementAt(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => heap.ElementAt(heap.Count));
    }

    [Fact]
    public void Best_ForEveryK_ReadsTheBestInOrder_AndLeavesEveryPositionUnchanged()
    {
        var random = new Random(Seed + 1);

        for (var run = 0; run < SelectionRuns; run++)
        {
            var (heap, model) = Scripted(random);
            var before = Positions(heap);
            var ordered = Ordered(model);

            for (var k = 0; k <= heap.Count + PastCount; k++)
            {
                var best = HeapTreeSelection.Best<THeap, int, TOrder>(heap, k);

                Assert.Equal(ordered.Take(k), best);
                Assert.Equal(before, Positions(heap));
            }
        }
    }

    // An empty heap able to hold at least capacity elements, which sizes the fixed buffers some configurations use.
    protected abstract THeap Create(int capacity);

    // A heap and its model after a whole script.
    private (THeap Heap, List<int> Model) Scripted(Random random)
    {
        var heap = Create(Operations);
        var model = new List<int>();

        for (var operation = 0; operation < Operations; operation++)
        {
            Step(heap, model, random);
        }

        return (heap, model);
    }

    // One script step: a pop one time in PopOneIn when the heap holds anything, else a push of a value
    // drawn from a small range so that ties occur.
    private static void Step(THeap heap, List<int> model, Random random)
    {
        if (model.Count > 0 && random.Next(PopOneIn) == 0)
        {
            Assert.True(heap.TryPop(out var popped));
            Assert.Equal(Ordered(model)[0], popped);
            Assert.True(model.Remove(popped));
            return;
        }

        var value = random.Next(Values);
        heap.Push(value);
        model.Add(value);
    }

    // Completeness and heap order: the positions hold the model's multiset, and none outranks its parent.
    private static void AssertHoldsTheModelInHeapOrder(THeap heap, List<int> model)
    {
        var positions = Positions(heap);
        var shape = default(BinaryHeapIndex);

        Assert.Equal(model.Order(), positions.Order());

        for (var position = 1; position < positions.Length; position++)
        {
            Assert.False(TOrder.HasPriority(positions[position], positions[shape.Parent(position)]));
        }
    }

    // Position 0 is what TryPeek reads, and TryPeek reads something exactly when the heap holds anything.
    private static void AssertPeeksTheRoot(THeap heap)
    {
        var peeked = heap.TryPeek(out var top);

        Assert.Equal(heap.Count > 0, peeked);

        if (peeked)
        {
            Assert.Equal(heap.ElementAt(0), top);
        }
    }

    private static int[] Positions(THeap heap) =>
        [.. Enumerable.Range(0, heap.Count).Select(heap.ElementAt)];

    // The release order TOrder promises, by a sort under the same order: for plain ints the priorities are
    // the values, so ties are indistinguishable.
    private static List<int> Ordered(List<int> values)
    {
        var sorted = new List<int>(values);
        sorted.Sort((left, right) => Rank(left, right));
        return sorted;
    }

    private static int Rank(int left, int right)
    {
        if (TOrder.HasPriority(left, right))
        {
            return -1;
        }

        return TOrder.HasPriority(right, left) ? 1 : 0;
    }
}
