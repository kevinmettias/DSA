using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Tests.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

// The binary tier's in-order over slots, on the dedicated tree's slots and on the form's: both join
// the binary-tree order suite, and the two negative witnesses - one returning the right slot before
// the left, one dropping each right subtree - each fail a law, so the suite is proved against the
// defects it exists to catch. The suite's configurations are generated from
// BinaryTreeOrderContractsConfigurations.
[LawConfigurations(typeof(BinaryTreeOrderContractsConfigurations))]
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
        var swapped = new MirroredSlotsSource<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(new BinaryTreeFormSlotsSource<int>(form));
        var order = BinaryOrders.InOrder<int, MirroredSlots<int, BinaryTreeFormSlots<int>>, MirroredSlotsSource<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>>(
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
}
