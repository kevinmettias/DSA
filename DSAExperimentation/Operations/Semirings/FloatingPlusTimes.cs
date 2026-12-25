using System.Numerics;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Operations.Semirings;

// The ordinary sum and product over a floating type: what a matrix is applied with, and what adds up the probabilities
// of a random walk. PlusTimes is the same two operations over integers, where the laws are exact.
//
// The size of a sum is the sum of the sizes, |a| + |b|, and the size of a product their product, |a|·|b|. So an entry of
// a matrix times a vector is off by a little of Σ|weight|·|value|, which can be far more than the entry itself.
//
// Numeric domain: finite values whose sums and products stay finite, with no product other than 0 so small that the
// type starts dropping its digits. For double that is about 1e-308.
/// <summary>The semiring of ordinary addition and multiplication of floating-point numbers, up to rounding.</summary>
/// <typeparam name="Element">A floating-point type.</typeparam>
public readonly struct FloatingPlusTimes<Element> : IRoundedSemiring<Element>
    where Element : IFloatingPointIeee754<Element>
{
    /// <summary>The number 0.</summary>
    public static Element Zero => Element.Zero;

    /// <summary>The number 1.</summary>
    public static Element One => Element.One;

    /// <summary>The rounding of one addition.</summary>
    public static double AddRoundoff => RoundingError.Unit<Element>();

    /// <summary>The rounding of one product.</summary>
    public static double MultiplyRoundoff => RoundingError.Unit<Element>();

    /// <summary>The sum, rounded.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other number.</param>
    /// <returns>Their sum.</returns>
    public static Element Add(Element left, Element right) => left + right;

    /// <summary>The product, rounded.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other number.</param>
    /// <returns>Their product.</returns>
    public static Element Multiply(Element left, Element right) => left * right;
}
