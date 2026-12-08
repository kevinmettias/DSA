using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Positional;

// A positional-graph vertex as binary slots: slot 1 finds the child labelled position 1 even when position 0 is
// empty, an empty slot is absent, and a slot past the right is refused.
public sealed partial class PositionalSlotsTests
{
    private static readonly PositionalGraph RightOnly = new(2, [(0, 1, 1)]);

    [Fact]
    public void ChildIn_FindsTheChildLabelledWithTheSlot() => Assert.Equal(1, new PositionalSlots(RightOnly, 0).ChildIn(1));

    [Fact]
    public void HasChildIn_AnEmptyPosition_IsAbsent() => Assert.False(new PositionalSlots(RightOnly, 0).HasChildIn(0));

    [Fact]
    public void ChildIn_ASlotPastTheRight_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PositionalSlots(RightOnly, 0).ChildIn(2));
}
