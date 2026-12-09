using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Reducing;
using DSAExperimentation.Tests.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Dags.Trees.Reducing;

// The binary tier's in-order over slots, on the dedicated tree's slots and on the form's: both join
// the binary-tree order suite, and the two negative witnesses - one returning the right slot before
// the left, one dropping each right subtree - each fail a law, so the suite is proved against the
// defects it exists to catch.
public sealed partial class InOrderSlotReduceOrderTests
{
    [Fact]
    public void Evaluate_FormSearchTree_EntersTheValuesAscending()
    {
        var form = SearchTreeForms.SearchTree();
        var order = BinaryOrders.InOrder<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(new BinaryTreeFormSlotsSource<int>(form), form.Root);

        Assert.Equal(SearchTreeForms.SearchTreeInOrder, order.Select(form.ValueAt));
    }

    [Fact]
    public void Evaluate_RightBeforeLeftWitness_FailsTheSearchOrderLaw()
    {
        var form = SearchTreeForms.SearchTree();
        var swapped = new MirroredSource<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(new BinaryTreeFormSlotsSource<int>(form));
        var order = BinaryOrders.InOrder<int, MirroredSlots<int, BinaryTreeFormSlots<int>>, MirroredSource<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>>(
            swapped, form.Root);

        Assert.NotEmpty(BinaryOrderLaws.SearchOrderViolations([.. order.Select(form.ValueAt)]));
    }

    [Fact]
    public void Evaluate_WitnessDroppingASubtree_FailsThePermutationLaw()
    {
        var form = SearchTreeForms.SearchTree();
        var dropped = new RightDroppedSource<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(new BinaryTreeFormSlotsSource<int>(form));
        var order = BinaryOrders.InOrder<int, RightDroppedSlots<int, BinaryTreeFormSlots<int>>, RightDroppedSource<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>>(
            dropped, form.Root);

        Assert.NotEmpty(BinaryOrderLaws.PermutationViolations(order, form.Count));
    }

    public sealed class OverDedicatedTree
        : BinaryTreeOrderContractTests<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>
    {
        private readonly BinaryTreeNode<int> _root = BuildRoot();

        protected override BinaryTreeSlotsSource<int> Source => default;

        protected override BinaryTreeNode<int> Root => _root;

        protected override int NodeCount => SearchTreeForms.SearchTreeCount;

        protected override int ValueOf(BinaryTreeNode<int> vertex) => vertex.Value;

        private static BinaryTreeNode<int> BuildRoot() => SearchTreeForms.SearchTree().ToBinaryTreeNode();
    }

    public sealed class OverForm : BinaryTreeOrderContractTests<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>
    {
        private readonly BinaryTreeForm<int> _form = SearchTreeForms.SearchTree();

        protected override BinaryTreeFormSlotsSource<int> Source => new(_form);

        protected override int Root => _form.Root;

        protected override int NodeCount => _form.Count;

        protected override int ValueOf(int vertex) => _form.ValueAt(vertex);
    }
}
