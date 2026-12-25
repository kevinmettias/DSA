namespace DSAExperimentation.Transformations.LinearMaps.Factorizations;

// Elimination when each unknown meets only its two neighbors (Thomas, 1949): a chain of springs, a spline,
// a line of grid points. It takes a few operations for each unknown instead of the square of their number.
// Rows are never exchanged, which would widen the band, so the matrix has to be one that needs no exchange:
// symmetric positive definite, or with every diagonal entry at least as large as its neighbors together.
/// <summary>A matrix with entries only on the diagonal and beside it, factored without exchanging rows.</summary>
public sealed class TridiagonalFactorization : ILinearSolver
{
    private readonly double[] _multipliers;
    private readonly double[] _pivots;
    private readonly double[] _upper;

    /// <inheritdoc/>
    public int Size => _pivots.Length;

    /// <summary>Factors a matrix.</summary>
    /// <param name="lower">The entries left of the diagonal from the second row down, one fewer than rows.</param>
    /// <param name="diagonal">The diagonal.</param>
    /// <param name="upper">The entries right of the diagonal from the first row down, one fewer than rows.</param>
    /// <exception cref="ArgumentException">The lengths do not fit, or a pivot is 0 and rows would have to be exchanged.</exception>
    public TridiagonalFactorization(ReadOnlySpan<double> lower, ReadOnlySpan<double> diagonal, ReadOnlySpan<double> upper)
    {
        if (diagonal.Length == 0 || lower.Length != diagonal.Length - 1 || upper.Length != lower.Length)
        {
            throw new ArgumentException("Beside the diagonal there must be one entry fewer than on it.");
        }

        (_multipliers, _pivots, _upper) = (lower.ToArray(), diagonal.ToArray(), upper.ToArray());

        for (var row = 1; row < Size; row++)
        {
            _multipliers[row - 1] /= _pivots[row - 1];
            _pivots[row] -= _multipliers[row - 1] * _upper[row - 1];
        }

        if (_pivots.Any(pivot => pivot == 0 || !double.IsFinite(pivot)))
        {
            throw new ArgumentException("The matrix cannot be factored without exchanging rows.", nameof(diagonal));
        }
    }

    /// <inheritdoc/>
    public void Solve(ReadOnlySpan<double> right, Span<double> solution)
    {
        Vectors.RequireSize(Size, right.Length, solution.Length);
        right.CopyTo(solution);

        for (var row = 1; row < Size; row++)
        {
            solution[row] -= _multipliers[row - 1] * solution[row - 1];
        }

        solution[^1] /= _pivots[^1];

        for (var row = Size - 2; row >= 0; row--)
        {
            solution[row] = (solution[row] - (_upper[row] * solution[row + 1])) / _pivots[row];
        }
    }
}
