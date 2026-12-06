using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Grids;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Grids;

public sealed partial class GridShortestPathTests
{
    // . . .
    // . # .
    // . . .
    // (#) is a wall; every other cell is open.
    private static Grid GridWithCenterWall() => new(new[,]
    {
        { true, true, true },
        { true, false, true },
        { true, true, true },
    });

    [Fact]
    public void Distance_RoutesAroundAWall()
    {
        var grid = GridWithCenterWall();
        var start = new GridNode(1, 0, grid);
        var target = new GridNode(1, 2, grid);

        // Manhattan distance is 2 (straight across row 1), but (1,1) is walled off
        // and every shortest unobstructed path happens to cross it, so the open
        // route has to detour via row 0 or row 2 - proving GridChildren is actually
        // filtering on Grid.IsPassable, not just computing raw neighbors.
        var distance = GridShortestPath.Distance<NodePerStep>(start, target);

        Assert.Equal(4, distance);
    }

    [Fact]
    public void Distance_UnreachableTarget_ReturnsNull()
    {
        var passable = new[,] { { true, true }, { false, true } };
        var grid = new Grid(passable);
        var start = new GridNode(0, 0, grid);
        var unreachable = new GridNode(5, 5, grid);

        var distance = GridShortestPath.Distance<NodePerStep>(start, unreachable);

        Assert.Null(distance);
    }

    [Fact]
    public void Distance_StartEqualsTarget_ReturnsZero()
    {
        var grid = GridWithCenterWall();
        var start = new GridNode(1, 0, grid);

        var distance = GridShortestPath.Distance<NodePerStep>(start, start);

        Assert.Equal(0, distance);
    }

    // The same three answers over the board's value vertices, on the same two boards: the two witnesses
    // are held to one answer, so a wall the value path forgot to exclude shows up as a shorter distance.
    [Fact]
    public void Distance_ValueVertex_RoutesAroundAWall() =>
        Assert.Equal(4, GridShortestPath.Distance(GridWithCenterWall(), new GridCell(1, 0), new GridCell(1, 2)));

    [Fact]
    public void Distance_ValueVertex_UnreachableTarget_ReturnsNull()
    {
        var grid = new Grid(new[,] { { true, true }, { false, true } });

        Assert.Null(GridShortestPath.Distance(grid, new GridCell(0, 0), new GridCell(5, 5)));
    }

    [Fact]
    public void Distance_ValueVertex_StartEqualsTarget_ReturnsZero()
        => Assert.Equal(0, GridShortestPath.Distance(GridWithCenterWall(), new GridCell(1, 0), new GridCell(1, 0)));

    // A wall is not a vertex of the board's dense universe, so it cannot be entered at rank -1: the
    // value path answers null for a walled start, before the search begins.
    [Fact]
    public void Distance_ValueVertex_WalledStart_ReturnsNull()
        => Assert.Null(GridShortestPath.Distance(GridWithCenterWall(), new GridCell(1, 1), new GridCell(1, 2)));
}
