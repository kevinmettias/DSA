using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.Tests.DataStructures.Graph.Contracts.Topologies;

public sealed partial class ChildSlotsChildrenTests
{
    [Fact]
    public void Count_SkipsEmptySlots() =>
        Assert.Equal(1, new ChildSlotsChildren<TestVertex, RightOnly>().Count);

    [Fact]
    public void Get_PutsTheOnePresentChildAtPositionZero() =>
        Assert.Equal(2, new ChildSlotsChildren<TestVertex, RightOnly>().Get(0).Id);

    [Fact]
    public void Get_BothSlotsPresent_SlotZeroBeforeSlotOne()
    {
        var children = new ChildSlotsChildren<TestVertex, BothSlots>();

        Assert.Equal(1, children.Get(0).Id);
        Assert.Equal(2, children.Get(1).Id);
    }

    [Fact]
    public void Get_PastTheLastPresentChild_Throws() =>
        Assert.Throws<IndexOutOfRangeException>(() => new ChildSlotsChildren<TestVertex, RightOnly>().Get(1));

    private sealed class TestVertex(int id)
    {
        public int Id { get; } = id;
    }

    private readonly struct RightOnly : IChildSlots<TestVertex>
    {
        public TestVertex? ChildIn(int slot) => slot == 1 ? new TestVertex(2) : null;
    }

    private readonly struct BothSlots : IChildSlots<TestVertex>
    {
        public TestVertex? ChildIn(int slot) => new TestVertex(slot + 1);
    }
}
