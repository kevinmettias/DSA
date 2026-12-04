using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;
using DSAExperimentation.DataStructures.Heap;
using DSAExperimentation.Tests.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.Tests.DataStructures.Graph.Dags.Trees.Arrays;

// The heap array's complete binary tree held to P2.5's tree suite and to the structure's own layout:
// children 2i+1 then 2i+2 below Count, a breadth-first walk from the root visiting every slot in the
// array's own order. The suite is composed rather than inherited because the witness is internal, as
// its storage is.
public sealed partial class HeapArraySuccessorsTests
{
    private const int SlotCount = 7;

    private readonly HeapArraySuccessors<int> _successors = Successors();

    [Fact]
    public void TreeLaw_EveryNonRootHasOneParentAndEverySlotIsReachedOnce() =>
        Assert.Empty(SuccessorLaws.TreeViolations<int, HeapArraySuccessors<int>, OffsetChildren>(
            _successors, [0]));

    [Fact]
    public void Successors_EachSlot_LeadsToItsTwoArrayChildrenInOrder()
    {
        for (var slot = 0; slot < SlotCount; slot++)
        {
            Assert.Equal(ArrayChildren(slot), ChildrenOf(slot));
        }
    }

    [Fact]
    public void Walk_FromTheRoot_VisitsEverySlotInTheArraysOwnOrder()
    {
        var pending = new Queue<int>([0]);
        var visited = new List<int>();

        while (pending.Count > 0)
        {
            var slot = pending.Dequeue();
            visited.Add(slot);

            foreach (var child in ChildrenOf(slot))
            {
                pending.Enqueue(child);
            }
        }

        Assert.Equal(Enumerable.Range(0, SlotCount), visited);
    }

    private static HeapArraySuccessors<int> Successors() => new(Storage());

    private static HeapArray<int> Storage()
    {
        var storage = new HeapArray<int>();

        for (var slot = 0; slot < SlotCount; slot++)
        {
            storage.Add(slot);
        }

        return storage;
    }

    private static int[] ArrayChildren(int slot)
    {
        var first = HeapArrayIndex.LeftChild(slot);
        var children = new List<int>();

        if (first < SlotCount)
        {
            children.Add(first);
        }

        if (first + 1 < SlotCount)
        {
            children.Add(first + 1);
        }

        return [.. children];
    }

    private int[] ChildrenOf(int slot)
    {
        var children = _successors.Successors(slot);
        var ids = new int[children.Count];

        for (var index = 0; index < children.Count; index++)
        {
            ids[index] = children.Get(index);
        }

        return ids;
    }
}
