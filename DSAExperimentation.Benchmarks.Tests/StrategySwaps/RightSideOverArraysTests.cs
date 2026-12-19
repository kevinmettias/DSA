using DSAExperimentation.Experiments.Families.Trees;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The problem-minimal right side view over a tree with a lone left child and a lone right child, and over a
// single vertex.
public sealed partial class RightSideOverArraysTests
{
    private const int Root = 4;

    // Vertex 4 holds 2 and 6; 2 holds 0 on the left, 0 holds 1 on the right, 6 holds 5 on the left and 5 holds 3
    // on the right.
    private static readonly int[] Left = [-1, -1, 0, -1, 2, -1, 5];
    private static readonly int[] Right = [1, -1, -1, -1, 6, 3, -1];

    private static readonly int[] RightSide = [4, 6, 5, 3];

    [Fact]
    public void Of_ATreeWithLoneChildren_IsTheFirstVertexOfEachLevelReadRightToLeft() =>
        Assert.Equal(RightSide, RightSideOverArrays.Of(Left, Right, Root));

    [Fact]
    public void Of_ASingleVertex_IsThatVertex() => Assert.Equal([0], RightSideOverArrays.Of([-1], [-1], 0));
}
