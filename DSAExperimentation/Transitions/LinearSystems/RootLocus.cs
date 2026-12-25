using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;

namespace DSAExperimentation.Transitions.LinearSystems;

/// <summary>The closed-loop poles a feedback gain moves.</summary>
public static class RootLocus
{
    /// <summary>Computes the closed-loop poles for negative feedback with gain K.</summary>
    /// <param name="openLoop">The open-loop transfer function.</param>
    /// <param name="gain">The proportional gain.</param>
    /// <returns>The roots of D(s) + K N(s).</returns>
    public static Complex[] RootLocusPoles(TransferFunction openLoop, double gain)
    {
        ArgumentNullException.ThrowIfNull(openLoop);
        var degree = Math.Max(openLoop.Numerator.Count, openLoop.Denominator.Count) - 1;
        var characteristic = new double[degree + 1];
        for (var index = 0; index < openLoop.Denominator.Count; index++)
        {
            characteristic[index] += openLoop.Denominator[index];
        }

        for (var index = 0; index < openLoop.Numerator.Count; index++)
        {
            characteristic[index] += gain * openLoop.Numerator[index];
        }

        return PolynomialRoots.Of(characteristic);
    }
}
