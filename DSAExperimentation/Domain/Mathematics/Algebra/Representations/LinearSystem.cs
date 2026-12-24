using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(right);
        var size = right.Count;
        if (matrix.GetLength(0) != size || matrix.GetLength(1) != size)
        {
            throw new ArgumentException("There must be as many equations as unknowns and right-hand sides.", nameof(matrix));
        }

        var equations = Enumerable.Range(0, size).Select(row => Scaled(matrix, right, row)).ToArray();
        double[] largest = [.. Enumerable.Range(0, size).Select(column => equations.Max(equation => Math.Abs(equation[column])))];
        for (var column = 0; column < size; column++)
        {
            var pivot = Enumerable.Range(column, size - column).MaxBy(row => Math.Abs(equations[row][column]));
            if (!(Math.Abs(equations[pivot][column]) > size * NoisePerStep * Weight(equations, largest, column)))
            {
                return null;
            }

            (equations[column], equations[pivot]) = (equations[pivot], equations[column]);
            foreach (var equation in equations.Skip(column + 1))
            {
                Subtract(equations[column], equation, column);
            }
        }

        return SubstituteBack(equations);
    }

    private static double[] Scaled(double[,] matrix, IReadOnlyList<double> right, int row)
    {
        double[] equation = [.. Enumerable.Range(0, right.Count).Select(column => matrix[row, column]), right[row]];
        var largest = equation.SkipLast(1).Max(Math.Abs);

        return largest > 0.0 ? [.. equation.Select(entry => entry / largest)] : equation;
    }

    // Writes the column as nearly as possible as a combination of the earlier ones, and adds up the sizes of its parts.
    private static double Weight(double[][] equations, double[] largest, int column)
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

    private static void Subtract(double[] pivot, double[] equation, int column)
    {
        var factor = equation[column] / pivot[column];
        for (var index = column; index < equation.Length; index++)
        {
            equation[index] -= factor * pivot[index];
        }
    }

    private static double[] SubstituteBack(double[][] equations)
    {
        var solution = new double[equations.Length];
        for (var row = equations.Length - 1; row >= 0; row--)
        {
            var rest = equations[row][^1];
            for (var column = row + 1; column < solution.Length; column++)
            {
                rest -= equations[row][column] * solution[column];
            }

            solution[row] = rest / equations[row][row];
        }

        return solution;
    }
}
