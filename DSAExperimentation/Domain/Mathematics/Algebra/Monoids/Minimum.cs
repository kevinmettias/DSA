using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// Identity is Element.MaxValue, not a caller-supplied sentinel: Combine(MaxValue, x) must always
// resolve to x for a "no overlap" query branch to be invisible to the result, the same role
// positive infinity plays for min in the untyped math.
// Numeric domain: exact for every value no greater than MaxValue. A floating-point type has one above
// it - positive infinity - and Combine(Identity, +infinity) is MaxValue, not +infinity, so the identity
// law fails there; NaN compares below every value under CompareTo, so it acts as the minimum.
/// <summary>
/// Combines elements by keeping the smaller, or the left one on a tie, with <c>Element.MaxValue</c> as the identity.
/// </summary>
public readonly struct Minimum<Element> : ICommutativeMonoid<Element>, IIdempotentMonoid<Element>
    where Element : IComparable<Element>, IMinMaxValue<Element>
{
    public static Element Identity => Element.MaxValue;

    public static Element Combine(Element left, Element right)
    {
        var leftIsNoLargerThanRight = left.CompareTo(right) <= 0;
        return leftIsNoLargerThanRight ? left : right;
    }
}
