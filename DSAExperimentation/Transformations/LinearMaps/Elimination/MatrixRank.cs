using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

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

        double[][] work = [.. matrix.Select(row => row.ToArray())];
        var largest = work.SelectMany(row => row).Select(Math.Abs).DefaultIfEmpty(0.0).Max();
        var noise = Math.Max(work.Length, columns) * Binary64.MachineEpsilon * largest;

        return GaussianElimination<double, RoundedArithmetic<double>>.Factor(work, columns, new LargestRemainingPivot<double>(noise)).Rank;
    }
}
