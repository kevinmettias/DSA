using DSAExperimentation.Relations.Graphs.Layout;
using DSAExperimentation.Relations.Spaces.Packings;

namespace DSAExperimentation.Tests.Relations.Spaces.Packings;

// Force-directed placement and sequence-pair floorplan dimensions.
public sealed class PlacementAndSequencePairTests
{
    [Fact]
    public void ForceDirectedPlacement_PullsConnectedVerticesTogether()
    {
        double[][] positions = [[0.0, 0.0], [10.0, 0.0]];
        var relaxed = ForceDirectedPlacement.Layout(positions, [(0, 1, 1.0)], iterations: 30);

        var distance = Math.Sqrt(
            Math.Pow(relaxed[1][0] - relaxed[0][0], 2.0)
            + Math.Pow(relaxed[1][1] - relaxed[0][1], 2.0));
        Assert.True(distance < 10.0);
    }

    [Fact]
    public void SequencePair_PlacesBlocksByTheTwoOrderings()
    {
        double[] widths = [2.0, 3.0];
        double[] heights = [4.0, 5.0];

        var sideBySide = SequencePair.Dimensions(widths, heights, [0, 1], [0, 1]);
        var stacked = SequencePair.Dimensions(widths, heights, [0, 1], [1, 0]);

        Assert.Equal(5.0, sideBySide.Width, 12);
        Assert.Equal(5.0, sideBySide.Height, 12);
        Assert.Equal(3.0, stacked.Width, 12);
        Assert.Equal(9.0, stacked.Height, 12);
    }
}
