using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// O8: the fold strategies take value vertices. One tree is held twice - as the RootedTreeNode objects
// ParentArrayTree.Build makes, and as the parent array's own integer vertices under ParentArraySuccessors,
// which lists a vertex's children in the same increasing id order - and each strategy must fold both to the
// same height and size and combine their vertices in the same order. The two strategies' orders differ from
// each other (recursion combines in post-order, the iterative strategy in reverse breadth-first order), so
// order is compared within a strategy, across the two kinds of vertex.
public sealed class ValueVertexFoldTests
{
    private const int TreeCount = 40;
    private const int MaxVertices = 60;
    private const int Seed = 2026;

    [Fact]
    public void Recursive_FoldsAValueVertexTreeAsItsReferenceNodes() =>
        AssertSameFolds<RecursiveFoldEvaluation<RootedTreeNode>, RecursiveFoldEvaluation<int>>();

    [Fact]
    public void Iterative_FoldsAValueVertexTreeAsItsReferenceNodes() =>
        AssertSameFolds<IterativeFoldEvaluation<RootedTreeNode>, IterativeFoldEvaluation<int>>();

    private static void AssertSameFolds<TReferenceStrategy, TValueStrategy>()
        where TReferenceStrategy : struct, IFoldEvaluationStrategy<RootedTreeNode>
        where TValueStrategy : struct, IFoldEvaluationStrategy<int>
    {
        var random = new Random(Seed);

        for (var tree = 0; tree < TreeCount; tree++)
        {
            var parent = RandomParentArray(random, random.Next(1, MaxVertices + 1));
            var root = Array.IndexOf(parent, -1);
            var node = ParentArrayTree.Build(parent)[root];
            var successors = new ParentArraySuccessors(parent);

            Assert.Equal(
                TreeFold.Fold<RootedTreeNode, RootedTreeTopology, ListChildren<RootedTreeNode>, TReferenceStrategy, HeightAlgebra<RootedTreeNode>, int>(node),
                TreeFold.Fold<ParentArraySuccessors, int, OffsetChildren, TValueStrategy, HeightAlgebra<int>, int>(successors, root, default));
            Assert.Equal(
                TreeFold.Fold<RootedTreeNode, RootedTreeTopology, ListChildren<RootedTreeNode>, TReferenceStrategy, SizeAlgebra<RootedTreeNode>, int>(node),
                TreeFold.Fold<ParentArraySuccessors, int, OffsetChildren, TValueStrategy, SizeAlgebra<int>, int>(successors, root, default));
            Assert.Equal(parent.Length, TreeFold.Fold<ParentArraySuccessors, int, OffsetChildren, TValueStrategy, SizeAlgebra<int>, int>(successors, root, default));

            var referenceOrder = new List<int>();
            var valueOrder = new List<int>();

            TreeFold.Fold<RootedTreeNode, RootedTreeTopology, ListChildren<RootedTreeNode>, TReferenceStrategy, RecordingNodeIds, int>(
                node, new RecordingNodeIds(referenceOrder));
            TreeFold.Fold<ParentArraySuccessors, int, OffsetChildren, TValueStrategy, RecordingVertices, int>(
                successors, root, new RecordingVertices(valueOrder));

            Assert.Equal(referenceOrder, valueOrder);
        }
    }

    // A random rooted tree over 0..count-1 with a random root: every other vertex hangs under a vertex
    // placed before it in a shuffled order, so the parent links reach the root and close no cycle.
    private static int[] RandomParentArray(Random random, int count)
    {
        var order = Enumerable.Range(0, count).OrderBy(_ => random.Next()).ToArray();
        var parent = new int[count];
        parent[order[0]] = -1;

        for (var i = 1; i < count; i++)
        {
            parent[order[i]] = order[random.Next(i)];
        }

        return parent;
    }

    private readonly struct RecordingNodeIds(List<int> combined) : IFoldAlgebra<RootedTreeNode, int>
    {
        public int Empty => 0;

        public int Combine(RootedTreeNode node, ReadOnlySpan<int> children)
        {
            combined.Add(node.Id);
            return 0;
        }
    }

    private readonly struct RecordingVertices(List<int> combined) : IFoldAlgebra<int, int>
    {
        public int Empty => 0;

        public int Combine(int node, ReadOnlySpan<int> children)
        {
            combined.Add(node);
            return 0;
        }
    }
}
