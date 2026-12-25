using System.Numerics;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The reliability semiring: a path's value is the product of its edges' probabilities and the better of
// two paths is the more likely, so a search over it finds the most reliable path - a network's likeliest
// route, a chain of independent steps' best odds. Zero is probability 0, "never", and One is 1, the
// certain empty path. It is selective (Add is the maximum), and extending a path never makes it more
// likely while every edge value lies in [0, 1], which is the condition SemiringPathSearch needs; a value
// outside that range is the caller's precondition violation.
//
// Numeric domain: the values lie between 0 and 1, so the type is a floating one and extending a path rounds. A
// product of three probabilities can differ in its last bits by grouping, and a long path's value can underflow
// to 0, reading as no path. Its law tests use dyadic probabilities, whose products are exact.
//
// The size of a probability is the probability itself, for a product as for a choice, so the bound is relative to the
// answer: a path of n edges is off by at most γ of its own value, as long as no product underflows.
/// <summary>The max-times semiring over probabilities: Add is the maximum, Multiply the product; the most reliable path.</summary>
/// <typeparam name="Element">A floating-point type holding probabilities in [0, 1].</typeparam>
public readonly struct MaxTimes<Element> : ISelectiveSemiring<Element>
    where Element : IFloatingPointIeee754<Element>
{
    /// <summary>Probability zero: no path.</summary>
    public static Element Zero => Element.Zero;

    /// <summary>Probability one: the certain empty path.</summary>
    public static Element One => Element.One;

    /// <summary>0: choosing gives back one of the two probabilities.</summary>
    public static double AddRoundoff => 0;

    /// <summary>The rounding of one product.</summary>
    public static double MultiplyRoundoff => RoundingError.Unit<Element>();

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
