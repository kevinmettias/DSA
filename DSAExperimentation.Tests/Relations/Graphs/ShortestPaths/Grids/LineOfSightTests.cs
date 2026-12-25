using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths.Grids;

// Held to clipping: the part of the line inside a square is an interval of the way along it, cut down once by the rows the
// square spans and once by the columns, and the line meets the square when something is left.
public sealed class LineOfSightTests
{
    private const int Side = 7;

    [Fact]
    public void IsClear_OneBlockedCell_AnyLineAndAnyCell_AgreesWithClipping()
    {
        foreach (var blocked in FloodedBoard.CellsOf(new bool[Side, Side]))
        {
            var isOpen = new bool[Side, Side];

            foreach (var (row, col) in FloodedBoard.CellsOf(isOpen))
            {
                isOpen[row, col] = (row, col) != (blocked.Row, blocked.Col);
            }

            var grid = new Grid(isOpen);

            foreach (var from in FloodedBoard.CellsOf(isOpen))
            {
                foreach (var to in FloodedBoard.CellsOf(isOpen))
                {
                    Assert.Equal(!Meets(from, to, blocked), LineOfSight.IsClear(grid, from, to));
                }
            }
        }
    }

    [Fact]
    public void IsClear_BetweenTwoBlockedCellsThatMeetAtACorner_IsNot()
    {
        var grid = new Grid(new[,] { { true, false }, { false, true } });

        Assert.False(LineOfSight.IsClear(grid, new(0, 0), new(1, 1)));
        Assert.True(LineOfSight.IsClear(grid, new(0, 0), new(0, 0)));
    }

    // How far along the line it is inside, counted in parts of twice the product of its steps, so that all is whole.
    private static bool Meets(GridCell from, GridCell to, GridCell square)
    {
        var (rows, cols) = (Math.Abs(to.Row - from.Row), Math.Abs(to.Col - from.Col));
        var row = (square.Row - from.Row) * (to.Row < from.Row ? -1 : 1);
        var col = (square.Col - from.Col) * (to.Col < from.Col ? -1 : 1);
        var (perRow, perCol) = (Math.Max(cols, 1), Math.Max(rows, 1));
        var (first, last) = (0, 2 * perRow * perCol);

        if ((rows == 0 && row != 0) || (cols == 0 && col != 0))
        {
            return false;
        }

        if (rows > 0)
        {
            (first, last) = (Math.Max(first, ((2 * row) - 1) * perRow), Math.Min(last, ((2 * row) + 1) * perRow));
        }

        if (cols > 0)
        {
            (first, last) = (Math.Max(first, ((2 * col) - 1) * perCol), Math.Min(last, ((2 * col) + 1) * perCol));
        }

        return first <= last;
    }
}
