namespace DSAExperimentation.Relations.Constraints.Linear;

/// <summary>The primal optimum and its dual shadow prices from a simplex tableau.</summary>
/// <param name="Objective">The optimal objective.</param>
/// <param name="Primal">The optimal primal variable values.</param>
/// <param name="Dual">The optimal dual variables read from the slack columns.</param>
public sealed record LinearProgramResult(double Objective, double[] Primal, double[] Dual);

// A tableau simplex solver for max c^T x subject to A x <= b, x >= 0 with b >= 0: slack columns
// supply an initial basis, and at optimality the slack-column coefficients of the objective row are the
// dual shadow prices, allowing the strong-duality check b^T y = c^T x and A^T y >= c directly.
//
// Pivoting is Bland's: the entering column is the lowest with a negative reduced cost, and of the rows
// tied for the least ratio the one leaving is the one whose basic column is lowest. Either choice alone
// can bring a basis round again and never end; both together cannot. The basis is kept as it changes,
// since a column that looks like a unit vector need not be a basic one.
/// <summary>Tableau simplex solver returning primal and dual optima.</summary>
public static class SimplexSolver
{
    private const double Tolerance = 1e-9;

    /// <summary>Solves a maximization linear program in inequality form.</summary>
    /// <param name="constraints">The coefficient rows of A.</param>
    /// <param name="bounds">The right-hand sides b, all nonnegative.</param>
    /// <param name="objective">The objective coefficients c.</param>
    /// <returns>The primal objective, primal solution and dual variables.</returns>
    public static LinearProgramResult Maximize(double[][] constraints, double[] bounds, double[] objective)
    {
        ArgumentNullException.ThrowIfNull(constraints);
        ArgumentNullException.ThrowIfNull(bounds);
        ArgumentNullException.ThrowIfNull(objective);
        var rows = constraints.Length;
        var variables = objective.Length;

        if (bounds.Length != rows)
        {
            throw new ArgumentException("Each constraint needs one bound.", nameof(bounds));
        }

        foreach (var constraint in constraints)
        {
            if (constraint.Length != variables)
            {
                throw new ArgumentException("Every constraint row needs one coefficient per variable.");
            }
        }

        foreach (var bound in bounds)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(bound);
        }

        var columns = variables + rows;
        var tableau = new double[rows + 1][];

        for (var row = 0; row < rows; row++)
        {
            tableau[row] = new double[columns + 1];

            for (var column = 0; column < variables; column++)
            {
                tableau[row][column] = constraints[row][column];
            }

            tableau[row][variables + row] = 1.0;
            tableau[row][columns] = bounds[row];
        }

        tableau[rows] = new double[columns + 1];

        for (var column = 0; column < variables; column++)
        {
            tableau[rows][column] = -objective[column];
        }

        var basis = Enumerable.Range(variables, rows).ToArray();

        while (true)
        {
            var entering = -1;

            for (var column = 0; column < columns; column++)
            {
                if (tableau[rows][column] < -Tolerance)
                {
                    entering = column;
                    break;
                }
            }

            if (entering < 0)
            {
                break;
            }

            var leaving = -1;
            var bestRatio = double.PositiveInfinity;

            for (var row = 0; row < rows; row++)
            {
                if (tableau[row][entering] > Tolerance)
                {
                    var ratio = tableau[row][columns] / tableau[row][entering];

                    if (ratio < bestRatio - Tolerance
                        || (ratio <= bestRatio + Tolerance && basis[row] < basis[leaving]))
                    {
                        bestRatio = Math.Min(ratio, bestRatio);
                        leaving = row;
                    }
                }
            }

            if (leaving < 0)
            {
                throw new InvalidOperationException("The linear program is unbounded.");
            }

            Pivot(tableau, leaving, entering, columns);
            basis[leaving] = entering;
        }

        var primal = new double[variables];

        for (var row = 0; row < rows; row++)
        {
            if (basis[row] < variables)
            {
                primal[basis[row]] = tableau[row][columns];
            }
        }

        var dual = new double[rows];

        for (var row = 0; row < rows; row++)
        {
            dual[row] = tableau[rows][variables + row];
        }

        return new LinearProgramResult(tableau[rows][columns], primal, dual);
    }

    private static void Pivot(double[][] tableau, int row, int column, int columns)
    {
        var pivot = tableau[row][column];

        for (var index = 0; index <= columns; index++)
        {
            tableau[row][index] /= pivot;
        }

        for (var other = 0; other < tableau.Length; other++)
        {
            if (other == row)
            {
                continue;
            }

            var factor = tableau[other][column];

            if (Math.Abs(factor) <= Tolerance)
            {
                continue;
            }

            for (var index = 0; index <= columns; index++)
            {
                tableau[other][index] -= factor * tableau[row][index];
            }
        }
    }
}
