using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// AR2.1: the d-ary heap's computed successor topology read by the general engines, at d = 2
// (BinaryHeapIndex), 3 and 4 (DaryHeapIndex) over both buffers. Depth-first and breadth-first reduces
// visit every position once, TreeFold gives the size and height of a complete d-ary tree of that count,
// every edge keeps the heap order, d = 2 agrees with HeapArrayIndex, and one witness, taken once, follows
// the heap through repeated growth and shrinkage - read after each change, never during one. The owner's
// edge cases: empty and single-element heaps, a partial final level, a branching factor above the count,
// positions near int.MaxValue, and invalid branching factors.
public sealed class DaryHeapSuccessorsTests
{
    private const int Seed = 2026;
    private const int MaxElements = 90;
    private const int Rounds = 6;

    [Fact]
    public void Binary_HoldsAcrossRandomHeapsAndBothBuffers()
    {
        AssertRandomHeaps(new BinaryHeapIndex(), () => new GrowableIndexedBuffer<int>());
        AssertRandomHeaps(new BinaryHeapIndex(), () => new FixedIndexedBuffer<int>(new int[MaxElements * Rounds]));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void Dary_HoldsAcrossRandomHeapsAndBothBuffers(int branchingFactor)
    {
        AssertRandomHeaps(new DaryHeapIndex(branchingFactor), () => new GrowableIndexedBuffer<int>());
        AssertRandomHeaps(new DaryHeapIndex(branchingFactor), () => new FixedIndexedBuffer<int>(new int[MaxElements * Rounds]));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void EmptyHeap_HasNoVertexAndNoChildren(int branchingFactor)
    {
        var heap = new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(
            new DaryHeapIndex(branchingFactor), new GrowableIndexedBuffer<int>());

        Assert.Equal(0, heap.Vertices.Count);
        Assert.Equal(0, heap.Successors.Successors(0).Count);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void SingleElementHeap_IsARootWithNoChildren(int branchingFactor)
    {
        var storage = new GrowableIndexedBuffer<int>();
        var heap = new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(branchingFactor), storage);
        heap.Push(7);

        AssertTopology(heap.Successors, heap.Vertices, storage, branchingFactor);
        Assert.Equal(0, heap.Successors.Successors(0).Count);
    }

    // One child on the last level: the root's first child has one child of its own and the rest none.
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void PartialFinalLevel_CutsTheLastParentsChildren(int branchingFactor)
    {
        var storage = new GrowableIndexedBuffer<int>();
        var heap = new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(branchingFactor), storage);

        for (var value = 0; value < branchingFactor + 2; value++)
        {
            heap.Push(value);
        }

        AssertTopology(heap.Successors, heap.Vertices, storage, branchingFactor);
        Assert.Equal(1, heap.Successors.Successors(1).Count);
        Assert.Equal(0, heap.Successors.Successors(2).Count);
    }

    [Fact]
    public void BranchingFactorAboveTheCount_GivesTheRootEveryOtherPosition()
    {
        var storage = new GrowableIndexedBuffer<int>();
        var heap = new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(8), storage);

        foreach (var value in new[] { 5, 3, 9, 1, 4 })
        {
            heap.Push(value);
        }

        AssertTopology(heap.Successors, heap.Vertices, storage, 8);
        Assert.Equal(4, heap.Successors.Successors(0).Count);
        Assert.All(Enumerable.Range(1, 4), position => Assert.Equal(0, heap.Successors.Successors(position).Count));
    }

    // A buffer that only reports a count of int.MaxValue: the positions near the limit get their children
    // without the arithmetic overflowing, and a position whose first child would pass int.MaxValue has none.
    [Fact]
    public void PositionsNearTheIntLimit_GetChildrenWithoutOverflow()
    {
        var ternary = new DaryHeapSuccessors<int, DaryHeapIndex, CountOnly>(new DaryHeapIndex(3), new CountOnly(int.MaxValue));
        const int lastTernaryParent = 715_827_881;

        Assert.Equal(new[] { 2_147_483_644, 2_147_483_645, 2_147_483_646 }, ChildrenOf(ternary, lastTernaryParent));
        Assert.Empty(ChildrenOf(ternary, lastTernaryParent + 1));
        Assert.Empty(ChildrenOf(ternary, lastTernaryParent + 2));
        Assert.Empty(ChildrenOf(ternary, int.MaxValue - 1));

        var binary = new DaryHeapSuccessors<int, BinaryHeapIndex, CountOnly>(new BinaryHeapIndex(), new CountOnly(int.MaxValue));
        const int lastBinaryParent = 1_073_741_822;

        Assert.Equal(new[] { 2_147_483_645, 2_147_483_646 }, ChildrenOf(binary, lastBinaryParent));
        Assert.Empty(ChildrenOf(binary, lastBinaryParent + 1));
        Assert.Empty(ChildrenOf(binary, lastBinaryParent + 2));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(-3)]
    public void InvalidBranchingFactor_IsRefused(int branchingFactor) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DaryHeapIndex(branchingFactor));

    // Random pushes and pops in rounds; one witness and one universe, taken before the first push, are read
    // after every round and must describe the heap as it then is.
    private static void AssertRandomHeaps<TTree, TStorage>(TTree tree, Func<TStorage> newStorage)
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<int>
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < 10; trial++)
        {
            var storage = newStorage();
            var heap = new DaryHeap<int, MinHeapOrder<int>, TTree, TStorage>(tree, storage);
            var successors = heap.Successors;
            var vertices = heap.Vertices;

            for (var round = 0; round < Rounds; round++)
            {
                for (var push = random.Next(MaxElements); push > 0; push--)
                {
                    heap.Push(random.Next(-1000, 1000));
                }

                AssertTopology(successors, vertices, storage, tree.BranchingFactor);

                for (var pop = random.Next(heap.Count + 1); pop > 0; pop--)
                {
                    Assert.True(heap.TryPop(out _));
                }

                AssertTopology(successors, vertices, storage, tree.BranchingFactor);
            }
        }
    }

    private static void AssertTopology<TTree, TStorage>(
        DaryHeapSuccessors<int, TTree, TStorage> successors,
        DaryHeapVertices<int, TStorage> vertices,
        TStorage storage,
        int branchingFactor)
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<int>
    {
        var count = storage.Count;

        Assert.Equal(count, vertices.Count);

        if (count == 0)
        {
            return;
        }

        Assert.Equal(count, TreeFold.Fold<DaryHeapSuccessors<int, TTree, TStorage>, int, IndexRangeChildren, SizeAlgebra<int>, int>(successors, 0, default));
        Assert.Equal(
            CompleteTreeHeight(count, branchingFactor),
            TreeFold.Fold<DaryHeapSuccessors<int, TTree, TStorage>, int, IndexRangeChildren, HeightAlgebra<int>, int>(successors, 0, default));

        var depthFirst = Reduce.Tree<DaryHeapSuccessors<int, TTree, TStorage>, int, IndexRangeChildren, DepthFirstReduceOrder<int>, Recording, List<int>>(
            successors, 0, []);
        var breadthFirst = Reduce.Tree<DaryHeapSuccessors<int, TTree, TStorage>, int, IndexRangeChildren, BreadthFirstReduceOrder<int>, Recording, List<int>>(
            successors, 0, []);

        Assert.Equal(Enumerable.Range(0, count), depthFirst.Order());
        Assert.Equal(Enumerable.Range(0, count), breadthFirst);

        for (var position = 0; position < count; position++)
        {
            var children = ChildrenOf(successors, position);

            Assert.All(children, child => Assert.False(
                MinHeapOrder<int>.HasPriority(storage.Get(child), storage.Get(position)),
                $"Position {child} outranks its parent {position}."));

            if (branchingFactor == 2)
            {
                var left = HeapArrayIndex.LeftChild(position);
                Assert.Equal(new[] { left, left + 1 }.Where(child => child < count), children);
            }
        }
    }

    private static int[] ChildrenOf<TTree, TStorage>(DaryHeapSuccessors<int, TTree, TStorage> successors, int position)
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<int>
    {
        var children = successors.Successors(position);

        return [.. Enumerable.Range(0, children.Count).Select(children.Get)];
    }

    // The levels a complete tree of this many nodes has at this branching factor.
    private static int CompleteTreeHeight(int count, int branchingFactor)
    {
        var height = 0;
        var capacity = 0L;
        var levelWidth = 1L;

        while (capacity < count)
        {
            capacity += levelWidth;
            levelWidth *= branchingFactor;
            height++;
        }

        return height;
    }

    // Records the order positions are entered in.
    private readonly struct Recording : IReduceAlgebra<int, List<int>>
    {
        public static List<int> Seed => [];

        public static List<int> Enter(List<int> state, int node, int depth)
        {
            state.Add(node);
            return state;
        }
    }

    // A buffer that reports a count and holds nothing, for arithmetic at the int limit.
    private readonly struct CountOnly(int count) : IIndexedBuffer<int>
    {
        public int Count => count;

        public int Get(int index) => throw new NotSupportedException();

        public void Set(int index, int value) => throw new NotSupportedException();

        public void Add(int value) => throw new NotSupportedException();

        public void RemoveLast() => throw new NotSupportedException();
    }
}
