using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// Identity is Element.MinValue - the mirror image of Minimum<Element>'s reasoning: Combine(MinValue, x)
// must always resolve to x for a "no overlap" query branch to be invisible to the result.
// Numeric domain: exact for every value no less than MinValue. A floating-point type has one below it -
// negative infinity - and Combine(Identity, -infinity) is MinValue, not -infinity, so the identity law
// fails there.
/// <summary>
/// Combines elements by keeping the larger, or the left one on a tie, with <c>Element.MinValue</c> as the identity.
/// </summary>
public readonly struct Maximum<Element> : ICommutativeMonoid<Element>, IIdempotentMonoid<Element>
    where Element : IComparable<Element>, IMinMaxValue<Element>
{
    public static Element Identity => Element.MinValue;

    public static Element Combine(Element left, Element right)
    {
        var leftIsAtLeastAsLarge = left.CompareTo(right) >= 0;
        return leftIsAtLeastAsLarge ? left : right;
    }
}
