using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.Layout;
using DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

namespace DSAExperimentation.Tests.Relations.Spaces;

// Configuration-space motion planning and Laplacian smoothing.
public sealed class GeometryAlgorithmTests
{
    // A wall with one gap at the bottom. A point goes around it; a body that needs one cell on every side does not fit.
    [Fact]
    public void MotionPlanning_GrowsObstaclesByTheClearanceOfTheBody()
    {
        var obstacles = new bool[5, 5];

        for (var row = 0; row < 4; row++)
        {
            obstacles[row, 2] = true;
        }

        var forAPoint = GridShortestPath.Path(MotionPlanning.FreeSpace(obstacles, 0), new(0, 0), new(0, 4));
        var forABody = MotionPlanning.FreeSpace(obstacles, 1);

        Assert.Equal(new GridCell(0, 0), forAPoint[0]);
        Assert.Equal(new GridCell(0, 4), forAPoint[^1]);
        Assert.Equal(13, forAPoint.Count);
        Assert.All(forAPoint, cell => Assert.False(obstacles[cell.Row, cell.Col]));
        Assert.Empty(GridShortestPath.Path(forABody, new(0, 0), new(0, 4)));

        for (var row = 0; row < 5; row++)
        {
            for (var col = 0; col < 5; col++)
            {
                Assert.Equal(col is 0 or 4, forABody.IsPassable(row, col));
            }
        }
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
