using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The reliability semiring: a path's value is the product of its edges' probabilities and the better of
// two paths is the more likely, so a search over it finds the most reliable path - a network's likeliest
// route, a chain of independent steps' best odds. Zero is probability 0, "never", and One is 1, the
// certain empty path. It is selective (Add is the maximum), and extending a path never makes it more
// likely while every edge value lies in [0, 1], which is the condition SemiringPathSearch needs; a value
// outside that range is the caller's precondition violation.
//
// Numeric domain: over a floating-point type the laws hold only up to rounding - a product of three
// probabilities can differ in its last bits by grouping, and a long path's value can underflow to 0,
// reading as no path - so its law tests use dyadic probabilities, whose products are exact.
/// <summary>The max-times semiring over probabilities: Add is the maximum, Multiply the product; the most reliable path.</summary>
/// <typeparam name="Element">A numeric type holding probabilities in [0, 1].</typeparam>
public readonly struct MaxTimes<Element> : ISelectiveSemiring<Element>
    where Element : INumber<Element>
{
    /// <summary>Probability zero: no path.</summary>
    public static Element Zero => Element.Zero;

    /// <summary>Probability one: the certain empty path.</summary>
    public static Element One => Element.One;

    /// <summary>The likelier of two probabilities.</summary>
    /// <param name="left">One probability.</param>
    /// <param name="right">The other probability.</param>
    /// <returns>The larger.</returns>
    public static Element Add(Element left, Element right) => Element.Max(left, right);

    /// <summary>The probability of both, independent, in turn.</summary>
    /// <param name="left">The probability extended.</param>
    /// <param name="right">The probability it is extended by.</param>
    /// <returns>The product.</returns>
    public static Element Multiply(Element left, Element right) => left * right;
}
