using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Transformations.LinearMaps.Factorizations;

// Gaussian elimination with both its factors kept, so that the work of n^3 is done once and each right-hand
// side costs n^2. Taking the largest entry left in the column as the pivot keeps every multiplier at most 1,
// which in practice keeps the factors from growing; the solution then solves exactly a system whose
// coefficients differ from the given ones by a few units in the last place.
//
// How far the solution itself is off is that error times the condition number, which no residual shows. It is
// estimated from the factors (Hager, 1984): the largest column sum of the inverse is approached by solving
// with the matrix and its transpose a few times. For one system and a verdict on whether it has a solution
// at all, LinearSystem is the shorter way.
/// <summary>A square matrix with its rows reordered, as a lower times an upper triangular matrix.</summary>
public sealed class LuFactorization : ILinearSolver
{
    private const int MostEstimateSteps = 5;

    // Below the diagonal the multipliers, on it and above the upper factor.
    private readonly double[][] _factors;
    private readonly IReadOnlyList<int> _rows;
    private readonly double _oneNorm;
    private readonly int _orderSign;

    /// <inheritdoc/>
    public int Size => _factors.Length;

    /// <summary>Whether elimination met a column with nothing left to divide by.</summary>
    public bool IsSingular { get; }

    /// <summary>The determinant, the product of the pivots, its sign changed by each exchange of rows.</summary>
    public double Determinant
    {
        get
        {
            if (IsSingular)
            {
                return 0;
            }

            var product = (double)_orderSign;

            for (var index = 0; index < Size; index++)
            {
                product *= _factors[index][index];
            }

            return product;
        }
    }

    private LuFactorization(double[][] factors, RowEchelon echelon, double oneNorm)
    {
        (_factors, _rows, _orderSign, _oneNorm) = (factors, echelon.RowOrder, echelon.IsOdd ? -1 : 1, oneNorm);
        IsSingular = echelon.Rank < factors.Length;
    }

    /// <summary>Factors a matrix.</summary>
    /// <param name="matrix">The square matrix, which is left as it is.</param>
    /// <returns>The factors, singular ones too.</returns>
    public static LuFactorization Of(double[,] matrix)
    {
        var size = Vectors.SideOf(matrix);
        double[][] factors = [.. Enumerable.Range(0, size).Select(row => Vectors.RowOf(matrix, row))];
        var echelon = GaussianElimination<double, RoundedArithmetic<double>>.Factor(factors, size, default(LargestPivot<double>));

        return new(factors, echelon, LargestColumnSum(matrix));
    }

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">The matrix is singular.</exception>
    public void Solve(ReadOnlySpan<double> right, Span<double> solution)
    {
        Vectors.RequireSize(Size, right.Length, solution.Length);
        RequireRegular();
        var ordered = new double[Size];

        for (var row = 0; row < Size; row++)
        {
            var value = right[_rows[row]];

            for (var column = 0; column < row; column++)
            {
                value -= _factors[row][column] * ordered[column];
            }

            ordered[row] = value;
        }

        for (var row = Size - 1; row >= 0; row--)
        {
            for (var column = row + 1; column < Size; column++)
            {
                ordered[row] -= _factors[row][column] * ordered[column];
            }

            ordered[row] /= _factors[row][row];
        }

        ordered.CopyTo(solution);
    }

    /// <summary>
    /// Estimates how much larger the relative error of a solution can be than that of the coefficients. The
    /// estimate is never too large but for rounding, and seldom less than a third of the truth.
    /// </summary>
    /// <returns>The condition number in the one-norm, 1 or more; infinity for a singular matrix.</returns>
    public double EstimateCondition()
    {
        if (IsSingular)
        {
            return double.PositiveInfinity;
        }

        var probe = Enumerable.Repeat(1.0 / Size, Size).ToArray();
        var estimate = 0.0;
        var last = -1;

        for (var step = 0; step < MostEstimateSteps; step++)
        {
            Solve(probe, probe);
            var sum = probe.Sum(Math.Abs);

            if (sum <= estimate)
            {
                break;
            }

            estimate = sum;
            var slopes = SolveTransposed([.. probe.Select(entry => entry < 0 ? -1.0 : 1.0)]);
            var steepest = Enumerable.Range(0, Size).MaxBy(index => Math.Abs(slopes[index]));

            if (steepest == last)
            {
                break;
            }

            last = steepest;
            Array.Clear(probe);
            probe[steepest] = 1;
        }

        return estimate * _oneNorm;
    }

    private void RequireRegular()
    {
        if (IsSingular)
        {
            throw new InvalidOperationException("A singular matrix has no inverse to solve with.");
        }
    }

    private double[] SolveTransposed(double[] right)
    {
        for (var row = 0; row < Size; row++)
        {
            for (var earlier = 0; earlier < row; earlier++)
            {
                right[row] -= _factors[earlier][row] * right[earlier];
            }

            right[row] /= _factors[row][row];
        }

        for (var row = Size - 1; row >= 0; row--)
        {
            for (var later = row + 1; later < Size; later++)
            {
                right[row] -= _factors[later][row] * right[later];
            }
        }

        var solution = new double[Size];

        for (var row = 0; row < Size; row++)
        {
            solution[_rows[row]] = right[row];
        }

        return solution;
    }

    private static double LargestColumnSum(double[,] matrix) =>
        Enumerable.Range(0, matrix.GetLength(1)).Select(column => Vectors.ColumnOf(matrix, column).Sum(Math.Abs)).DefaultIfEmpty(0).Max();
}
