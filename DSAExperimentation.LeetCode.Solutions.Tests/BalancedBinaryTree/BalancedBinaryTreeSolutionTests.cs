using DSAExperimentation.LeetCode.Solutions.BalancedBinaryTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.LeetCode.Solutions.Tests.BalancedBinaryTree;

// Harness only. The strategies live in BalancedBinaryTreeSolution - the
// height-or-unbalanced recursion, the top-down re-measuring check and the greatest
// difference gathered over the nodes - so this file
// pins each to LeetCode's published examples plus the trivial empty-tree and
// single-node cases. BinaryTreeNode<int> is internal, so the trees stay out of a
// public TheoryData/[Theory] signature and each case is a [Fact] of its own.
public sealed partial class BalancedBinaryTreeSolutionTests
{
    [Fact]
    public void IsBalancedByHeightRecursion_BalancedTree_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByHeightRecursion(
            new BinaryTreeNode<int>(3) { Left = new(9), Right = new(20) { Left = new(15), Right = new(7) } }));

    [Fact]
    public void IsBalancedByHeightRecursion_UnbalancedTree_ReturnsFalse() =>
        Assert.False(BalancedBinaryTreeSolution.IsBalancedByHeightRecursion(
            new BinaryTreeNode<int>(1) { Left = new(2) { Left = new(3) { Left = new(4) } } }));

    [Fact]
    public void IsBalancedByHeightRecursion_EmptyTree_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByHeightRecursion(null));

    [Fact]
    public void IsBalancedByHeightRecursion_SingleNode_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByHeightRecursion(new BinaryTreeNode<int>(1)));

    [Fact]
    public void IsBalancedByTopDownHeightCheck_BalancedTree_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByTopDownHeightCheck(
            new BinaryTreeNode<int>(3) { Left = new(9), Right = new(20) { Left = new(15), Right = new(7) } }));

    [Fact]
    public void IsBalancedByTopDownHeightCheck_UnbalancedTree_ReturnsFalse() =>
        Assert.False(BalancedBinaryTreeSolution.IsBalancedByTopDownHeightCheck(
            new BinaryTreeNode<int>(1) { Left = new(2) { Left = new(3) { Left = new(4) } } }));

    [Fact]
    public void IsBalancedByTopDownHeightCheck_EmptyTree_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByTopDownHeightCheck(null));

    [Fact]
    public void IsBalancedByTopDownHeightCheck_SingleNode_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByTopDownHeightCheck(new BinaryTreeNode<int>(1)));

    [Fact]
    public void IsBalancedByGreatestDifference_BalancedTree_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByGreatestDifference(
            new BinaryTreeNode<int>(3) { Left = new(9), Right = new(20) { Left = new(15), Right = new(7) } }));

    // The difference is at the root in the first and lower down in the second, on the side that has only one child.
    [Fact]
    public void IsBalancedByGreatestDifference_UnbalancedTree_ReturnsFalse()
    {
        Assert.False(BalancedBinaryTreeSolution.IsBalancedByGreatestDifference(
            new BinaryTreeNode<int>(1) { Left = new(2) { Left = new(3) { Left = new(4) } } }));
        Assert.False(BalancedBinaryTreeSolution.IsBalancedByGreatestDifference(
            new BinaryTreeNode<int>(1)
            {
                Left = new(2) { Left = new(3), Right = new(4) },
                Right = new(5) { Right = new(6) { Left = new(7) } },
            }));
    }

    [Fact]
    public void IsBalancedByGreatestDifference_EmptyTree_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByGreatestDifference(null));

    [Fact]
    public void IsBalancedByGreatestDifference_SingleNode_ReturnsTrue() =>
        Assert.True(BalancedBinaryTreeSolution.IsBalancedByGreatestDifference(new BinaryTreeNode<int>(1)));
}
