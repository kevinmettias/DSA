namespace DSAExperimentation.Transformations.LinearMaps.Factorizations;

// Gaussian elimination kept as its two factors, so that the work of n^3 is done once and each right-hand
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
    private readonly double[,] _factors;
    private readonly int[] _rows;
    private readonly double _oneNorm;
    private readonly int _orderSign;

    /// <inheritdoc/>
    public int Size => _rows.Length;

    /// <summary>Whether elimination met a column with nothing left to divide by.</summary>
    public bool IsSingular { get; }

    /// <summary>The determinant, the product of the pivots, its sign changed by each exchange of rows.</summary>
    public double Determinant
    {
        get
        {
            var product = (double)_orderSign;

            for (var index = 0; index < Size; index++)
            {
                product *= _factors[index, index];
            }

            return product;
        }
    }

    private LuFactorization(double[,] factors, int[] rows, int orderSign, double oneNorm)
    {
        (_factors, _rows, _orderSign, _oneNorm) = (factors, rows, orderSign, oneNorm);
        IsSingular = Enumerable.Range(0, rows.Length).Any(index => factors[index, index] == 0);
    }

    /// <summary>Factors a matrix.</summary>
    /// <param name="matrix">The square matrix, which is left as it is.</param>
    /// <returns>The factors, singular ones too.</returns>
    public static LuFactorization Of(double[,] matrix)
    {
        var size = Vectors.SideOf(matrix);
        var factors = (double[,])matrix.Clone();
        int[] rows = [.. Enumerable.Range(0, size)];
        var orderSign = 1;

        for (var column = 0; column < size; column++)
        {
            var pivot = PivotRow(factors, column);

            if (pivot != column)
            {
                Exchange(factors, pivot, column);
                (rows[pivot], rows[column]) = (rows[column], rows[pivot]);
                orderSign = -orderSign;
            }

            if (factors[column, column] != 0)
            {
                Eliminate(factors, column);
            }
        }

        return new(factors, rows, orderSign, LargestColumnSum(matrix));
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
                value -= _factors[row, column] * ordered[column];
            }

            ordered[row] = value;
        }

        for (var row = Size - 1; row >= 0; row--)
        {
            for (var column = row + 1; column < Size; column++)
            {
                ordered[row] -= _factors[row, column] * ordered[column];
            }

            ordered[row] /= _factors[row, row];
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
                right[row] -= _factors[earlier, row] * right[earlier];
            }

            right[row] /= _factors[row, row];
        }

        for (var row = Size - 1; row >= 0; row--)
        {
            for (var later = row + 1; later < Size; later++)
            {
                right[row] -= _factors[later, row] * right[later];
            }
        }

        var solution = new double[Size];

        for (var row = 0; row < Size; row++)
        {
            solution[_rows[row]] = right[row];
        }

        return solution;
    }

    private static int PivotRow(double[,] factors, int column) =>
        Enumerable.Range(column, factors.GetLength(0) - column).MaxBy(row => Math.Abs(factors[row, column]));

    private static void Exchange(double[,] factors, int first, int second)
    {
        for (var column = 0; column < factors.GetLength(1); column++)
        {
            (factors[first, column], factors[second, column]) = (factors[second, column], factors[first, column]);
        }
    }

    private static void Eliminate(double[,] factors, int pivot)
    {
        var size = factors.GetLength(0);

        for (var row = pivot + 1; row < size; row++)
        {
            var multiplier = factors[row, pivot] / factors[pivot, pivot];
            factors[row, pivot] = multiplier;

            for (var column = pivot + 1; column < size; column++)
            {
                factors[row, column] -= multiplier * factors[pivot, column];
            }
        }
    }

    private static double LargestColumnSum(double[,] matrix) =>
        Enumerable.Range(0, matrix.GetLength(1)).Select(column => Vectors.ColumnOf(matrix, column).Sum(Math.Abs)).DefaultIfEmpty(0).Max();
}
