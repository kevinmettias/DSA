using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The number type's own sum and product: where the other witnesses choose between two ways, this one adds them up, so
// over the ways through a network it counts them.
//
// Numeric domain: over a fixed-width integer both operations wrap, and the laws hold exactly as arithmetic modulo
// 2^width. The integer constraint stands for those laws and not for an operation the code uses: it is the one constraint
// C# has that rules rounding out. FloatingPlusTimes is the realization for floating-point numbers, with the laws up to
// rounding, and RingSemiring the one for a ring that is not an integer type, such as the exact fractions.
/// <summary>The semiring of ordinary addition and multiplication of integers.</summary>
/// <typeparam name="Element">An integer type.</typeparam>
public readonly struct PlusTimes<Element> : ISemiring<Element>
    where Element : IBinaryInteger<Element>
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
