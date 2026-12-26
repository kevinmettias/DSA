using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Folding.PathSums;

public sealed class LeafPathSumAlgebraTests
{
    private const int Vertices = 6;

    [Fact]
    public void LeafPathSum_IsTheSumOverTheWaysToALeaf()
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            var ways = SmallBinaryTrees.WaysDown(root).Where(path => SmallBinaryTrees.IsLeaf(path[^1])).ToArray();

            Assert.Equal(ways.Length, Fold<PlusTimes<int>, EqualWeight<BinaryTreeNode<int>, int>>(root, new(1)));
            Assert.Equal(ways.Min(path => path.Count), Fold<MinPlus<int>, EqualWeight<BinaryTreeNode<int>, int>>(root, new(1)));
            Assert.Equal(ways.Max(path => path.Sum(node => node.Value)), Fold<MaxPlus<int>, NodeValue>(root, default));
        }
    }

    private static int Fold<TSemiring, TWeight>(BinaryTreeNode<int> root, TWeight weight)
        where TSemiring : struct, ISemiringOperations<int>
        where TWeight : struct, IVertexWeight<BinaryTreeNode<int>, int> =>
        TreeFold.Fold<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, LeafPathSumAlgebra<BinaryTreeNode<int>, TSemiring, int, TWeight>, int>(
            root, new(weight));
}
