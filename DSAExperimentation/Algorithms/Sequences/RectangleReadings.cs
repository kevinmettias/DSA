using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Algorithms.Sequences;

// The consumer the rectangle-query contract is written for (program S): each cell's block total (LC 1314, the
// matrix block sum) - the rectangle within a radius of the cell, clipped to the matrix - read from the contract
// alone, so it runs unchanged over the matrix prefix sums, the row-composed sums and Fenwick trees, the
// two-dimensional Fenwick tree and the scan.
/// <summary>Readings of a matrix that rely on the rectangle-query contract alone.</summary>
public static class RectangleReadings
{
    /// <summary>Each cell's total over the block within a radius of it, clipped to the matrix.</summary>
    /// <typeparam name="TQuery">The rectangle query over the matrix.</typeparam>
    /// <typeparam name="Element">The value each cell holds.</typeparam>
    /// <param name="totals">The rectangle query.</param>
    /// <param name="radius">How many rows and columns either side of a cell the block reaches.</param>
    /// <returns>One block total per cell, row by row.</returns>
    public static Element[][] BlockTotals<TQuery, Element>(TQuery totals, int radius)
        where TQuery : IRectangleQuery<Element>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(radius);
        var blocks = new Element[totals.RowCount][];

        for (var row = 0; row < totals.RowCount; row++)
        {
            var top = Math.Max(0, row - radius);
            var bottom = Math.Min(totals.RowCount - 1, row + radius);
            blocks[row] = new Element[totals.ColumnCount];

            for (var column = 0; column < totals.ColumnCount; column++)
            {
                var left = Math.Max(0, column - radius);
                var right = Math.Min(totals.ColumnCount - 1, column + radius);
                blocks[row][column] = totals.Query(top, left, bottom, right);
            }
        }

        return blocks;
    }
}
