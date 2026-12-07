using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// Multiplication as a commutative monoid, deliberately no further: zero has no inverse, so it is not a
// group, and a range product cannot be a quotient of prefix products. That is exactly the case the
// two-scan ExceptSelf answers without division - the product of all but one element, zeros included.
//
// Numeric domain: over a fixed-width integer the product wraps, and the monoid laws hold exactly as
// arithmetic modulo 2^width; over floating point they hold only up to rounding.
/// <summary>The multiplication monoid: identity one, combining by the product.</summary>
/// <typeparam name="Element">A numeric type.</typeparam>
public readonly struct Multiplication<Element> : ICommutativeMonoid<Element>
    where Element : INumber<Element>
{
    /// <summary>One, the product of no values.</summary>
    public static Element Identity => Element.One;

    /// <summary>The product of two values.</summary>
    /// <param name="left">One value.</param>
    /// <param name="right">The other value.</param>
    /// <returns>Their product.</returns>
    public static Element Combine(Element left, Element right) => left * right;
}
