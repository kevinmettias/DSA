using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// The gcd as an element algebra: associative and commutative, with 0 as its identity because
// gcd(0, x) = x - so a SegmentTree over it answers range-gcd queries the way one over Addition
// answers range sums, and an empty range is the invisible 0. It belongs to the IMonoid
// family but composes an Algorithms primitive, GreatestCommonDivisor, so it sits here beside that
// primitive rather than in DataStructures/ElementAlgebra, which no Algorithms type may be imported
// into. Never negative, for GreatestCommonDivisor's reason.
//
// It declares every law it has (program S, S8; S1 found it declared only a monoid): commutative, and
// idempotent, gcd(x, x) = x - both, like the identity, over its domain, the non-negative integers, since a
// negative x combines to |x|. The idempotence admits it to SparseTable, whose overlapping halves answer a
// range gcd in O(1) a query after an O(n log n) build, and the commutativity to the prefix-only
// structures; the law tests hold it to all three.
/// <summary>The gcd as a combine operation, with identity 0, for range-gcd queries.</summary>
public readonly struct GcdOperation<Element> : ICommutativeMonoid<Element>, IIdempotentMonoid<Element>
    where Element : IBinaryInteger<Element>
{
    public static Element Identity => Element.Zero;

    public static Element Combine(Element left, Element right) => GreatestCommonDivisor.Of(left, right);
}
