using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Gaussian elimination with the largest pivot of each column. Every equation is first divided by its largest
// coefficient, so the unit it is written in decides neither the pivot nor whether a pivot counts as 0. What elimination
// leaves of an equation that follows from the others is rounding noise, some units in the last place of a scaled
// coefficient for each step.
/// <summary>Square systems of real linear equations.</summary>
public static class LinearSystem
{
    private const double NoisePerStep = 8.0 * Binary64.MachineEpsilon;

    /// <summary>Solves Ax = b.</summary>
    /// <param name="matrix">The square matrix A, an equation in each row.</param>
    /// <param name="right">The right-hand sides b.</param>
    /// <returns>The solution x, or <see langword="null"/> when the equations do not have exactly one.</returns>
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
        for (var column = 0; column < size; column++)
        {
            var pivot = Enumerable.Range(column, size - column).MaxBy(row => Math.Abs(equations[row][column]));
            if (!(Math.Abs(equations[pivot][column]) > size * NoisePerStep))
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
