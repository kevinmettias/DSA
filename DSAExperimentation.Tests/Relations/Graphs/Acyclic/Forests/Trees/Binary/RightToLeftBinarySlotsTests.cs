using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The dedicated slots: slot 0 the left child, an absent child absent, and a slot past the right refused.
public sealed partial class RightToLeftBinarySlotsTests
{
    [Fact]
    public void ChildIn_SlotZeroIsTheLeftChild() => Assert.Equal(3, new RightToLeftBinarySlots(3, 4).ChildIn(0));

    [Fact]
    public void HasChildIn_AnAbsentChild_IsAbsent() => Assert.False(new RightToLeftBinarySlots(-1, 4).HasChildIn(0));

    [Fact]
    public void ChildIn_ASlotPastTheRight_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new RightToLeftBinarySlots(3, 4).ChildIn(2));
}
