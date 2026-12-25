using DSAExperimentation.Transformations.LinearMaps.Factorizations;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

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
        double[] beside = [.. Enumerable.Repeat(-1.0 / step, interior - 1)];
        double[] diagonal = [.. Enumerable.Repeat(2.0 / step, interior)];
        double[] load = [.. Enumerable.Repeat(source * step, interior)];
        new TridiagonalFactorization(beside, diagonal, beside).Solve(load, solution.AsSpan(1, interior));

        return solution;
    }
}
