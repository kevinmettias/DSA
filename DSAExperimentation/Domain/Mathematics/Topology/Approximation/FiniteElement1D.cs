namespace DSAExperimentation.Domain.Mathematics.Topology.Approximation;

/// <summary>A one-dimensional linear finite-element solver for the Dirichlet Poisson problem.</summary>
public static class FiniteElement1D
{
    /// <summary>Solves −u'' = source on [0,1] with zero boundary values using linear elements.</summary>
    /// <param name="intervals">The number of uniform intervals, positive.</param>
    /// <param name="source">The constant source term.</param>
    /// <returns>The nodal solution values at 0, h, ..., 1.</returns>
    public static double[] SolvePoisson(int intervals, double source = 1.0)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(intervals);
        var step = 1.0 / intervals;
        var nodes = intervals + 1;
        var solution = new double[nodes];
        var interior = intervals - 1;
        if (interior == 0)
        {
            return solution;
        }

        // Tridiagonal stiffness K = (1/h) tridiag(-1, 2, -1), load = source*h on every interior node.
        var lower = -1.0 / step;
        var upper = -1.0 / step;
        var diagonal = Enumerable.Repeat(2.0 / step, interior).ToArray();
        var rhs = Enumerable.Repeat(source * step, interior).ToArray();

        for (var index = 1; index < interior; index++)
        {
            var factor = lower / diagonal[index - 1];
            diagonal[index] -= factor * upper;
            rhs[index] -= factor * rhs[index - 1];
        }

        var values = new double[interior];
        values[^1] = rhs[^1] / diagonal[^1];
        for (var index = interior - 2; index >= 0; index--)
        {
            values[index] = (rhs[index] - (upper * values[index + 1])) / diagonal[index];
        }

        for (var index = 0; index < interior; index++)
        {
            solution[index + 1] = values[index];
        }

        return solution;
    }
}
