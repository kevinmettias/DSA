using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;
using DSAExperimentation.DataStructures.Heap;

namespace DSAExperimentation.Tests.DataStructures.Graph.Dags.Trees.Arrays;

// The heap array's slot view in D35's shape: presence beside the read, children 2i+1 then 2i+2 below
// Count, a leaf reporting none - including through the compacting bridge over a dense value vertex,
// which is the case the old null-only contract could not state.
public sealed partial class HeapArraySlotsTests
{
    [Fact]
    public void HasChildIn_AnInteriorSlot_HasBothChildren()
    {
        var slots = SlotsOf(7, 0);

        Assert.True(slots.HasChildIn(0));
        Assert.True(slots.HasChildIn(1));
    }

    [Fact]
    public void HasChildIn_TheLastSlot_HasNoChildren()
    {
        var slots = SlotsOf(7, 6);

        Assert.False(slots.HasChildIn(0));
        Assert.False(slots.HasChildIn(1));
    }

    [Fact]
    public void HasChildIn_ASlotWithOnlyALeftChild_HasSlotZeroOnly()
    {
        var slots = SlotsOf(6, 2);

        Assert.True(slots.HasChildIn(0));
        Assert.False(slots.HasChildIn(1));
    }

    [Fact]
    public void ChildIn_EachSlot_IsTheArraysOwnChildIndex()
    {
        var slots = SlotsOf(7, 1);

        Assert.Equal(3, slots.ChildIn(0));
        Assert.Equal(4, slots.ChildIn(1));
    }

    [Fact]
    public void Count_ThroughTheBridge_ALeafReportsNoChild() =>
        Assert.Equal(0, new ChildSlotsChildren<int, HeapArraySlots<int>>(SlotsOf(7, 6)).Count);

    [Fact]
    public void Get_ThroughTheBridge_AnInteriorSlotGivesItsChildrenInOrder()
    {
        var children = new ChildSlotsChildren<int, HeapArraySlots<int>>(SlotsOf(7, 2));

        Assert.Equal(5, children.Get(0));
        Assert.Equal(6, children.Get(1));
    }

    [Fact]
    public void ChildIn_ASlotOutsideTheTwo_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SlotsOf(7, 0).ChildIn(2));

    private static HeapArraySlots<int> SlotsOf(int count, int index)
    {
        var storage = new HeapArray<int>();

        for (var value = 0; value < count; value++)
        {
            storage.Add(value);
        }

        return new HeapArraySlots<int>(storage, index);
    }
}
