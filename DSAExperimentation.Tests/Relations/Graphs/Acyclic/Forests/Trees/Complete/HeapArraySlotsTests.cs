using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The heap array's slot view held to P2.4's slot law in D35's shape: slot 0 is the 2i + 1 position
// and slot 1 the 2i + 2 position, presence is HasChildIn beside an int that has no null, and the
// compacting bridge reports a leaf with no phantom children.
public sealed partial class HeapArraySlotsTests
{
    private const int SlotCount = 7;

    [Fact]
    public void ChildIn_SlotZero_IsTheLeftArrayChild()
    {
        var slots = new HeapArraySlots<int>(Storage(SlotCount), 0);

        Assert.True(slots.HasChildIn(0));
        Assert.Equal(1, slots.ChildIn(0));
    }

    [Fact]
    public void ChildIn_SlotOne_IsTheRightArrayChild()
    {
        var slots = new HeapArraySlots<int>(Storage(SlotCount), 0);

        Assert.True(slots.HasChildIn(1));
        Assert.Equal(2, slots.ChildIn(1));
    }

    [Fact]
    public void ChildIn_ALeftOnlyNode_KeepsItsChildInSlotZero()
    {
        var slots = new HeapArraySlots<int>(Storage(SlotCount - 1), 2);

        Assert.True(slots.HasChildIn(0));
        Assert.Equal(5, slots.ChildIn(0));
        Assert.False(slots.HasChildIn(1));
    }

    [Fact]
    public void HasChildIn_ALeaf_ReportsNoChild()
    {
        var slots = new HeapArraySlots<int>(Storage(SlotCount), 3);

        Assert.False(slots.HasChildIn(0));
        Assert.False(slots.HasChildIn(1));
    }

    [Fact]
    public void ChildSlotsChildren_ALeaf_HasNoChildren()
    {
        var children = new ChildSlotsChildren<int, HeapArraySlots<int>>(
            new HeapArraySlots<int>(Storage(SlotCount), 6));

        Assert.Equal(0, children.Count);
    }

    [Fact]
    public void ChildSlotsChildren_ABranch_CompactsItsSlotsInOrder()
    {
        var children = new ChildSlotsChildren<int, HeapArraySlots<int>>(
            new HeapArraySlots<int>(Storage(SlotCount), 2));

        Assert.Equal(2, children.Count);
        Assert.Equal(5, children.Get(0));
        Assert.Equal(6, children.Get(1));
    }

    [Fact]
    public void ChildIn_ASlotOutsideTheTwo_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new HeapArraySlots<int>(Storage(SlotCount), 0).ChildIn(2));

    [Fact]
    public void HasChildIn_ASlotOutsideTheTwo_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new HeapArraySlots<int>(Storage(SlotCount), 0).HasChildIn(2));

    private static HeapArray<int> Storage(int count)
    {
        var storage = new HeapArray<int>();

        for (var slot = 0; slot < count; slot++)
        {
            storage.Add(slot);
        }

        return storage;
    }
}
