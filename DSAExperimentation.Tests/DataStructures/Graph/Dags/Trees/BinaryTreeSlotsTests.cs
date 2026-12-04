using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graph.Dags.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graph.Dags.Trees;

public sealed partial class BinaryTreeSlotsTests
{
    // A right-only node's child is slot 1, while the compacted view puts it at position 0 - the
    // identity BinaryTreeChildren loses and this contract keeps.
    [Fact]
    public void ChildIn_ARightOnlyNode_KeepsItsChildInSlotOne()
    {
        var right = new BinaryTreeNode<int>(2);
        var node = new BinaryTreeNode<int>(1) { Right = right };
        var slots = new BinaryTreeSlots<int>(node);
        var children = new ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>(slots);

        Assert.Null(slots.ChildIn(0));
        Assert.Same(right, slots.ChildIn(1));
        Assert.Same(new BinaryTreeChildren<int>(node).Get(0), children.Get(0));
    }

    [Fact]
    public void ChildIn_ALeftOnlyNode_KeepsItsChildInSlotZero()
    {
        var left = new BinaryTreeNode<int>(2);
        var slots = new BinaryTreeSlots<int>(new BinaryTreeNode<int>(1) { Left = left });

        Assert.Same(left, slots.ChildIn(0));
        Assert.Null(slots.ChildIn(1));
    }

    [Fact]
    public void SetChildIn_AWrite_ReadsBackThroughTheReadContract()
    {
        var node = new BinaryTreeNode<int>(1);
        var left = new BinaryTreeNode<int>(2);

        WriteLeft(new BinaryTreeSlots<int>(node), left);

        Assert.Same(left, ReadLeft<int, BinaryTreeSlots<int>>(new BinaryTreeSlots<int>(node)));
    }

    [Fact]
    public void SetChildIn_AnEmptySlotAsNull_EmptiesIt()
    {
        var node = new BinaryTreeNode<int>(1) { Right = new BinaryTreeNode<int>(2) };

        new BinaryTreeSlots<int>(node).SetChildIn(1, null);

        Assert.Null(node.Right);
    }

    [Fact]
    public void ChildIn_ASlotOutsideTheTwo_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BinaryTreeSlots<int>(new BinaryTreeNode<int>(1)).ChildIn(2));

    [Fact]
    public void HasChildIn_AnEmptySlot_IsFalse()
    {
        var slots = new BinaryTreeSlots<int>(new BinaryTreeNode<int>(1) { Right = new BinaryTreeNode<int>(2) });

        Assert.False(slots.HasChildIn(0));
        Assert.True(slots.HasChildIn(1));
    }

    // A writer constrained on the mutable contract compiles: the compile-time gate that keeps a
    // reader from depending on the structure being writable.
    private static void WriteLeft<TValue, TSlots>(TSlots slots, BinaryTreeNode<TValue> child)
        where TSlots : struct, IMutableChildSlots<BinaryTreeNode<TValue>>
        => slots.SetChildIn(0, child);

    private static BinaryTreeNode<TValue>? ReadLeft<TValue, TSlots>(TSlots slots)
        where TSlots : struct, IChildSlots<BinaryTreeNode<TValue>>
        => slots.ChildIn(0);
}
