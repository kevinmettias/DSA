namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

// An abelian group: a group whose Combine commutes, Combine(a, b) = Combine(b, a). FenwickTree
// needs exactly this and nothing weaker - it stores prefix values and answers a range query as
// Combine(prefix(right), Invert(prefix(left - 1))), combining prefixes in whatever order its bit
// arithmetic visits them.
//
// It adds no member to IGroup, only the law, as IPrimeModulus adds only primality to IModulus: the
// inverse is every group's, and is declared on IGroup. The commutative law is stated by deriving from
// ICommutativeMonoid, so a structure needing only combine-in-either-order, like PrefixFenwickTree,
// asks for that weaker contract and every abelian group satisfies it.
//
// Min and Max deliberately never implement it: neither has an inverse (min(a, b) = 3 with b = 5
// does not recover a), so FenwickTree over either is a compile error, and the chain is where that
// refusal is explained. They do implement ICommutativeMonoid, which is what a prefix-only structure
// needs (the architecture review of 2026-12-04, its range-query discussion).
/// <summary>
/// A commutative combine operation with an inverse for every element, so a range can be answered from two prefixes.
/// </summary>
public interface IAbelianGroup<Element> : IGroup<Element>, ICommutativeMonoid<Element>;
