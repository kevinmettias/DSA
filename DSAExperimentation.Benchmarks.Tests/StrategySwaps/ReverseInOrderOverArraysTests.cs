using DSAExperimentation.Experiments.Families.Trees;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The problem-minimal reverse in-order over a tree with a lone left child and a lone right child.
public sealed partial class ReverseInOrderOverArraysTests
{
    private const int Root = 4;

    // Vertex 4 holds 2 and 6; 2 holds 0 on the left, 0 holds 1 on the right, 6 holds 5 on the left and 5 holds 3
    // on the right.
    private static readonly int[] Left = [-1, -1, 0, -1, 2, -1, 5];
    private static readonly int[] Right = [1, -1, -1, -1, 6, 3, -1];

    private static readonly int[] ReverseInOrder = [6, 3, 5, 4, 2, 1, 0];

    [Fact]
    public void Of_ATreeWithLoneChildren_IsRightSubtreeVertexLeftSubtree() =>
        Assert.Equal(ReverseInOrder, ReverseInOrderOverArrays.Of(Left, Right, Root));
}
