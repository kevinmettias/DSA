using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The form's slot view in D35's settled shape: presence is HasChildIn, a right-only child keeps slot
// 1, and a leaf reports both slots empty rather than two phantom indices.
public sealed partial class BinaryTreeFormSlotsTests
{
    private const int RightOnlyNode = 2;

    private const int LeafNode = 3;

    [Fact]
    public void HasChildIn_Leaf_ReportsBothSlotsEmpty()
    {
        var slots = new BinaryTreeFormSlots<int>(TestBinaryTreeForms.Sample(), LeafNode);

        Assert.False(slots.HasChildIn(0));
        Assert.False(slots.HasChildIn(1));
    }

    [Fact]
    public void ChildIn_RightOnlyNode_KeepsTheChildInSlotOne()
    {
        var form = TestBinaryTreeForms.Sample();
        var slots = new BinaryTreeFormSlots<int>(form, RightOnlyNode);

        Assert.False(slots.HasChildIn(0));
        Assert.True(slots.HasChildIn(1));
        Assert.Equal(form.RightSlotOf(RightOnlyNode), slots.ChildIn(1));
    }

    [Fact]
    public void ChildIn_SlotPastTheTwo_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new BinaryTreeFormSlots<int>(TestBinaryTreeForms.Sample(), LeafNode).ChildIn(2));
}
