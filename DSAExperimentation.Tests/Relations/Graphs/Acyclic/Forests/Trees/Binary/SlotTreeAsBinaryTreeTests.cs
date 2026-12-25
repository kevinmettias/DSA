using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The binary-tree-general arm in its natural order, over the arena form: a node's children view holds its left
// child first, and its slots are the form's.
public sealed partial class SlotTreeAsBinaryTreeTests
{
    [Fact]
    public void Successors_HoldTheLeftChildFirst()
    {
        var form = LoneChildBinaryTreeForms.Form();
        var children = new SlotTreeAsBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(new(form)).Successors(form.Root);

        Assert.Equal([form.LeftSlotOf(form.Root), form.RightSlotOf(form.Root)], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void SlotsOf_IsTheSourcesSlotView()
    {
        var form = LoneChildBinaryTreeForms.Form();
        var slots = new SlotTreeAsBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(new(form)).SlotsOf(form.Root);

        Assert.Equal(form.RightSlotOf(form.Root), slots.ChildIn(1));
    }
}
