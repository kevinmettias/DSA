using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PriorityQueues;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Orders.PriorityQueues;

// Every IPriorityQueue witness - Heap's hand-written sift, DaryHeap's walk over a complete-tree shape
// and HeapByTopology's general walk - answers the contract's laws under both orders; and witnesses
// that rank by the same order release the same sequence of priorities from the same pushes. Since S2
// (program S, 2026-12-08) the suite covers every implementation the inventory found outside it: both
// linked heaps under both orders, a quaternary shape, and the segmented buffer - and the composed heap
// under two sifts and the partially specialized binary heap - and since the meld family's arms the binomial and
// randomized heaps, the array heap made meldable, and the scanned list.
// Its configurations are generated from PriorityQueueConfigurations (phase 5), one per configuration declared
// Verified; this class keeps only the arities and capacity the factories take.
[LawConfigurations(typeof(PriorityQueueConfigurations))]
public sealed partial class PriorityQueueCapabilityTests
{
    private const int Ternary = 3;
    private const int Quaternary = 4;
    private const int Capacity = 400;
    private const int ChunkBits = 2;

    private static readonly int[] Pushes = [4, 1, 7, 1, 9, 0, 6];

    [Fact]
    public void Witnesses_RankingByTheMinimumOrder_ReleaseTheSamePriorities()
    {
        var expected = Released(new Heap<int, MinHeapOrder<int>>());

        Assert.Equal(expected, Released(new HeapByTopology<int, MinHeapOrder<int>>()));
        Assert.Equal(expected, Released(new DaryHeap<int, MinHeapOrder<int>, DaryHeapIndex, GrowableIndexedBuffer<int>>(new DaryHeapIndex(Ternary), new())));
    }

    [Fact]
    public void Witnesses_RankingByTheMaximumOrder_ReleaseTheSamePriorities()
    {
        var expected = Released(new Heap<int, MaxHeapOrder<int>>());

        Assert.Equal(expected, Released(new HeapByTopology<int, MaxHeapOrder<int>>()));
        Assert.Equal(expected, Released(new DaryHeap<int, MaxHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>>(new BinaryHeapIndex(), new())));
    }

    private static List<int> Released<TOrder>(IPriorityQueue<int, TOrder> queue)
        where TOrder : struct, IHeapOrder<int>
    {
        foreach (var value in Pushes)
        {
            queue.Push(value);
        }

        var released = new List<int>();

        while (queue.TryPop(out var item))
        {
            released.Add(item);
        }

        return released;
    }
}
