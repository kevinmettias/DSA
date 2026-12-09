using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The form's slots source hands back the form's slot view of the node asked for.
public sealed partial class BinaryTreeFormSlotsSourceTests
{
    [Fact]
    public void SlotsOf_ANode_ReadsTheFormsLeftAndRightSlots()
    {
        var form = TestBinaryTreeForms.Sample();
        var slots = new BinaryTreeFormSlotsSource<int>(form).SlotsOf(form.Root);

        Assert.Equal((form.LeftSlotOf(form.Root), form.RightSlotOf(form.Root)), (slots.ChildIn(0), slots.ChildIn(1)));
    }
}
