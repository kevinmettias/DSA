using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using static DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.DerivationMatrixTiers;
using Forms = DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.LoneChildBinaryTreeForms;
using Tree = DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.LoneChildBinaryTree;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The representation-by-algorithm matrix of one binary tree in its natural, left-before-right order (program S;
// ARCHITECTURE 21.10, beside section 13.7's tier matrix over one form's witnesses). How general the representation
// is and how general the algorithm is are separate choices, so there is one row per representation - a positional
// graph (graph-derived), a positional DAG (DAG-derived), a binary bounded tree (tree-derived), and the arena form
// and linked nodes through SlotTreeAsBinaryTree (binary-derived) - and one column per algorithm tier
// (DerivationMatrixTiers). Every cell a row's witness declares answers the tree's known value; a cell it does not
// declare is absent because it does not compile - the graph-derived row reaches one column, the DAG-derived two,
// the tree-derived three, and the binary-derived rows all four. RightToLeftBinaryTreeDerivationMatrixTests holds
// the right-to-left arms.
public sealed partial class BinaryTreeDerivationMatrixTests
{
    [Fact]
    public void GraphDerived_GraphTier_AnswersInPositionOrder() =>
        Assert.Equal(
            Tree.PreOrderLeftFirst,
            PreOrder<PositionalGraphSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, int, PositionalChildren>(
                new(Forms.Graph()), Tree.Root, Label));

    [Fact]
    public void DagDerived_GraphAndDagTiers_AnswerInPositionOrder()
    {
        var dag = new PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>(Forms.Dag());

        Assert.Equal(Tree.PreOrderLeftFirst, PreOrder<PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, int, PositionalChildren>(dag, Tree.Root, Label));
        Assert.Equal(Tree.HeightAndSize, HeightAndSize<PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, int, PositionalChildren>(dag, Tree.Root));
    }

    [Fact]
    public void TreeDerived_GraphDagAndTreeTiers_AnswerInPositionOrder()
    {
        var tree = new BoundedTreeSuccessors<BinaryArity, NaturalChildOrder<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>(Forms.Bounded());

        Assert.Equal(Tree.PreOrderLeftFirst, PreOrder<BoundedTreeSuccessors<BinaryArity, NaturalChildOrder<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>, int, BoundedTreeChildren<BinaryArity>>(tree, Tree.Root, Label));
        Assert.Equal(Tree.HeightAndSize, HeightAndSize<BoundedTreeSuccessors<BinaryArity, NaturalChildOrder<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>, int, BoundedTreeChildren<BinaryArity>>(tree, Tree.Root));
        Assert.Equal(Tree.PostOrderLeftFirst, PostOrder<BoundedTreeSuccessors<BinaryArity, NaturalChildOrder<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>, int, BoundedTreeChildren<BinaryArity>>(tree, Tree.Root, Label));
    }

    [Fact]
    public void BinaryDerivedOverTheForm_EveryTier_AnswersInSlotOrder() =>
        AssertEveryTier<SlotTreeAsBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>, int, ChildSlotsChildren<int, BinaryTreeFormSlots<int>>, BinaryTreeFormSlots<int>>(
            new(new(Forms.Form())), Tree.Root, Label, Tree.PreOrderLeftFirst, Tree.PostOrderLeftFirst);

    [Fact]
    public void BinaryDerivedOverLinkedNodes_EveryTier_AnswersInSlotOrder() =>
        AssertEveryTier<SlotTreeAsBinaryTree<BinaryTreeNode<int>, BinaryTreeSlots<int>, BinaryTreeSlotsSource<int>>, BinaryTreeNode<int>, ChildSlotsChildren<BinaryTreeNode<int>, BinaryTreeSlots<int>>, BinaryTreeSlots<int>>(
            default, Forms.LinkedRoot(), node => node.Value, Tree.PreOrderLeftFirst, Tree.PostOrderLeftFirst);

    private static int Label(int vertex) => vertex;
}
