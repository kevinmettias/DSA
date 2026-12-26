using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

// The sums that are written out for two places, against the general fold with the same algebra, over every binary tree with
// up to six vertices and in semirings that keep different laws. The general sums are held to a list of the paths elsewhere.
public sealed class BinaryPathSumTests
{
    private const int Vertices = 6;

    [Fact]
    public void WrittenOutSums_InAnySemiring_AreTheGeneralOnes()
    {
        AssertSame<PlusTimes<int>, int, NodeValue>(default);
        AssertSame<MaxPlus<int>, int, NodeValue>(default);
        AssertSame<MinPlus<int>, int, NodeValue>(default);
        AssertSame<MaxMin<int>, int, NodeValue>(default);
        AssertSame<BooleanSemiring, bool, IsPositive>(default);
        AssertSame<PlusTimes<int>, int, EqualWeight<BinaryTreeNode<int>, int>>(new(1));
    }

    private static void AssertSame<TSemiring, TValue, TWeight>(TWeight weight)
        where TSemiring : struct, IRoundedSemiring<TValue>
        where TWeight : struct, IVertexWeight<BinaryTreeNode<int>, TValue>
    {
        foreach (var root in SmallBinaryTrees.UpTo(Vertices))
        {
            Assert.Equal(
                General<DownwardPathSumAlgebra<BinaryTreeNode<int>, TSemiring, TValue, TWeight>, TValue>(root, new(weight)),
                BinaryPathSum.Downward<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, TSemiring, TValue, TWeight>(default, root, weight));
            Assert.Equal(
                General<LeafPathSumAlgebra<BinaryTreeNode<int>, TSemiring, TValue, TWeight>, TValue>(root, new(weight)),
                BinaryPathSum.ToLeaves<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, TSemiring, TValue, TWeight>(default, root, weight));
            Assert.Equal(
                General<PathSumAlgebra<BinaryTreeNode<int>, TSemiring, TValue, TWeight>, PathSums<TValue>>(root, new(weight)),
                BinaryPathSum.Anywhere<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, TSemiring, TValue, TWeight>(default, root, weight));
        }
    }

    private static TResult General<TAlgebra, TResult>(BinaryTreeNode<int> root, TAlgebra algebra)
        where TAlgebra : struct, IFoldAlgebra<BinaryTreeNode<int>, TResult> =>
        TreeFold.Fold<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, TAlgebra, TResult>(root, algebra);

    private readonly struct IsPositive : IVertexWeight<BinaryTreeNode<int>, bool>
    {
        public bool Of(BinaryTreeNode<int> vertex) => vertex.Value > 0;
    }
}
