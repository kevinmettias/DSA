using System.Numerics;

namespace DSAExperimentation.Operations.Monoids.Groups;

// Addition, at the deepest position of the chain it can reach: a monoid for SegmentTree, an abelian
// group for FenwickTree (Invert is negation) and an integer module for RangeFenwickTree (Scale is
// multiplication by the count, which meets that contract's O(1) law). One witness therefore serves all three
// summing structures, where each used to carry its own identical copy.
//
// Numeric domain: over a fixed-width integer Combine wraps (the library does not check overflow), so
// the group laws hold exactly as arithmetic modulo 2^width - and a range sum read as a difference of
// wrapped prefix sums is still right whenever the true range sum fits the type. A count of copies wraps with them: 256
// copies of 1 make 0 in a byte, one after the other and at once.
//
// The integer constraint stands for those laws and not for an operation the code uses: it is the one constraint C# has
// that rules rounding out. Over a floating type a sum is associative only up to rounding, and subtracting does not undo
// it: a Fenwick tree over doubles would answer 0 for the 1 in 1e16, 1. FloatingAddition is the sum for those types. It
// claims the rounded monoid alone, which a segment tree takes and a Fenwick tree does not.
/// <summary>
/// Addition as an element algebra: zero is the identity, negation the inverse, and multiplication by the
/// count the scale.
/// </summary>
public readonly struct Addition<Element> : IIntegerModule<Element>
    where Element : IBinaryInteger<Element>
{
    /// <summary>Zero, the identity of addition.</summary>
    public static Element Identity => Element.Zero;

    /// <summary>Adds two elements.</summary>
    /// <param name="left">The first addend.</param>
    /// <param name="right">The second addend.</param>
    /// <returns>The sum <c>left + right</c>.</returns>
    public static Element Combine(Element left, Element right) => left + right;

    /// <summary>Negates an element.</summary>
    /// <param name="value">The element to negate.</param>
    /// <returns>The negation <c>-value</c>.</returns>
    public static Element Invert(Element value) => -value;

    /// <inheritdoc/>
    public static Element Scale(Element value, long count) => value * Element.CreateTruncating(count);
}
