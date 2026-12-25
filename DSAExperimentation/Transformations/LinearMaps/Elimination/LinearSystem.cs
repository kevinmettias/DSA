using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Gaussian elimination with the largest pivot of each column. Every equation is first divided by its largest
// coefficient, so the unit it is written in decides neither the pivot nor whether a pivot counts as 0. A column that
// combines earlier ones should leave a pivot of 0, but leaves rounding noise: for each step some units in the last place
// of every column in the combination, as often as the column occurs there. A pivot no larger than that counts as 0.
/// <summary>
/// Square systems of real linear equations. Rounding cannot tell a system from a singular one that differs from it by a
/// few units in the last place of each coefficient, so such a system counts as singular.
/// </summary>
public static class LinearSystem
{
    private const double NoisePerStep = 8.0 * Binary64.MachineEpsilon;

    /// <summary>Solves Ax = b.</summary>
    /// <param name="matrix">The square matrix A, an equation in each row.</param>
    /// <param name="right">The right-hand sides b.</param>
    /// <returns>The solution x, or <see langword="null"/> when, up to rounding, the equations do not have exactly one.</returns>
    public static double[]? Solve(double[,] matrix, IReadOnlyList<double> right)
    {
        ArgumentNullException.ThrowIfNull(right);
        var size = SideOf(matrix, right.Count);

        return Eliminated(matrix, row => [right[row]]) is { } equations ? SubstituteBack(equations, size) : null;
    }

    /// <summary>Inverts a matrix, by solving for every column of the identity at once.</summary>
    /// <param name="matrix">The square matrix.</param>
    /// <returns>Its inverse, or <see langword="null"/> when it is singular up to rounding.</returns>
    public static double[,]? Inverse(double[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = SideOf(matrix, matrix.GetLength(0));

        if (Eliminated(matrix, row => Enumerable.Range(0, size).Select(column => column == row ? 1.0 : 0.0)) is not { } equations)
        {
            return null;
        }

        var inverse = new double[size, size];
        for (var column = 0; column < size; column++)
        {
            var solution = SubstituteBack(equations, size + column);
            for (var row = 0; row < size; row++)
            {
                inverse[row, column] = solution[row];
            }
        }

        return inverse;
    }

    private static int SideOf(double[,] matrix, int size)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.GetLength(0) != size || matrix.GetLength(1) != size)
        {
            throw new ArgumentException("There must be as many equations as unknowns and right-hand sides.", nameof(matrix));
        }

        return size;
    }

    // The equations in echelon form, each with its right-hand sides behind the coefficients, or null for a singular matrix.
    private static double[][]? Eliminated(double[,] matrix, Func<int, IEnumerable<double>> right)
    {
        var size = matrix.GetLength(0);
        var equations = Enumerable.Range(0, size).Select(row => Scaled(matrix, right(row), row)).ToArray();
        var echelon = GaussianElimination<double, RoundedArithmetic<double>>.Factor(equations, size, PivotAboveNoise.For(equations, size));

        return echelon.Rank == size ? equations : null;
    }

    private static double[] Scaled(double[,] matrix, IEnumerable<double> right, int row)
    {
        double[] coefficients = [.. Enumerable.Range(0, matrix.GetLength(1)).Select(column => matrix[row, column])];
        var largest = coefficients.Max(Math.Abs);
        double[] equation = [.. coefficients, .. right];

        return largest > 0.0 ? [.. equation.Select(entry => entry / largest)] : equation;
    }

    private static double[] SubstituteBack(double[][] equations, int right)
    {
        var solution = new double[equations.Length];
        for (var row = equations.Length - 1; row >= 0; row--)
        {
            var rest = equations[row][right];
            for (var column = row + 1; column < solution.Length; column++)
            {
                rest -= equations[row][column] * solution[column];
            }

            solution[row] = rest / equations[row][row];
        }

        return solution;
    }

    // The largest entry of the column, when it is larger than the noise that the column's combination of the earlier ones
    // can have left. Once a column has no pivot the matrix is singular, and the later ones are not looked at.
    private readonly struct PivotAboveNoise(double[] largest) : IPivotRule<double>
    {
        public static PivotAboveNoise For(double[][] equations, int size) =>
            new([.. Enumerable.Range(0, size).Select(column => equations.Max(equation => Math.Abs(equation[column])))]);

        public int? RowIn(double[][] rows, int from, int column) =>
            from == column
            && default(LargestPivot<double>).RowIn(rows, from, column) is { } pivot
            && Math.Abs(rows[pivot][column]) > largest.Length * NoisePerStep * Weight(rows, column)
                ? pivot
                : null;

        // Writes the column as nearly as possible as a combination of the earlier ones, and adds up the sizes of its parts.
        private double Weight(double[][] equations, int column)
        {
            var (shares, weight) = (new double[column], largest[column]);
            for (var row = column - 1; row >= 0; row--)
            {
                var rest = equations[row][column];
                for (var later = row + 1; later < column; later++)
                {
                    rest -= equations[row][later] * shares[later];
                }

                shares[row] = rest / equations[row][row];
                weight += Math.Abs(shares[row]) * largest[row];
            }

            return weight;
        }
    }
}
