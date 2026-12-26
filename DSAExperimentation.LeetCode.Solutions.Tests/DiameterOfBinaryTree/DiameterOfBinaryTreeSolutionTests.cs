using DSAExperimentation.LeetCode.Solutions.DiameterOfBinaryTree;

namespace DSAExperimentation.LeetCode.Solutions.Tests.DiameterOfBinaryTree;

// LeetCode 543. Diameter of Binary Tree. See DiameterOfBinaryTreeSolution for the
// two strategies: a naive recompute-height-per-node baseline, and this repo's own
// TreeMetrics.Diameter fold. Examples are stated as LeetCode's own level-order
// arrays - BinaryTreeNode<int> is internal, so it cannot appear in a public
// TheoryData member; LeetCodeWireFormat.ToBinaryTree reconstructs it inside each test method instead.
public sealed partial class DiameterOfBinaryTreeSolutionTests
{
    public static TheoryData<int?[], int> Examples()
    {
        var examples = new TheoryData<int?[], int>
        {
            { [1, 2, 3, 4, 5], 3 },
            { [1, 2], 1 },
            { [1], 0 },
        };

        return examples;
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void DiameterByRecomputedHeightPerNode_ReturnsLongestPathEdgeCount(int?[] levelOrder, int expected)
    {
        var root = LeetCodeWireFormat.ToBinaryTree(levelOrder);
        Assert.NotNull(root);

        Assert.Equal(expected, DiameterOfBinaryTreeSolution.DiameterByRecomputedHeightPerNode(root));
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void DiameterByTreeMetricsFold_ReturnsLongestPathEdgeCount(int?[] levelOrder, int expected)
    {
        var root = LeetCodeWireFormat.ToBinaryTree(levelOrder);
        Assert.NotNull(root);

        Assert.Equal(expected, DiameterOfBinaryTreeSolution.DiameterByTreeMetricsFold(root));
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void DiameterByPathSum_ReturnsLongestPathEdgeCount(int?[] levelOrder, int expected) =>
        Assert.Equal(expected, DiameterOfBinaryTreeSolution.DiameterByPathSum(LeetCodeWireFormat.ToBinaryTree(levelOrder)!));

    [Theory]
    [MemberData(nameof(Examples))]
    public void DiameterByWrittenOutPathSum_ReturnsLongestPathEdgeCount(int?[] levelOrder, int expected) =>
        Assert.Equal(expected, DiameterOfBinaryTreeSolution.DiameterByWrittenOutPathSum(LeetCodeWireFormat.ToBinaryTree(levelOrder)!));

    [Theory]
    [MemberData(nameof(Examples))]
    public void DiameterByHeightsKeptAside_ReturnsLongestPathEdgeCount(int?[] levelOrder, int expected) =>
        Assert.Equal(expected, DiameterOfBinaryTreeSolution.DiameterByHeightsKeptAside(LeetCodeWireFormat.ToBinaryTree(levelOrder)!));
}
