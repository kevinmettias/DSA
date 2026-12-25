using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A binary bounded-tree vertex as slots: slot 1 is position 1, an empty position is absent, and a slot past the
// right is refused.
public sealed partial class BoundedTreeSlotsTests
{
    private static readonly BoundedTree<BinaryArity> RightOnly = new([-1, 1, -1, -1]);

    [Fact]
    public void ChildIn_ReadsThePositionOfTheSlot() => Assert.Equal(1, new BoundedTreeSlots(RightOnly, 0).ChildIn(1));

    [Fact]
    public void HasChildIn_AnEmptyPosition_IsAbsent() => Assert.False(new BoundedTreeSlots(RightOnly, 0).HasChildIn(0));

    [Fact]
    public void ChildIn_ASlotPastTheRight_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedTreeSlots(RightOnly, 0).ChildIn(2));
}
