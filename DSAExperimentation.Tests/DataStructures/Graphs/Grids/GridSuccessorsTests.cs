using DSAExperimentation.Domain.Mathematics.Lattices;
using DSAExperimentation.DataStructures.Graphs.Grids;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Grids;

// The value-vertex witness is held to the reference-node witness it mirrors: same cells, same order,
// on the same board. A wall the value path forgot to exclude shows up here as an extra cell.
public sealed partial class GridSuccessorsTests
{
    [Fact]
    public void Successors_AgreeWithGridTopologyCellForCellAndInOrder()
    {
        var grid = Board();
        var successors = new GridSuccessors(grid);

        for (var row = 0; row < grid.Rows; row++)
        {
            for (var col = 0; col < grid.Cols; col++)
            {
                if (!grid.IsPassable(row, col))
                {
                    continue;
                }

                var expected = CellsOf(GridTopology<NodePerStep>.GetChildren(new GridNode(row, col, grid)));
                var actual = CellsOf(successors.Successors(new GridCell(row, col)));

                Assert.Equal(expected, actual);
            }
        }
    }

    [Fact]
    public void Successors_OctilinearBoard_AgreeWithGridTopologyInTheTablesOrder()
    {
        var grid = new Grid(
            new bool[3, 3] { { true, true, true }, { true, true, true }, { true, true, true } },
            GridDirections.Octilinear);
        var successors = new GridSuccessors(grid);

        for (var row = 0; row < grid.Rows; row++)
        {
            for (var col = 0; col < grid.Cols; col++)
            {
                var expected = CellsOf(GridTopology<NodePerStep>.GetChildren(new GridNode(row, col, grid)));
                var actual = CellsOf(successors.Successors(new GridCell(row, col)));

                Assert.Equal(expected, actual);
            }
        }
    }

    [Fact]
    public void Successors_CornerCell_HasTwoOpenNeighbours()
    {
        var successors = new GridSuccessors(Board());

        Assert.Equal(
            [new GridCell(1, 0), new GridCell(0, 1)],
            CellsOf(successors.Successors(new GridCell(0, 0))));
    }

    [Fact]
    public void Successors_BlockedNeighboursAreExcluded()
    {
        var successors = new GridSuccessors(Board());

        // (0, 1) is open, but (0, 2) is a wall and (1, 1) is open: down and left, in step order.
        Assert.Equal(
            [new GridCell(1, 1), new GridCell(0, 0)],
            CellsOf(successors.Successors(new GridCell(0, 1))));
    }

    // A cross of walls through the middle, so every in-board direction meets both a wall and an
    // open cell somewhere on the board.
    private static Grid Board() => new(
        new bool[3, 3]
        {
            { true, true, false },
            { true, true, true },
            { false, true, true },
        });

    private static GridCell[] CellsOf(CellChildren children) =>
        Enumerable.Range(0, children.Count).Select(children.Get).ToArray();

    private static GridCell[] CellsOf(GridChildren<NodePerStep> children) =>
        Enumerable.Range(0, children.Count)
            .Select(index => children.Get(index))
            .Select(node => new GridCell(node.Row, node.Col))
            .ToArray();
}
