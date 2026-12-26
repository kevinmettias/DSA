using DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;

namespace DSAExperimentation.LeetCode.Solutions.Tests.BinaryTreeMaximumPathSum;

// Harness only. The gain recursion is BinaryTreeMaximumPathSumSolution's - this
// file pins it to LeetCode's published examples, given in LeetCode's own
// level-order-with-null array shape (BinaryTreeNode<int> is internal, so it
// cannot appear in a public TheoryData signature; LeetCodeWireFormat.ToBinaryTree reconstructs it).
public sealed partial class BinaryTreeMaximumPathSumSolutionTests
{
    public static TheoryData<int?[], int> Examples =>
        new()
        {
            { [1, 2, 3], 6 },
            { [-10, 9, 20, null, null, 15, 7], 42 },
            { [-3], -3 },
        };

    [Theory]
    [MemberData(nameof(Examples))]
    public void MaxPathSumByGainRecursion_LeetCodeExamples_ReturnsBestPathSum(int?[] values, int expected) =>
        Assert.Equal(expected, BinaryTreeMaximumPathSumSolution.MaxPathSumByGainRecursion(LeetCodeWireFormat.ToBinaryTree(values)));

    [Theory]
    [MemberData(nameof(Examples))]
    public void MaxPathSumByProductFold_LeetCodeExamples_ReturnsBestPathSum(int?[] values, int expected) =>
        Assert.Equal(expected, BinaryTreeMaximumPathSumSolution.MaxPathSumByProductFold(LeetCodeWireFormat.ToBinaryTree(values)));

    [Theory]
    [MemberData(nameof(Examples))]
    public void MaxPathSumByWrittenOutPathSum_LeetCodeExamples_ReturnsBestPathSum(int?[] values, int expected) =>
        Assert.Equal(expected, BinaryTreeMaximumPathSumSolution.MaxPathSumByWrittenOutPathSum(LeetCodeWireFormat.ToBinaryTree(values)));

    [Theory]
    [MemberData(nameof(Examples))]
    public void MaxPathSumByPathsKeptAside_LeetCodeExamples_ReturnsBestPathSum(int?[] values, int expected) =>
        Assert.Equal(expected, BinaryTreeMaximumPathSumSolution.MaxPathSumByPathsKeptAside(LeetCodeWireFormat.ToBinaryTree(values)));
}
