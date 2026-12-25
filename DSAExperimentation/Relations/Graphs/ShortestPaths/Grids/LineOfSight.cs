using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

// The line runs from the middle of one cell to the middle of the other. It meets a cell, as a closed square, when that
// cell's middle is no farther from the line than the square reaches across it. In whole numbers, with the line's steps d and
// the way p from its start to the middle of the cell: 2 |d x p| <= |d.row| + |d.col|. Every cell to be asked about lies in
// the rectangle between the two ends. A line that only touches the corner of a blocked cell is not clear, so no path slips
// between two blocked cells that meet at a corner.
/// <summary>Whether a straight line between the middles of two cells meets no blocked cell.</summary>
public static class LineOfSight
{
    /// <summary>Tells whether the line is clear.</summary>
    /// <param name="grid">The board.</param>
    /// <param name="from">The cell the line starts in.</param>
    /// <param name="to">The cell it ends in.</param>
    /// <returns>True when it touches open cells alone.</returns>
    public static bool IsClear(Grid grid, GridCell from, GridCell to)
    {
        ArgumentNullException.ThrowIfNull(grid);

        var (rows, cols) = (to.Row - from.Row, to.Col - from.Col);

        for (var row = Math.Min(from.Row, to.Row); row <= Math.Max(from.Row, to.Row); row++)
        {
            for (var col = Math.Min(from.Col, to.Col); col <= Math.Max(from.Col, to.Col); col++)
            {
                var offLine = Math.Abs(((long)rows * (col - from.Col)) - ((long)cols * (row - from.Row)));

                if (2 * offLine <= Math.Abs(rows) + Math.Abs(cols) && !grid.IsPassable(row, col))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
