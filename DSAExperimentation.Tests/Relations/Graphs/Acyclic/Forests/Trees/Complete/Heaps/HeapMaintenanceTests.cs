using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The heap family's frontier (program S, S2). Maintenance is a surface swapped with everything else held:
// under random pushes and pops of elements with many equal priorities, the swap, hole and bottom-up sifts
// and the general walk leave the same array after every operation, at arities two to five and over
// growable, segmented and fixed storage. Every rung of the family then answers alike: the composed heap
// with each sift, DaryHeap (maintenance eliminated), BinaryHeap (shape and sift by hand, storage and order
// open), HeapByTopology (the walk welded to binary arity and HeapArray) and Heap (all by hand) release the
// same elements in the same order - ties included, which shows they break ties by one rule, the first of
// the highest-priority children.
public sealed partial class HeapMaintenanceTests
{
    private const int Seed = 2026;
    private const int Operations = 3000;
    private const int Priorities = 10;
    private const int FixedCapacity = Operations;

    public static TheoryData<int> Arities => [2, 3, 4, 5];

    [Theory]
    [MemberData(nameof(Arities))]
    public void TheFourSifts_LeaveTheSameArray_AfterEveryOperation(int arity)
    {
        var tree = new DaryHeapIndex(arity);
        var swap = new ComposedHeap<(int, int), ByPriority, DaryHeapIndex, GrowableIndexedBuffer<(int, int)>, SwapSift>(tree, new());
        var hole = new ComposedHeap<(int, int), ByPriority, DaryHeapIndex, SegmentedIndexedBuffer<(int, int)>, HoleSift>(tree, new SegmentedIndexedBuffer<(int, int)>(2));
        var bottomUp = new ComposedHeap<(int, int), ByPriority, DaryHeapIndex, FixedIndexedBuffer<(int, int)>, BottomUpSift>(
            tree, new FixedIndexedBuffer<(int, int)>(new (int, int)[FixedCapacity]));
        var walk = new ComposedHeap<(int, int), ByPriority, DaryHeapIndex, GrowableIndexedBuffer<(int, int)>, WalkSift>(tree, new());
        var random = new Random(Seed + arity);

        for (var operation = 0; operation < Operations; operation++)
        {
            if (random.Next(3) == 0)
            {
                var popped = swap.TryPop(out var expected);
                Assert.Equal(popped, hole.TryPop(out var byHole));
                Assert.Equal(popped, bottomUp.TryPop(out var byBottomUp));
                Assert.Equal(popped, walk.TryPop(out var byWalk));
                Assert.Equal(expected, byHole);
                Assert.Equal(expected, byBottomUp);
                Assert.Equal(expected, byWalk);
            }
            else
            {
                var element = (random.Next(Priorities), operation);
                swap.Push(element);
                hole.Push(element);
                bottomUp.Push(element);
                walk.Push(element);
            }

            Assert.Equal(swap.Count, hole.Count);
            Assert.Equal(swap.Count, bottomUp.Count);
            Assert.Equal(swap.Count, walk.Count);
            Assert.All(Enumerable.Range(0, swap.Count), position =>
            {
                Assert.Equal(swap.ElementAt(position), hole.ElementAt(position));
                Assert.Equal(swap.ElementAt(position), bottomUp.ElementAt(position));
                Assert.Equal(swap.ElementAt(position), walk.ElementAt(position));
            });
        }
    }

    [Fact]
    public void EveryRung_ReleasesTheSameElements_TiesIncluded()
    {
        var random = new Random(Seed);
        var pushes = Enumerable.Range(0, Operations).Select(id => (random.Next(Priorities), id)).ToArray();
        var expected = Released(new Heap<(int, int), ByPriority>(), pushes);

        Assert.Equal(expected, Released(new BinaryHeap<(int, int), ByPriority, GrowableIndexedBuffer<(int, int)>>(new()), pushes));
        Assert.Equal(expected, Released(new DaryHeap<(int, int), ByPriority, BinaryHeapIndex, GrowableIndexedBuffer<(int, int)>>(new BinaryHeapIndex(), new()), pushes));
        Assert.Equal(expected, Released(new ComposedHeap<(int, int), ByPriority, BinaryHeapIndex, GrowableIndexedBuffer<(int, int)>, SwapSift>(new BinaryHeapIndex(), new()), pushes));
        Assert.Equal(expected, Released(new ComposedHeap<(int, int), ByPriority, BinaryHeapIndex, SegmentedIndexedBuffer<(int, int)>, HoleSift>(new BinaryHeapIndex(), new()), pushes));
        Assert.Equal(expected, Released(new ComposedHeap<(int, int), ByPriority, BinaryHeapIndex, GrowableIndexedBuffer<(int, int)>, BottomUpSift>(new BinaryHeapIndex(), new()), pushes));
        Assert.Equal(expected, Released(new ComposedHeap<(int, int), ByPriority, BinaryHeapIndex, GrowableIndexedBuffer<(int, int)>, WalkSift>(new BinaryHeapIndex(), new()), pushes));
        Assert.Equal(expected, Released(new HeapByTopology<(int, int), ByPriority>(), pushes));
    }

    [Fact]
    public void BinaryHeap_LeavesTheComposedBinaryHeapsArray()
    {
        var random = new Random(Seed);
        var composed = new ComposedHeap<(int, int), ByPriority, BinaryHeapIndex, GrowableIndexedBuffer<(int, int)>, SwapSift>(new BinaryHeapIndex(), new());
        var binary = new BinaryHeap<(int, int), ByPriority, FixedIndexedBuffer<(int, int)>>(new FixedIndexedBuffer<(int, int)>(new (int, int)[FixedCapacity]));

        for (var operation = 0; operation < Operations; operation++)
        {
            if (random.Next(3) == 0)
            {
                Assert.Equal(composed.TryPop(out var expected), binary.TryPop(out var actual));
                Assert.Equal(expected, actual);
            }
            else
            {
                var element = (random.Next(Priorities), operation);
                composed.Push(element);
                binary.Push(element);
            }

            Assert.All(Enumerable.Range(0, composed.Count), position => Assert.Equal(composed.ElementAt(position), binary.ElementAt(position)));
        }
    }

    [Fact]
    public void ABufferThatIsNotEmpty_IsRefused()
    {
        var storage = new GrowableIndexedBuffer<int>();
        storage.Add(1);

        Assert.Throws<ArgumentException>(() => new ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, SwapSift>(new BinaryHeapIndex(), storage));
        Assert.Throws<ArgumentException>(() => new BinaryHeap<int, MinHeapOrder<int>, GrowableIndexedBuffer<int>>(storage));
    }

    private static List<(int, int)> Released(IPriorityQueue<(int, int), ByPriority> queue, (int, int)[] pushes)
    {
        var released = new List<(int, int)>();
        var cursor = 0;

        // Interleaved: two pushes for each pop, then drain, so the heaps work at every size.
        while (cursor < pushes.Length)
        {
            queue.Push(pushes[cursor++]);

            if (cursor < pushes.Length)
            {
                queue.Push(pushes[cursor++]);
            }

            if (queue.TryPop(out var popped))
            {
                released.Add(popped);
            }
        }

        while (queue.TryPop(out var popped))
        {
            released.Add(popped);
        }

        return released;
    }

    // Minimum priority first; the id rides along unread by the order, so equal priorities are ties.
    private readonly struct ByPriority : IHeapOrder<(int, int)>
    {
        public static bool HasPriority((int, int) candidate, (int, int) incumbent) => candidate.Item1 < incumbent.Item1;
    }
}
