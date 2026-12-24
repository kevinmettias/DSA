using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Modules;

/// <summary>Whether a quadratic form is positive wherever its argument is not 0.</summary>
public static class DefiniteForm
{
    // Sylvester's criterion, read off elimination: without exchanging rows, the pivots are the ratios of successive
    // leading minors, so all of these are positive exactly when all pivots are.
    /// <summary>Decides whether a matrix is symmetric and positive definite.</summary>
    /// <param name="matrix">The rows of a square matrix.</param>
    /// <returns>True when xᵀMx is positive for every x but 0, and M is its own transpose.</returns>
    public static bool IsPositiveDefinite(Rational[][] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        Rational[][] rows = [.. matrix.Select(row => (Rational[])[.. row])];

        for (var pivot = 0; pivot < rows.Length; pivot++)
        {
            if (rows[pivot][pivot].Sign <= 0 || matrix[pivot].Where((entry, column) => entry != matrix[column][pivot]).Any())
            {
                return false;
            }

            foreach (var row in rows.Skip(pivot + 1))
            {
                var factor = row[pivot] / rows[pivot][pivot];

                for (var column = pivot; column < row.Length; column++)
                {
                    row[column] -= factor * rows[pivot][column];
                }
            }
        }

        return true;
    }
}
