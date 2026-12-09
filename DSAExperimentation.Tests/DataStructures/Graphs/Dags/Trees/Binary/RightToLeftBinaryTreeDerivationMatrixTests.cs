using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;
using static DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.DerivationMatrixTiers;
using Forms = DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.LoneChildBinaryTreeForms;
using Tree = DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.LoneChildBinaryTree;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// Every implementation of IRightToLeftBinaryTree under every algorithm tier (program S): the graph-derived,
// DAG-derived and tree-derived configurations, the binary-tree-general configuration over the arena form and over
// linked nodes, and the dedicated tree. Each states the whole contract, so each reaches all four columns, and each
// answers the tree's known values with its children read right first. BinaryTreeDerivationMatrixTests holds the
// representations in their natural order, where the less general ones reach fewer columns.
public sealed partial class RightToLeftBinaryTreeDerivationMatrixTests
{
    [Fact]
    public void GraphDerived_EveryTier_AnswersRightFirst() =>
        AssertEveryTier<PositionalGraphAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(
            new(Forms.Graph()), Tree.Root, Label, Tree.PreOrderRightFirst, Tree.PostOrderRightFirst);

    [Fact]
    public void DagDerived_EveryTier_AnswersRightFirst() =>
        AssertEveryTier<PositionalDagAsRightToLeftBinaryTree, int, ReversedChildren<int, PositionalChildren>, PositionalSlots>(
            new(Forms.Dag()), Tree.Root, Label, Tree.PreOrderRightFirst, Tree.PostOrderRightFirst);

    [Fact]
    public void TreeDerived_EveryTier_AnswersRightFirst() =>
        AssertEveryTier<BoundedTreeAsRightToLeftBinaryTree, int, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>(
            new(Forms.Bounded()), Tree.Root, Label, Tree.PreOrderRightFirst, Tree.PostOrderRightFirst);

    [Fact]
    public void BinaryDerivedOverTheForm_EveryTier_AnswersRightFirst() =>
        AssertEveryTier<
            SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>, int,
            ReversedChildren<int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>>, BinaryTreeFormSlots<int>>(
            new(new(Forms.Form())), Tree.Root, Label, Tree.PreOrderRightFirst, Tree.PostOrderRightFirst);

    [Fact]
    public void BinaryDerivedOverLinkedNodes_EveryTier_AnswersRightFirst() =>
        AssertEveryTier<
            SlotTreeAsRightToLeftBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>, BinaryTreeNode<int>,
            ReversedChildren<BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>>, BinaryTreeSlots<int>>(
            default, Forms.LinkedRoot(), node => node.Value, Tree.PreOrderRightFirst, Tree.PostOrderRightFirst);

    [Fact]
    public void Dedicated_EveryTier_AnswersRightFirst() =>
        AssertEveryTier<RightToLeftBinaryTree, int, RightToLeftBinaryChildren, RightToLeftBinarySlots>(
            new(Tree.Left, Tree.Right), Tree.Root, Label, Tree.PreOrderRightFirst, Tree.PostOrderRightFirst);

    private static int Label(int vertex) => vertex;
}
