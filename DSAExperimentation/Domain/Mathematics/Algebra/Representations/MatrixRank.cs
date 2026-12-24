using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Elimination leaves rounding noise where exact arithmetic would leave 0, and the noise is as large as the
// matrix is. The largest remaining entry is taken as the pivot each time, and the rank is the number of
// pivots above the unit roundoff times the matrix's own largest entry and its longer side.
/// <summary>The rank of a real matrix computed by Gaussian elimination with complete pivoting.</summary>
public static class MatrixRank
{
    /// <summary>Computes the numeric rank of a rectangular matrix.</summary>
    /// <param name="matrix">The rows of the matrix.</param>
    /// <returns>The number of independent rows.</returns>
    public static int Of(IReadOnlyList<double[]> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Count == 0)
        {
            return 0;
        }

        var columns = matrix[0].Length;
        if (matrix.Any(row => row.Length != columns))
        {
            throw new ArgumentException("Matrix rows must have equal length.", nameof(matrix));
        }

        var work = matrix.Select(row => row.ToArray()).ToArray();
        var limit = Math.Min(work.Length, columns);
        var negligible = 0.0;
        var rank = 0;

        while (rank < limit)
        {
            var (pivotRow, pivotColumn) = LargestEntry(work, rank);
            var pivot = Math.Abs(work[pivotRow][pivotColumn]);

            if (rank == 0)
            {
                negligible = Math.Max(work.Length, columns) * Binary64.MachineEpsilon * pivot;
            }

            if (pivot <= negligible)
            {
                break;
            }

            (work[rank], work[pivotRow]) = (work[pivotRow], work[rank]);
            foreach (var row in work)
            {
                (row[rank], row[pivotColumn]) = (row[pivotColumn], row[rank]);
            }

            Eliminate(work, rank);
            rank++;
        }

        return rank;
    }

    private static (int Row, int Column) LargestEntry(double[][] work, int from)
    {
        var best = (Row: from, Column: from);

        for (var row = from; row < work.Length; row++)
        {
            for (var column = from; column < work[row].Length; column++)
            {
                if (Math.Abs(work[row][column]) > Math.Abs(work[best.Row][best.Column]))
                {
                    best = (row, column);
                }
            }
        }

        return best;
    }

    private static void Eliminate(double[][] work, int pivot)
    {
        for (var row = pivot + 1; row < work.Length; row++)
        {
            var factor = work[row][pivot] / work[pivot][pivot];

            for (var column = pivot; column < work[row].Length; column++)
            {
                work[row][column] -= factor * work[pivot][column];
            }
        }
    }
}
