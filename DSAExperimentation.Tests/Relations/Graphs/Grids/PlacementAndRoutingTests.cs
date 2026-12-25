using DSAExperimentation.Relations.Graphs.Cuts;
using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs.Grids;

// Maze routing and Kernighan-Lin graph bisection.
public sealed class PlacementAndRoutingTests
{
    [Fact]
    public void MazeRouting_RoutesAroundABlockedCentre()
    {
        var blocked = new bool[3, 3];
        blocked[1, 1] = true;
        var path = MazeRouting.Route(blocked, (0, 0), (2, 2));

        Assert.NotNull(path);
        Assert.Equal((0, 0), path[0]);
        Assert.Equal((2, 2), path[^1]);
        Assert.Equal(5, path.Count);
        Assert.DoesNotContain((1, 1), path);
    }

    [Fact]
    public void KernighanLin_FindsTheTwoClusterSplit()
    {
        double[][] weights =
        [
            [0.0, 1.0, 10.0, 0.0],
            [1.0, 0.0, 0.0, 10.0],
            [10.0, 0.0, 0.0, 1.0],
            [0.0, 10.0, 1.0, 0.0],
        ];

        var sides = GraphBisection.KernighanLin(weights);

        Assert.Equal(sides[0], sides[2]);
        Assert.Equal(sides[1], sides[3]);
        Assert.NotEqual(sides[0], sides[1]);
    }
}
