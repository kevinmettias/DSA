using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;
using Dedicated = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.SlotTreeSuccessors<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeNode<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeSlots<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeSlotsSource<int>>;
using DedicatedChildren = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.ChildSlotsChildren<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeNode<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeSlots<int>>;
using FormChildren = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.ChildSlotsChildren<
    int, DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.BinaryTreeFormSlots<int>>;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The tier-compatibility matrix of ARCHITECTURE §13.7 (P3.2): one row per derivation of a search-tree
// form and one column per algorithm tier, each compatible cell answering exactly what the dedicated
// tree - all four tiers through SlotTreeSuccessors and BinaryTreeSlots - answers. The graph tier is a
// guarded depth-first reduce (pre-order), the DAG tier DagFold (value sum and height), the tree tier
// an unguarded depth-first reduce (post-order) and the binary tier the in-order slot reduce. A cell a
// witness does not declare is absent because it does not compile: the tier gate is the constraint.
public sealed partial class BinaryTreeTierMatrixTests
{
    private readonly BinaryTreeForm<int> _form = SearchTreeForms.SearchTree();

    [Fact]
    public void GraphWitness_GraphTier_AnswersAsTheDedicatedTree() =>
        Assert.Equal(DedicatedGraphAnswer(), GraphAnswer<BinaryTreeFormSuccessors<int>, int, FormChildren>(
            new BinaryTreeFormSuccessors<int>(_form), _form.Root, _form.ValueAt));

    [Fact]
    public void DagWitness_GraphAndDagTiers_AnswerAsTheDedicatedTree()
    {
        var dag = new BinaryTreeFormDagSuccessors<int>(_form);

        Assert.Equal(DedicatedGraphAnswer(), GraphAnswer<BinaryTreeFormDagSuccessors<int>, int, FormChildren>(dag, _form.Root, _form.ValueAt));
        Assert.Equal(DedicatedDagAnswer(), DagAnswer<BinaryTreeFormDagSuccessors<int>, int, FormChildren>(dag, _form.Root, _form.ValueAt));
    }

    [Fact]
    public void TreeWitness_GraphDagAndTreeTiers_AnswerAsTheDedicatedTree()
    {
        var tree = new BinaryTreeFormTreeSuccessors<int>(_form);

        Assert.Equal(DedicatedGraphAnswer(), GraphAnswer<BinaryTreeFormTreeSuccessors<int>, int, FormChildren>(tree, _form.Root, _form.ValueAt));
        Assert.Equal(DedicatedDagAnswer(), DagAnswer<BinaryTreeFormTreeSuccessors<int>, int, FormChildren>(tree, _form.Root, _form.ValueAt));
        Assert.Equal(DedicatedTreeAnswer(), TreeAnswer<BinaryTreeFormTreeSuccessors<int>, int, FormChildren>(tree, _form.Root, _form.ValueAt));
    }

    [Fact]
    public void FormSlots_BinaryTier_AnswersAsTheDedicatedTree() =>
        Assert.Equal(
            DedicatedBinaryAnswer(),
            Reduce.Binary<
                BinaryTreeFormSlotsSource<int>, int, BinaryTreeFormSlots<int>, InOrderSlotReduceOrder<int, BinaryTreeFormSlots<int>>,
                EnteredListReduceAlgebra<int>, List<int>>(new BinaryTreeFormSlotsSource<int>(_form), _form.Root, []).Select(_form.ValueAt));

    // The reference answers each tier gives on the dedicated tree, built from the same form.
    [Fact]
    public void DedicatedTree_EveryTier_AnswersTheSearchTreesKnownValues()
    {
        Assert.Equal([50, 30, 20, 10, 40, 70, 80], DedicatedGraphAnswer());
        Assert.Equal(new SubtreeSummary(300, 3), DedicatedDagAnswer());
        Assert.Equal([10, 20, 40, 30, 80, 70, 50], DedicatedTreeAnswer());
        Assert.Equal(SearchTreeForms.SearchTreeInOrder, DedicatedBinaryAnswer());
    }

    private int[] DedicatedGraphAnswer() =>
        GraphAnswer<Dedicated, BinaryTreeNode<int>, DedicatedChildren>(default, _form.ToBinaryTreeNode(), node => node.Value);

    private SubtreeSummary DedicatedDagAnswer() =>
        DagAnswer<Dedicated, BinaryTreeNode<int>, DedicatedChildren>(default, _form.ToBinaryTreeNode(), node => node.Value);

    private int[] DedicatedTreeAnswer() =>
        TreeAnswer<Dedicated, BinaryTreeNode<int>, DedicatedChildren>(default, _form.ToBinaryTreeNode(), node => node.Value);

    private int[] DedicatedBinaryAnswer() =>
        [.. Reduce.Binary<
            BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>,
            InOrderSlotReduceOrder<BinaryTreeNode<int>, BinaryTreeSlots<int>>,
            EnteredListReduceAlgebra<BinaryTreeNode<int>>, List<BinaryTreeNode<int>>>(default, _form.ToBinaryTreeNode(), [])
            .Select(node => node.Value)];

    private static int[] GraphAnswer<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root, Func<TVertex, int> value)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex> =>
        [.. Reduce.Graph<TSuccessors, TVertex, TChildren, DepthFirstReduceOrder<TVertex>, EnteredListReduceAlgebra<TVertex>, List<TVertex>, HashVertexSet<TVertex>>(
            successors, root, [], new HashVertexSet<TVertex>()).Select(value)];

    private static SubtreeSummary DagAnswer<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root, Func<TVertex, int> value)
        where TSuccessors : struct, IDagSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex> =>
        DagFold.Fold<TSuccessors, TVertex, TChildren, SumAndHeightFold<TVertex>, SubtreeSummary>(
            successors, root, new SumAndHeightFold<TVertex>(value));

    private static int[] TreeAnswer<TSuccessors, TVertex, TChildren>(TSuccessors successors, TVertex root, Func<TVertex, int> value)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex> =>
        [.. Reduce.Tree<TSuccessors, TVertex, TChildren, DepthFirstReduceOrder<TVertex>, ExitedListReduceAlgebra<TVertex>, List<TVertex>>(
            successors, root, []).Select(value)];

    // A subtree's value sum and its height in edges.
    private readonly record struct SubtreeSummary(int Sum, int Height);

    // Combines each node's value with its children's summaries, bottom-up.
    private readonly struct SumAndHeightFold<TVertex>(Func<TVertex, int> value) : IFoldAlgebra<TVertex, SubtreeSummary>
    {
        public SubtreeSummary Empty => new(0, -1);

        public SubtreeSummary Combine(TVertex node, ReadOnlySpan<SubtreeSummary> children)
        {
            var sum = value(node);
            var height = 0;

            foreach (var child in children)
            {
                sum += child.Sum;
                height = Math.Max(height, child.Height + 1);
            }

            return new(sum, height);
        }
    }
}
