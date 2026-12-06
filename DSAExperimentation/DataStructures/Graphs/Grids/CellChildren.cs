using System.Numerics;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Grids;

// GridChildren's value-vertex counterpart: the same mask over a board's steps, read once when the
// children are made, so Count is the mask's population count and Get is the step of its i-th set
// bit. The vertex is a GridCell and the board arrives beside it in the witness value, because a
// value vertex cannot carry a reference the way GridNode carries its Grid.
/// <summary>
/// A cell's open neighbours along its board's steps, read from the board once, in the steps' order.
/// </summary>
public readonly struct CellChildren : IChildren<GridCell>
{
    private readonly Grid _grid;

    private readonly int _row;

    private readonly int _col;

    // Bit i is set when the board's step i leads to a cell a walk may enter.
    private readonly ulong _openSteps;

    /// <inheritdoc/>
    public int Count => BitOperations.PopCount(_openSteps);

    /// <summary>Reads which of a cell's neighbours are open.</summary>
    /// <param name="grid">The board the cell is on.</param>
    /// <param name="cell">The cell whose neighbours to list.</param>
    public CellChildren(Grid grid, GridCell cell)
    {
        _grid = grid;
        _row = cell.Row;
        _col = cell.Col;
        _openSteps = OpenStepsOf(grid, cell.Row, cell.Col);
    }

    /// <inheritdoc/>
    public GridCell Get(int index)
    {
        var remaining = _openSteps;

        for (var skipped = 0; skipped < index; skipped++)
        {
            remaining &= remaining - 1;
        }

        if (remaining == 0)
        {
            throw new IndexOutOfRangeException();
        }

        var (dRow, dCol) = _grid.Steps[BitOperations.TrailingZeroCount(remaining)];
        return new GridCell(_row + dRow, _col + dCol);
    }

    private static ulong OpenStepsOf(Grid grid, int row, int col)
    {
        var steps = grid.Steps;
        var open = 0ul;

        for (var step = 0; step < steps.Length; step++)
        {
            var (dRow, dCol) = steps[step];

            if (grid.IsPassable(row + dRow, col + dCol))
            {
                open |= 1ul << step;
            }
        }

        return open;
    }
}
