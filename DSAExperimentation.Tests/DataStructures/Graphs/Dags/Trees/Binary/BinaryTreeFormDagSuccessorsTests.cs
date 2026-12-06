using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The form derived as a DAG: a right-only node's one successor is its right child, and the witness
// keeps the DAG tier's laws by construction. Its agreement with the other three derivations is
// BinaryTreeFormSuccessorsTests'.
public sealed partial class BinaryTreeFormDagSuccessorsTests
{
    private const int RightOnlyNode = 2;

    [Fact]
    public void Successors_RightOnlyNode_IsItsRightChildAlone()
    {
        var form = TestBinaryTreeForms.Sample();
        var children = new BinaryTreeFormDagSuccessors<int>(form).Successors(RightOnlyNode);

        Assert.Equal(1, children.Count);
        Assert.Equal(form.RightSlotOf(RightOnlyNode), children.Get(0));
    }

    public sealed class FormAsDag
        : DagSuccessorsContractTests<int, BinaryTreeFormDagSuccessors<int>, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>
    {
        private readonly BinaryTreeForm<int> _form = BuildForm();

        protected override BinaryTreeFormDagSuccessors<int> Successors => new(_form);

        protected override IReadOnlyList<int> Roots => [_form.Root];

        private static BinaryTreeForm<int> BuildForm() => TestBinaryTreeForms.Sample();
    }
}
