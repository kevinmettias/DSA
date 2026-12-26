using DSAExperimentation.Transitions.Machines.Reductions;

namespace DSAExperimentation.Tests.Transitions.Machines.Reductions;

// FPT vertex cover and descriptive 3-colouring.
public sealed class ComplexityBridgesTests
{
    [Fact]
    public void FptVertexCover_BranchesOnTheParameter()
    {
        (int First, int Second)[] triangle = [(0, 1), (1, 2), (0, 2)];

        Assert.True(FptVertexCover.HasCover(triangle, 2));
        Assert.False(FptVertexCover.HasCover(triangle, 1));
    }

    [Fact]
    public void DescriptiveThreeColouring_IsTheFaginWitness()
    {
        bool[][] triangle = [[false, true, true], [true, false, true], [true, true, false]];
        bool[][] clique4 =
        [
            [false, true, true, true],
            [true, false, true, true],
            [true, true, false, true],
            [true, true, true, false],
        ];

        Assert.True(DescriptiveColouring.IsThreeColorable(triangle));
        Assert.False(DescriptiveColouring.IsThreeColorable(clique4));
    }

    // A loop joins a vertex to itself, so no colour fits it, and an edge counts whichever triangle it is written in.
    [Fact]
    public void DescriptiveThreeColouring_ReadsLoopsAndBothTriangles()
    {
        bool[][] upperClique =
        [
            [false, true, true, true],
            [false, false, true, true],
            [false, false, false, true],
            [false, false, false, false],
        ];

        Assert.False(DescriptiveColouring.IsThreeColorable([[true]]));
        Assert.False(DescriptiveColouring.IsThreeColorable(upperClique));
    }
}
