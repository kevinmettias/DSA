using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// Tropical geometry is algebra over U1's selective semiring (for example MinPlus, where Add is min
// and Multiply is +): a tropical polynomial is a finite Add of monomials built by Multiply.
/// <summary>Tropical polynomial evaluation over a selective semiring.</summary>
public static class TropicalPolynomial
{
    /// <summary>Evaluates a tropical polynomial at a point using a selective semiring witness.</summary>
    /// <typeparam name="TSemiring">The selective semiring witness.</typeparam>
    /// <typeparam name="TElement">The semiring element type.</typeparam>
    /// <param name="coefficients">The coefficients from constant term upward.</param>
    /// <param name="point">The evaluation point.</param>
    /// <returns>The Add of coefficient_i · point^i.</returns>
    public static TElement EvaluatePolynomial<TSemiring, TElement>(
        IReadOnlyList<TElement> coefficients,
        TElement point)
        where TSemiring : struct, ISelectiveSemiring<TElement>
    {
        ArgumentNullException.ThrowIfNull(coefficients);

        if (coefficients.Count == 0)
        {
            return TSemiring.Zero;
        }

        var result = coefficients[^1];

        for (var index = coefficients.Count - 2; index >= 0; index--)
        {
            result = TSemiring.Add(TSemiring.Multiply(result, point), coefficients[index]);
        }

        return result;
    }
}
