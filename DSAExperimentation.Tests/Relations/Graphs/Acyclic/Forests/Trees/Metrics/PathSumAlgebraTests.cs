using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

// The sum over the paths of a tree, held to a list of the paths, over every binary tree with up to six vertices.
public sealed class PathSumAlgebraTests
{
    private const int Vertices = 6;

    [Fact]
    public void PathSum_InMaximumAndPlus_IsTheBestPathOfAll()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            var sums = Fold<MaxPlus<int>, NodeValue>(root, default);

            Assert.Equal(SmallBinaryTrees.PathsOf(root).Max(path => path.Sum(node => node.Value)), sums.Anywhere);
            Assert.Equal(SmallBinaryTrees.WaysDown(root).Max(path => path.Sum(node => node.Value)), sums.Downward);
        }
    }

    [Fact]
    public void PathSum_InPlusAndTimes_AddsUpEveryPathOnce()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            var sums = Fold<PlusTimes<int>, NodeValue>(root, default);

            Assert.Equal(SmallBinaryTrees.PathsOf(root).Sum(path => path.Aggregate(1, (product, node) => product * node.Value)), sums.Anywhere);
        }
    }

    // Two vertices of a tree have one path between them, and one vertex is a path too.
    [Fact]
    public void PathSum_CountingPaths_GivesOneForEveryPair()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            var size = SmallBinaryTrees.WaysDown(root).Count();

            Assert.Equal(new(size, size * (size + 1) / 2), Fold<PlusTimes<int>, EqualWeight<BinaryTreeNode<int>, int>>(root, new(1)));
        }
    }

    // The library's own diameter counts edges and keeps the two tallest children; this one joins each arm to those before it.
    [Fact]
    public void PathSum_WithAStepAsWeight_IsTheHeightAndOneMoreThanTheDiameter()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            var sums = Fold<MaxPlus<int>, EqualWeight<BinaryTreeNode<int>, int>>(root, new(1));

            Assert.Equal(TreeMetrics.Height<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>(root), sums.Downward);
            Assert.Equal(TreeMetrics.Diameter<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>(root), sums.Anywhere - 1);
        }
    }

    private static PathSums<int> Fold<TSemiring, TWeight>(BinaryTreeNode<int> root, TWeight weight)
        where TSemiring : struct, ISemiringOperations<int>
        where TWeight : struct, IVertexWeight<BinaryTreeNode<int>, int> =>
        TreeFold.Fold<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, PathSumAlgebra<BinaryTreeNode<int>, TSemiring, int, TWeight>, PathSums<int>>(
            root, new(weight));
}
