using DSAExperimentation.Algorithms.Graphs.Dags.Folding;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Metrics;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Reducing;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using Tree = DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.LoneChildBinaryTree;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The representation-by-algorithm matrix of one binary tree (program S; ARCHITECTURE 21.10, beside section 13.7's
// tier matrix over one form's witnesses). How general the representation is and how general the algorithm is
// are separate choices, so there is one row per representation the tree is derived from - a positional graph
// (graph-derived), a positional DAG (DAG-derived) and a binary bounded tree (tree-derived), each under its natural
// order, and the four right-to-left binary tree arms built on them and the dedicated tree - and one column per
// algorithm tier: a guarded depth-first reduce (graph), DagFold's height and size (DAG), an unguarded depth-first
// reduce (tree) and the in-order slot reduce (binary). Every cell a row's witness declares answers the tree's
// known value in that row's child order; a cell it does not declare is absent because it does not compile - the
// graph-derived row reaches only the graph column, the DAG-derived two, the tree-derived three, and only the rows
// that state the binary contract reach the fourth.
public sealed partial class BinaryTreeDerivationMatrixTests
{
    [Fact]
    public void GraphDerived_GraphTier_AnswersInPositionOrder() =>
        Assert.Equal(
            Tree.PreOrderLeftFirst,
            GraphAnswer<PositionalGraphSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, PositionalChildren>(new(Graph())));

    [Fact]
    public void DagDerived_GraphAndDagTiers_AnswerInPositionOrder()
    {
        var dag = new PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>(new PositionalDag(Graph()));

        Assert.Equal(Tree.PreOrderLeftFirst, GraphAnswer<PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, PositionalChildren>(dag));
        Assert.Equal(Tree.HeightAndSize, DagAnswer<PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, PositionalChildren>(dag));
    }

    [Fact]
    public void TreeDerived_GraphDagAndTreeTiers_AnswerInPositionOrder()
    {
        var tree = new BoundedTreeSuccessors<BinaryArity, NaturalChildOrder<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>(Bounded());

        Assert.Equal(Tree.PreOrderLeftFirst, GraphAnswer<BoundedTreeSuccessors<BinaryArity, NaturalChildOrder<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>(tree));
        Assert.Equal(Tree.HeightAndSize, DagAnswer<BoundedTreeSuccessors<BinaryArity, NaturalChildOrder<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>(tree));
        Assert.Equal(Tree.PostOrderLeftFirst, TreeAnswer<BoundedTreeSuccessors<BinaryArity, NaturalChildOrder<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>, BoundedTreeChildren<BinaryArity>>(tree));
    }

    [Fact]
    public void GraphDerivedBinaryTree_EveryTier_AnswersRightFirst() =>
        AssertEveryTierRightFirst<PositionalGraphAsRightToLeftBinaryTree, ReversedChildren<int, PositionalChildren>, PositionalSlots>(new(Graph()));

    [Fact]
    public void DagDerivedBinaryTree_EveryTier_AnswersRightFirst() =>
        AssertEveryTierRightFirst<PositionalDagAsRightToLeftBinaryTree, ReversedChildren<int, PositionalChildren>, PositionalSlots>(new(new PositionalDag(Graph())));

    [Fact]
    public void TreeDerivedBinaryTree_EveryTier_AnswersRightFirst() =>
        AssertEveryTierRightFirst<BoundedTreeAsRightToLeftBinaryTree, ReversedChildren<int, BoundedTreeChildren<BinaryArity>>, BoundedTreeSlots>(new(Bounded()));

    [Fact]
    public void DedicatedBinaryTree_EveryTier_AnswersRightFirst() =>
        AssertEveryTierRightFirst<RightToLeftBinaryTree, RightToLeftBinaryChildren, RightToLeftBinarySlots>(new(Tree.Left, Tree.Right));

    private static PositionalGraph Graph() => new(Tree.Left.Length, RightToLeftBinaryTreeContracts.EdgesOf(Tree.Left, Tree.Right));

    private static BoundedTree<BinaryArity> Bounded() => new(RightToLeftBinaryTreeContracts.Interleaved(Tree.Left, Tree.Right));

    // Every column, for a row that states the whole right-to-left binary tree contract.
    private static void AssertEveryTierRightFirst<TTree, TChildren, TSlots>(TTree tree)
        where TTree : struct, IRightToLeftBinaryTree<int, TChildren, TSlots>
        where TChildren : struct, IChildren<int>
        where TSlots : struct, IBinaryChildSlots<int>
    {
        Assert.Equal(Tree.PreOrderRightFirst, GraphAnswer<TTree, TChildren>(tree));
        Assert.Equal(Tree.HeightAndSize, DagAnswer<TTree, TChildren>(tree));
        Assert.Equal(Tree.PostOrderRightFirst, TreeAnswer<TTree, TChildren>(tree));
        Assert.Equal(Tree.InOrder, BinaryAnswer<TTree, TSlots>(tree));
    }

    private static int[] GraphAnswer<TSuccessors, TChildren>(TSuccessors successors)
        where TSuccessors : struct, ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int> =>
        [.. Reduce.Graph<TSuccessors, int, TChildren, DepthFirstReduceOrder<int>, EnteredListReduceAlgebra<int>, List<int>, HashVertexSet<int>>(
            successors, Tree.Root, [], new HashVertexSet<int>())];

    private static (int Height, int Size) DagAnswer<TSuccessors, TChildren>(TSuccessors successors)
        where TSuccessors : struct, IDagSuccessors<int, TChildren>
        where TChildren : struct, IChildren<int> =>
        DagFold.Fold<TSuccessors, int, TChildren, ZipFoldAlgebra<int, int, int, HeightAlgebra<int>, SizeAlgebra<int>>, (int, int)>(
            successors, Tree.Root, default);

    private static int[] TreeAnswer<TSuccessors, TChildren>(TSuccessors successors)
        where TSuccessors : struct, ITreeSuccessors<int, TChildren>
        where TChildren : struct, IChildren<int> =>
        [.. Reduce.Tree<TSuccessors, int, TChildren, DepthFirstReduceOrder<int>, ExitedListReduceAlgebra<int>, List<int>>(successors, Tree.Root, [])];

    private static int[] BinaryAnswer<TSource, TSlots>(TSource source)
        where TSource : struct, IBinaryChildSlotsSource<int, TSlots>
        where TSlots : struct, IBinaryChildSlots<int> =>
        [.. Reduce.Binary<TSource, int, TSlots, InOrderSlotReduceOrder<int, TSlots>, EnteredListReduceAlgebra<int>, List<int>>(source, Tree.Root, [])];
}
