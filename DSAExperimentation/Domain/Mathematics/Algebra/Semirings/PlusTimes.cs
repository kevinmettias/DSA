using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The number type's own sum and product: where the other witnesses choose between two ways, this one adds them up, so
// over the ways through a network it counts them, or gives the total probability of a random walk. The laws are exact for
// integers that do not overflow, and hold up to rounding for floating-point numbers.
/// <summary>The semiring of ordinary addition and multiplication.</summary>
/// <typeparam name="Element">A numeric type.</typeparam>
public readonly struct PlusTimes<Element> : ISemiring<Element>
    where Element : INumber<Element>
{
    /// <summary>The number 0.</summary>
    public static Element Zero => Element.Zero;

    /// <summary>The number 1.</summary>
    public static Element One => Element.One;

    /// <summary>The sum.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other number.</param>
    /// <returns>Their sum.</returns>
    public static Element Add(Element left, Element right) => left + right;

    /// <summary>The product.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other number.</param>
    /// <returns>Their product.</returns>
    public static Element Multiply(Element left, Element right) => left * right;
}
