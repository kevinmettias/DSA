using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>A quadratic production cost q^2, a convex primal function.</summary>
public readonly struct QuadraticProductionCost : IConvexFunction<double>
{
    /// <inheritdoc/>
    public double Evaluate(double quantity) => quantity * quantity;
}

// Finite microeconomics over U21's linear programming and convex conjugacy: consumer utility
// maximization is a linear program in inequality form, producer profit is the Legendre-Fenchel
// conjugate of the quadratic cost, and the expenditure function is checked as the primal-dual pair.
/// <summary>Consumer and producer optima using U21 engines.</summary>
public static class Microeconomics
{
    /// <summary>Maximizes a linear utility over budget and capacity inequalities.</summary>
    /// <param name="marginalUtilities">Utility coefficients per good.</param>
    /// <param name="constraints">Inequality rows A x ≤ b.</param>
    /// <param name="bounds">Nonnegative right-hand sides.</param>
    /// <returns>The demand vector and maximum utility.</returns>
    public static LinearProgramResult Demand(double[] marginalUtilities, double[][] constraints, double[] bounds) =>
        SimplexSolver.Maximize(constraints, bounds, marginalUtilities);

    /// <summary>Computes producer profit as the conjugate of the quadratic cost at a price.</summary>
    /// <param name="price">The output price.</param>
    /// <param name="grid">The finite quantity grid.</param>
    /// <returns>max_q (price·q − q²) over the grid.</returns>
    public static double Profit(double price, IReadOnlyList<double> grid) =>
        ConvexityLaw.FenchelConjugate(new QuadraticProductionCost(), price, grid);
}
