namespace DSAExperimentation.Transformations.LinearMaps.Factorizations;

// A symmetric matrix with positive squares, xAx > 0, is LL' for one lower triangular L with a positive
// diagonal. No pivot has to be looked for, since the entries of L cannot outgrow A's, and the work is half of
// elimination's. The matrix is of that kind exactly when no square root of a number that is not positive is
// asked for, so trying to factor it is also the test.
/// <summary>A symmetric positive definite matrix as a lower triangular matrix times its transpose.</summary>
public sealed class CholeskyFactorization : ILinearSolver
{
    private readonly double[,] _lower;

    /// <inheritdoc/>
    public int Size => _lower.GetLength(0);

    private CholeskyFactorization(double[,] lower) => _lower = lower;

    /// <summary>Factors a matrix if it is positive definite.</summary>
    /// <param name="matrix">The square matrix, of which only the diagonal and what is below it are read.</param>
    /// <param name="factorization">The factor, or null when there is none.</param>
    /// <returns>Whether the matrix, up to rounding, is positive definite.</returns>
    public static bool TryFactor(double[,] matrix, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out CholeskyFactorization? factorization)
    {
        var size = Vectors.SideOf(matrix);
        var lower = new double[size, size];
        factorization = null;

        for (var column = 0; column < size; column++)
        {
            for (var row = column; row < size; row++)
            {
                lower[row, column] = matrix[row, column] - ProductOfRows(lower, row, column);
            }

            // Written so that a NaN is turned away as well.
            if (!(lower[column, column] > 0))
            {
                return false;
            }

            ScaleColumn(lower, column, 1 / Math.Sqrt(lower[column, column]));
        }

        factorization = new(lower);
        return true;
    }

    /// <inheritdoc/>
    public void Solve(ReadOnlySpan<double> right, Span<double> solution)
    {
        Vectors.RequireSize(Size, right.Length, solution.Length);
        right.CopyTo(solution);

        for (var row = 0; row < Size; row++)
        {
            for (var column = 0; column < row; column++)
            {
                solution[row] -= _lower[row, column] * solution[column];
            }

            solution[row] /= _lower[row, row];
        }

        for (var row = Size - 1; row >= 0; row--)
        {
            for (var column = row + 1; column < Size; column++)
            {
                solution[row] -= _lower[column, row] * solution[column];
            }

            solution[row] /= _lower[row, row];
        }
    }

    /// <summary>Copies the factor out.</summary>
    /// <returns>The lower triangular L, zeros above its diagonal.</returns>
    public double[,] Lower() => (double[,])_lower.Clone();

    private static double ProductOfRows(double[,] lower, int first, int second)
    {
        var sum = 0.0;

        for (var column = 0; column < second; column++)
        {
            sum += lower[first, column] * lower[second, column];
        }

        return sum;
    }

    private static void ScaleColumn(double[,] lower, int column, double factor)
    {
        for (var row = column; row < lower.GetLength(0); row++)
        {
            lower[row, column] *= factor;
        }
    }
}
