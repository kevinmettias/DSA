using System.Numerics;
using DSAExperimentation.Domain.Games.Tetris;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Tetris;

// Dellacherie's hand-made player (2003; described by Fahey), which looks no further than the piece in
// hand and still clears hundreds of thousands of rows. Low landings and cleared rows are good, and what
// a well should not have is counted on its shape: a change between filled and empty along a row or down a
// column, a hole with something above it, and a well of its own, a column one wide between its
// neighbors, which costs more the deeper it is. The walls and the floor count as filled.
/// <summary>Rates a placement by the shape it leaves the well in: Dellacherie's six features.</summary>
public readonly struct WellShapeRating : IPlacementRating
{
    private const double HoleWeight = 4;

    /// <inheritdoc/>
    public double Rate(TetrisWell after, PieceLanding landing) =>
        (landing.RowsCleared * landing.OwnCellsCleared) - landing.Height
        - RowChanges(after) - ColumnChanges(after) - (HoleWeight * Holes(after)) - WellDepths(after);

    /// <summary>Counts the changes between filled and empty along every row, the walls filled.</summary>
    /// <param name="well">The well.</param>
    /// <returns>The changes; an empty row has two.</returns>
    public static int RowChanges(TetrisWell well)
    {
        var changes = 0;

        for (var row = 0; row < well.Rows; row++)
        {
            var filled = well.FilledColumns(row);

            // The row beside itself shifted by one, a filled wall coming in on the left; the right wall
            // is the last column's own change.
            changes += BitOperations.PopCount((filled ^ ((filled << 1) | 1)) & AllColumns(well));
            changes += well.IsFilled(row, well.Columns - 1) ? 0 : 1;
        }

        return changes;
    }

    /// <summary>Counts the changes between filled and empty down every column, the floor filled and the sky empty.</summary>
    /// <param name="well">The well.</param>
    /// <returns>The changes; an empty column has one.</returns>
    public static int ColumnChanges(TetrisWell well)
    {
        var changes = 0;
        var above = 0UL;

        for (var row = 0; row < well.Rows; row++)
        {
            changes += BitOperations.PopCount(above ^ well.FilledColumns(row));
            above = well.FilledColumns(row);
        }

        return changes + BitOperations.PopCount(above ^ AllColumns(well));
    }

    /// <summary>Counts the empty cells with a filled one somewhere above.</summary>
    /// <param name="well">The well.</param>
    /// <returns>The holes.</returns>
    public static int Holes(TetrisWell well)
    {
        var holes = 0;
        var covered = 0UL;

        for (var row = 0; row < well.Rows; row++)
        {
            holes += BitOperations.PopCount(covered & ~well.FilledColumns(row));
            covered |= well.FilledColumns(row);
        }

        return holes;
    }

    /// <summary>Sums the wells: for every empty cell between two filled ones, the empty cells from it down.</summary>
    /// <param name="well">The well.</param>
    /// <returns>The sum: a well one cell deep counts 1, two deep 3, three deep 6.</returns>
    public static int WellDepths(TetrisWell well)
    {
        var sum = 0;

        for (var column = 0; column < well.Columns; column++)
        {
            for (var row = 0; row < well.Rows; row++)
            {
                if (!IsWellCell(well, row, column))
                {
                    continue;
                }

                for (var below = row; below < well.Rows && !well.IsFilled(below, column); below++)
                {
                    sum++;
                }
            }
        }

        return sum;
    }

    private static bool IsWellCell(TetrisWell well, int row, int column) =>
        !well.IsFilled(row, column)
        && (column == 0 || well.IsFilled(row, column - 1))
        && (column == well.Columns - 1 || well.IsFilled(row, column + 1));

    private static ulong AllColumns(TetrisWell well) => ulong.MaxValue >> (64 - well.Columns);
}
