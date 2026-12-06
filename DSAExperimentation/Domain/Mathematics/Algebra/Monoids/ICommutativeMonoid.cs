namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// The review's algebraic separation (the architecture review of 2026-12-04, its range-query
// discussion): combine in either order gives the same result, with an identity, and nothing more.
// A structure whose operations only combine - a Fenwick walk building prefix values, never taking one
// apart - needs this weaker contract rather than a group's inverse, so it accepts every commutative
// monoid the stronger contracts also admit.
//
// It adds no member to IMonoid, only the law, as IAbelianGroup adds only commutativity to IGroup.
/// <summary>A monoid whose combine gives the same result in either order.</summary>
public interface ICommutativeMonoid<Element> : IMonoid<Element>;
