using DSAExperimentation.Relations.Graphs.Cuts;
using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs.Grids;

// Maze routing and Kernighan-Lin graph bisection.
public sealed class PlacementAndRoutingTests
{
    [Fact]
    public void MazeRouting_RoutesAroundABlockedCentre()
    {
        var route = MazeRouting.Route(Open(3, 3, new GridCell(1, 1)), [(new(0, 0), new(2, 2))])[0];

        Assert.Equal(new GridCell(0, 0), route[0]);
        Assert.Equal(new GridCell(2, 2), route[^1]);
        Assert.Equal(5, route.Count);
        Assert.DoesNotContain(new GridCell(1, 1), route);
    }

    // Two wires that cross on a flat board: whichever is laid first, the other finds no way.
    [Fact]
    public void MazeRouting_WireInTheWay_LeavesTheOtherWithoutARoute()
    {
        var routes = MazeRouting.Route(Open(3, 3), [(new(1, 0), new(1, 2)), (new(0, 1), new(2, 1))]);

        Assert.Equal([new GridCell(1, 0), new GridCell(1, 1), new GridCell(1, 2)], routes[0]);
        Assert.Empty(routes[1]);
    }

    // The straight way of the first wire runs over a pin of the second, so it has to go around.
    [Fact]
    public void MazeRouting_PinOfALaterWire_IsLeftFree()
    {
        var routes = MazeRouting.Route(Open(3, 3), [(new(0, 0), new(0, 2)), (new(0, 1), new(0, 1))]);

        Assert.Equal(5, routes[0].Count);
        Assert.Equal([new GridCell(0, 1)], routes[1]);
        Assert.Empty(routes[0].Intersect(routes[1]));
        Assert.Throws<ArgumentException>(() => MazeRouting.Route(Open(3, 3), [(new(0, 0), new(0, 2)), (new(0, 2), new(2, 2))]));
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

    private static Grid Open(int rows, int cols, params GridCell[] blocked)
    {
        var passable = new bool[rows, cols];

        for (var row = 0; row < rows; row++)
        {
            for (var col = 0; col < cols; col++)
            {
                passable[row, col] = !blocked.Contains(new GridCell(row, col));
            }
        }

        return new Grid(passable);
    }
}
