using DSAExperimentation.Relations.Spaces.ConvexSets;

namespace DSAExperimentation.Domain.Science.Economics;

/// <summary>A quadratic production cost q^2, a convex primal function.</summary>
public readonly struct QuadraticProductionCost : IConvexFunction<double>
{
    /// <inheritdoc/>
    public double Evaluate(double quantity) => quantity * quantity;
}
