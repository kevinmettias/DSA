using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Folding.PathSums;

public sealed class DownwardPathSumAlgebraTests
{
    private const int Vertices = 6;

    // One fold and three semirings, against the ways down listed one by one.
    [Fact]
    public void DownwardPathSum_IsTheSumOverTheWaysDown()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            int[] sums = [.. SmallBinaryTrees.WaysDown(root).Select(path => path.Sum(node => node.Value))];

            Assert.Equal(sums.Max(), Fold<MaxPlus<int>, NodeValue>(root, default));
            Assert.Equal(sums.Min(), Fold<MinPlus<int>, NodeValue>(root, default));
            Assert.Equal(
                SmallBinaryTrees.WaysDown(root).Sum(path => path.Aggregate(1, (product, node) => product * node.Value)),
                Fold<PlusTimes<int>, NodeValue>(root, default));
        }
    }

    [Fact]
    public void DownwardPathSum_WithEqualWeights_IsTheSizeAndTheHeight()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            Assert.Equal(
                TreeMetrics.Size<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>(root),
                Fold<PlusTimes<int>, EqualWeight<BinaryTreeNode<int>, int>>(root, new(1)));
            Assert.Equal(
                TreeMetrics.Height<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>>(root),
                Fold<MaxPlus<int>, EqualWeight<BinaryTreeNode<int>, int>>(root, new(1)));
        }
    }

    private static int Fold<TSemiring, TWeight>(BinaryTreeNode<int> root, TWeight weight)
        where TSemiring : struct, ISemiringOperations<int>
        where TWeight : struct, IVertexWeight<BinaryTreeNode<int>, int> =>
        TreeFold.Fold<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, DownwardPathSumAlgebra<BinaryTreeNode<int>, TSemiring, int, TWeight>, int>(
            root, new(weight));
}
