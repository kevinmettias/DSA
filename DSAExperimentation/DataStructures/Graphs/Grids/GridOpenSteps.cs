using DSAExperimentation.Domain.Computing.Binary;

namespace DSAExperimentation.DataStructures.Graphs.Grids;

// The one computation of which of a board's steps lead to open cells (ARCHITECTURE 3.2): a mask with one bit per
// step, read once, and the step offset a mask's i-th set bit names. GridChildren and CellChildren read it for the
// reference-node and value-cell witnesses alike, so the two cannot drift on a board's neighbours.
internal static class GridOpenSteps
{
    internal static ulong Of(Grid grid, int row, int col)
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

    internal static (int DeltaRow, int DeltaCol) OffsetAt(Grid grid, ulong openSteps, int index)
    {
        var (deltaRow, deltaCol) = grid.Steps[RankSelect.Select(openSteps, index)];
        return (deltaRow, deltaCol);
    }
}
