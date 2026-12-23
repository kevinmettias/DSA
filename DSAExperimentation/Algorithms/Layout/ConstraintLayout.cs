using DSAExperimentation.Algorithms.Geometry;

namespace DSAExperimentation.Algorithms.Layout;

/// <summary>A solved linear constraint layout: objective value, variable values and dual prices.</summary>
/// <param name="Objective">The optimal objective.</param>
/// <param name="Values">The optimal variable values.</param>
/// <param name="DualPrices">The shadow prices of the constraints.</param>
public sealed record ConstraintLayoutResult(double Objective, double[] Values, double[] DualPrices);

// Constraint-based layout is linear programming: layout variables (widths, positions) are nonnegative,
// constraints are A x <= b with b >= 0, and the layout objective maximizes c^T x through SimplexSolver.
/// <summary>Linear constraint layout reduced to the tableau simplex solver.</summary>
public static class ConstraintLayout
{
    /// <summary>Solves the layout constraints maximizing the weighted objective.</summary>
    /// <param name="constraints">The coefficient rows of A.</param>
    /// <param name="bounds">The nonnegative right-hand sides b.</param>
    /// <param name="weights">The objective coefficients c.</param>
    /// <returns>The primal layout values and dual prices.</returns>
    public static ConstraintLayoutResult Solve(double[][] constraints, double[] bounds, double[] weights)
    {
        var result = SimplexSolver.Maximize(constraints, bounds, weights);
        return new ConstraintLayoutResult(result.Objective, result.Primal, result.Dual);
    }
}
