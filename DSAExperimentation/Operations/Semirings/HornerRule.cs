namespace DSAExperimentation.Operations.Semirings;

// c₀ + x(c₁ + x(c₂ + ...)) takes one Multiply and one Add for each coefficient and never forms a power. It needs that
// Multiply distributes over Add and nothing else, so tropical polynomials, residues and rounded numbers share it.
/// <summary>Horner's rule for the value of a polynomial.</summary>
public static class HornerRule
{
    /// <summary>Evaluates a polynomial at a point.</summary>
    /// <typeparam name="TSemiring">The algebra of the coefficients.</typeparam>
    /// <typeparam name="Element">The coefficients, the point and the value.</typeparam>
    /// <param name="coefficients">The coefficients from the constant term upward.</param>
    /// <param name="point">The point.</param>
    /// <returns>The Add of coefficient i times the point's i-th power; Zero without coefficients.</returns>
    public static Element Evaluate<TSemiring, Element>(ReadOnlySpan<Element> coefficients, Element point)
        where TSemiring : struct, ISemiringOperations<Element>
    {
        if (coefficients.IsEmpty)
        {
            return TSemiring.Zero;
        }

        var value = coefficients[^1];

        for (var degree = coefficients.Length - 2; degree >= 0; degree--)
        {
            value = TSemiring.Add(TSemiring.Multiply(value, point), coefficients[degree]);
        }

        return value;
    }
}
