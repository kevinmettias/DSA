using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.Layout;

namespace DSAExperimentation.Tests.Relations.Spaces;

// Configuration-space motion planning and Laplacian smoothing.
public sealed class GeometryAlgorithmTests
{
    [Fact]
    public void MotionPlanning_FindsAPathAroundAWallAndInflatesObstacles()
    {
        var obstacles = new bool[5, 5];
        for (var row = 0; row < 4; row++)
        {
            obstacles[row, 2] = true;
        }

        var path = MotionPlanning.FindPath(obstacles, (0, 0), (0, 4));

        Assert.NotNull(path);
        Assert.Equal((0, 0), path[0]);
        Assert.Equal((0, 4), path[^1]);
        Assert.Equal(13, path.Count);
        Assert.All(path, cell => Assert.False(obstacles[cell.Row, cell.Column]));

        var inflated = MotionPlanning.InflateObstacles(obstacles, 1);
        Assert.True(inflated[1, 1]);
        Assert.True(inflated[1, 3]);
        Assert.True(inflated[3, 2]);
    }

    [Fact]
    public void LaplacianSmoothing_MovesCornersTowardTheCentrePreservingTheMean()
    {
        double[][] coordinates = [[0.0, 0.0], [2.0, 0.0], [2.0, 2.0], [0.0, 2.0]];
        int[][] neighbors = [[1, 3], [0, 2], [1, 3], [0, 2]];

        var smoothed = LaplacianSmoothing.Smooth(coordinates, neighbors, 0.5, 1);

        Assert.Equal(0.5, smoothed[0][0], 12);
        Assert.Equal(0.5, smoothed[0][1], 12);
        Assert.Equal(4.0, smoothed.Sum(point => point[0]), 12);
        Assert.Equal(4.0, smoothed.Sum(point => point[1]), 12);
    }
}
