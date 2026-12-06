using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Algorithms.NumberTheory;

// The gcd as an element algebra: associative and commutative, with 0 as its identity because
// gcd(0, x) = x - so a SegmentTree over it answers range-gcd queries the way one over Addition
// answers range sums, and an empty range is the invisible 0. It belongs to the IMonoid
// family but composes an Algorithms primitive, GreatestCommonDivisor, so it sits here beside that
// primitive rather than in DataStructures/ElementAlgebra, which no Algorithms type may be imported
// into. Never negative, for GreatestCommonDivisor's reason.
/// <summary>The gcd as a combine operation, with identity 0, for range-gcd queries.</summary>
public readonly struct GcdOperation<Element> : IMonoid<Element>
    where Element : IBinaryInteger<Element>
{
    public static Element Identity => Element.Zero;

    public static Element Combine(Element left, Element right) => GreatestCommonDivisor.Of(left, right);
}
