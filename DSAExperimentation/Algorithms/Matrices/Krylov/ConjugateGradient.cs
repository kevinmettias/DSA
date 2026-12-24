using DSAExperimentation.Algorithms.Matrices.Maps;

namespace DSAExperimentation.Algorithms.Matrices.Krylov;

// Hestenes and Stiefel (1952). To solve Ax = b with A symmetric and positive definite is to find the bottom
// of a bowl. Each step goes to the lowest point along a direction that undoes nothing the earlier steps
// gained, so that after k steps the point is the lowest of the whole space b, Ab, ..., A^(k-1)b spans, and
// only the last direction has to be remembered. Without rounding it ends in as many steps as A has different
// eigenvalues; with it, the error falls each step by about (√c - 1)/(√c + 1) for a condition number c, which
// is what a preconditioner lowers.
/// <summary>Solves symmetric positive definite equations by applying their map only.</summary>
public static class ConjugateGradient
{
    private const double UsualTolerance = 1e-10;

    /// <summary>Solves without a preconditioner.</summary>
    /// <typeparam name="TMap">The map.</typeparam>
    /// <param name="map">The map, symmetric and positive definite.</param>
    /// <param name="right">The right-hand sides.</param>
    /// <param name="tolerance">How near to come, as a part of the length of the right-hand side.</param>
    /// <param name="mostSteps">The most steps, or null for ten times the number of unknowns.</param>
    /// <returns>Where the method stopped.</returns>
    public static IterativeSolution Solve<TMap>(TMap map, ReadOnlySpan<double> right, double tolerance = UsualTolerance, int? mostSteps = null)
        where TMap : ILinearMap =>
        Solve(map, new IdentitySolver(right.Length), right, tolerance, mostSteps);

    /// <summary>Solves with a preconditioner.</summary>
    /// <typeparam name="TMap">The map.</typeparam>
    /// <typeparam name="TPreconditioner">The preconditioner.</typeparam>
    /// <param name="map">The map, symmetric and positive definite.</param>
    /// <param name="preconditioner">Solves roughly what is asked, and must be symmetric and positive definite too.</param>
    /// <param name="right">The right-hand sides.</param>
    /// <param name="tolerance">How near to come, as a part of the length of the right-hand side.</param>
    /// <param name="mostSteps">The most steps, or null for ten times the number of unknowns.</param>
    /// <returns>Where the method stopped.</returns>
    /// <exception cref="InvalidOperationException">A direction was met along which the map is not positive.</exception>
    public static IterativeSolution Solve<TMap, TPreconditioner>(
        TMap map, TPreconditioner preconditioner, ReadOnlySpan<double> right, double tolerance = UsualTolerance, int? mostSteps = null)
        where TMap : ILinearMap
        where TPreconditioner : ILinearSolver
    {
        Residuals.RequireFit(map, preconditioner, right);
        var values = new double[right.Length];
        var residual = right.ToArray();
        var preconditioned = new double[right.Length];
        var image = new double[right.Length];
        preconditioner.Solve(residual, preconditioned);
        var direction = (double[])preconditioned.Clone();
        var descent = Vectors.Dot(residual, preconditioned);
        var enough = tolerance * Vectors.Length(right);
        var limit = mostSteps ?? (10 * right.Length);
        var steps = 0;

        while (steps < limit && Vectors.Length(residual) > enough)
        {
            map.Apply(direction, image);
            steps++;
            var curvature = Vectors.Dot(direction, image);

            if (!(curvature > 0))
            {
                throw new InvalidOperationException("The map is not positive definite.");
            }

            Vectors.AddMultiple(values, descent / curvature, direction);
            Vectors.AddMultiple(residual, -descent / curvature, image);
            preconditioner.Solve(residual, preconditioned);
            var next = Vectors.Dot(residual, preconditioned);

            for (var index = 0; index < direction.Length; index++)
            {
                direction[index] = preconditioned[index] + (next / descent * direction[index]);
            }

            descent = next;
        }

        return Residuals.Report(map, right, values, steps, tolerance);
    }
}
