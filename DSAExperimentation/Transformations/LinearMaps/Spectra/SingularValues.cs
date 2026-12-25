using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transformations.LinearMaps.Spectra;

// Any matrix turns space, stretches it along the axes, and turns it again. Hestenes's method (1958) finds
// the first turn as Jacobi finds a symmetric matrix's axes, one pair of columns at a time, until all columns
// stand at right angles; their lengths are then the stretches. Working on the columns themselves and not on
// their products keeps small singular values accurate, which squaring would lose.
/// <summary>A matrix as orthonormal columns, stretches, and orthonormal rows: its singular value decomposition.</summary>
public sealed class SingularValues
{
    private const int MostSweeps = 60;

    /// <summary>The stretches, the largest first, as many as the shorter side of the matrix.</summary>
    public IReadOnlyList<double> Values { get; }

    /// <summary>
    /// What the axes are turned to, axis k in column k: as many rows as the matrix, of length 1 and at right
    /// angles, but a column of zeros where the stretch is 0.
    /// </summary>
    public double[,] Left { get; }

    /// <summary>The axes stretched, axis k in column k: as many rows as the matrix has columns; zeros as in <see cref="Left"/>.</summary>
    public double[,] Right { get; }

    /// <summary>How many stretches rounding cannot explain: the rank of the matrix.</summary>
    public int Rank
    {
        get
        {
            var longest = Math.Max(Left.GetLength(0), Right.GetLength(0));
            var negligible = longest * Binary64.MachineEpsilon * Values[0];

            return Values.Count(value => value > negligible);
        }
    }

    /// <summary>The largest stretch over the smallest, infinity when that is 0: how much an error can grow.</summary>
    public double Condition => Values[^1] > 0 ? Values[0] / Values[^1] : double.PositiveInfinity;

    private SingularValues(double[] values, double[,] left, double[,] right) => (Values, Left, Right) = (values, left, right);

    /// <summary>Decomposes a matrix.</summary>
    /// <param name="matrix">The matrix, with at least one row and column, which is left as it is.</param>
    /// <returns>Its singular values and vectors.</returns>
    /// <exception cref="ArgumentException">The matrix is empty or not finite.</exception>
    public static SingularValues Of(double[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        if (matrix.Length == 0 || matrix.Cast<double>().Any(entry => !double.IsFinite(entry)))
        {
            throw new ArgumentException("The matrix must be finite and not empty.", nameof(matrix));
        }

        var isWide = matrix.GetLength(0) < matrix.GetLength(1);
        var count = Math.Min(matrix.GetLength(0), matrix.GetLength(1));

        // Kept by columns, the longer way, since whole columns are turned, and in units of the largest entry, so
        // that no square is too large or too small.
        var columns = Enumerable.Range(0, count).Select(index => isWide ? RowOf(matrix, index) : Vectors.ColumnOf(matrix, index)).ToArray();
        var largest = matrix.Cast<double>().Max(Math.Abs);
        var unit = largest > 0 ? largest : 1;
        columns = [.. columns.Select(column => column.Select(entry => entry / unit).ToArray())];
        var axes = Enumerable.Range(0, count).Select(index => AxisOf(count, index)).ToArray();
        MakeOrthogonal(columns, axes);
        var lengths = columns.Select(column => Vectors.Length(column)).ToArray();
        int[] order = [.. Enumerable.Range(0, count).OrderByDescending(index => lengths[index])];
        var turned = Matrix(order, index => [.. columns[index].Select(entry => lengths[index] > 0 ? entry / lengths[index] : 0)]);
        var stretched = Matrix(order, index => axes[index]);

        return new([.. order.Select(index => unit * lengths[index])], isWide ? stretched : turned, isWide ? turned : stretched);
    }

    /// <summary>Finds, of all the vectors the matrix sends as near as it can to a given one, the shortest.</summary>
    /// <param name="right">What to come near to, as long as the matrix has rows.</param>
    /// <returns>The vector: the least squares solution, also when the columns depend on one another.</returns>
    public double[] SolveLeastSquares(ReadOnlySpan<double> right)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(right.Length, Left.GetLength(0), nameof(right));
        var solution = new double[Right.GetLength(0)];

        for (var index = 0; index < Rank; index++)
        {
            Vectors.AddMultiple(solution, Vectors.Dot(Vectors.ColumnOf(Left, index), right) / Values[index], Vectors.ColumnOf(Right, index));
        }

        return solution;
    }

    /// <summary>Builds the matrix of a given rank that is nearest to this one.</summary>
    /// <param name="rank">How many of the largest stretches to keep.</param>
    /// <returns>The matrix; no other of the rank is nearer, and its distance is the first stretch left out.</returns>
    public double[,] Nearest(int rank)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rank);
        var nearest = new double[Left.GetLength(0), Right.GetLength(0)];

        for (var index = 0; index < Math.Min(rank, Values.Count); index++)
        {
            for (var row = 0; row < nearest.GetLength(0); row++)
            {
                for (var column = 0; column < nearest.GetLength(1); column++)
                {
                    nearest[row, column] += Left[row, index] * Values[index] * Right[column, index];
                }
            }
        }

        return nearest;
    }

    private static void MakeOrthogonal(double[][] columns, double[][] axes)
    {
        for (var sweep = 0; sweep < MostSweeps; sweep++)
        {
            var hasTurned = false;

            for (var first = 0; first < columns.Length; first++)
            {
                for (var second = first + 1; second < columns.Length; second++)
                {
                    hasTurned |= TryTurn(columns, axes, first, second);
                }
            }

            if (!hasTurned)
            {
                return;
            }
        }

        throw new InvalidOperationException("The rotations did not converge.");
    }

    // Two columns are at right angles when their product is no larger than what rounding makes of it.
    private static bool TryTurn(double[][] columns, double[][] axes, int first, int second)
    {
        var product = Vectors.Dot(columns[first], columns[second]);
        var (squareOfFirst, squareOfSecond) = (Vectors.Dot(columns[first], columns[first]), Vectors.Dot(columns[second], columns[second]));

        if (Math.Abs(product) <= columns[first].Length * Binary64.MachineEpsilon * Math.Sqrt(squareOfFirst) * Math.Sqrt(squareOfSecond))
        {
            return false;
        }

        var ratio = (squareOfSecond - squareOfFirst) / (2 * product);
        var tangent = (ratio < 0 ? -1 : 1) / (Math.Abs(ratio) + double.Hypot(ratio, 1));
        var cosine = 1 / double.Hypot(tangent, 1);
        Turn(columns[first], columns[second], cosine, tangent * cosine);
        Turn(axes[first], axes[second], cosine, tangent * cosine);

        return true;
    }

    private static void Turn(double[] first, double[] second, double cosine, double sine)
    {
        for (var index = 0; index < first.Length; index++)
        {
            (first[index], second[index]) = ((cosine * first[index]) - (sine * second[index]), (sine * first[index]) + (cosine * second[index]));
        }
    }

    private static double[] AxisOf(int size, int index)
    {
        var axis = new double[size];
        axis[index] = 1;

        return axis;
    }

    private static double[] RowOf(double[,] matrix, int row) => [.. Enumerable.Range(0, matrix.GetLength(1)).Select(column => matrix[row, column])];

    private static double[,] Matrix(int[] order, Func<int, double[]> columnOf)
    {
        var columns = order.Select(columnOf).ToArray();
        var matrix = new double[columns[0].Length, columns.Length];

        for (var row = 0; row < matrix.GetLength(0); row++)
        {
            for (var column = 0; column < columns.Length; column++)
            {
                matrix[row, column] = columns[column][row];
            }
        }

        return matrix;
    }
}
