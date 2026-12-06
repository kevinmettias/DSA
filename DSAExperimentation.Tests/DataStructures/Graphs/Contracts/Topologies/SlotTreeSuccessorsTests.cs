using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

// The dedicated tree a form builds, walked through SlotTreeSuccessors, agrees with the form node for
// node: the same count, the same value at each node, and each node's children in slot order with the
// absent slot skipped, so a right-only child is still the right child.
public sealed partial class SlotTreeSuccessorsTests
{
    [Fact]
    public void DedicatedTreeFromAForm_AgreesWithTheForm_NodeForNode()
    {
        var form = TestBinaryTreeForms.Sample();
        var successors = new SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>(default);
        var pending = new Queue<(int FormNode, BinaryTreeNode<int> Node)>();
        pending.Enqueue((form.Root, form.ToBinaryTreeNode()));
        var visited = 0;

        while (pending.Count > 0)
        {
            var (formNode, node) = pending.Dequeue();
            visited++;
            Assert.Equal(form.ValueAt(formNode), node.Value);

            var expected = new[] { form.LeftSlotOf(formNode), form.RightSlotOf(formNode) }
                .Where(slot => slot != BinaryTreeForm<int>.Absent)
                .ToArray();
            var children = successors.Successors(node);

            Assert.Equal(expected.Length, children.Count);

            for (var position = 0; position < expected.Length; position++)
            {
                pending.Enqueue((expected[position], children.Get(position)));
            }
        }

        Assert.Equal(form.Count, visited);
    }

    [Fact]
    public void Successors_RightOnlyChild_KeepsItsRightSlotInTheView()
    {
        var root = TestBinaryTreeForms.Sample().ToBinaryTreeNode();
        var rightOnly = root.Right ?? throw new InvalidOperationException("The sample's node 2 has a right child.");
        var slots = new BinaryTreeSlotsSource<int>().SlotsOf(rightOnly);

        Assert.False(slots.HasChildIn(0));
        Assert.True(slots.HasChildIn(1));
        Assert.Equal(6, new SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>(default)
            .Successors(rightOnly).Get(0).Value);
    }

    // The dedicated derivation joins P2.5's tree suite: the tree a form builds, reached through
    // SlotTreeSuccessors, keeps the tree tier's laws by construction.
    public sealed class DedicatedTreeFromForm
        : TreeSuccessorsContractTests<
            BinaryTreeNode<int>,
            SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>,
            ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>
    {
        private readonly BinaryTreeNode<int> _root = BuildRoot();

        protected override SlotTreeSuccessors<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>
            Successors => default;

        protected override IReadOnlyList<BinaryTreeNode<int>> Roots => [_root];

        private static BinaryTreeNode<int> BuildRoot() => TestBinaryTreeForms.Sample().ToBinaryTreeNode();
    }
}
