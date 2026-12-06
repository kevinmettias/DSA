namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// The review's range-query discussion (the architecture review of 2026-12-04, its range-query section)
// gives the sparse table's algebraic requirement as "associative, idempotent": overlapping blocks may
// be combined because combining a block with itself changes nothing. This is that law and no more -
// it does not promise commutativity, which a band need not have, though the min and max that motivate
// it have both.
//
// It adds no member to IMonoid, only the law, as ICommutativeMonoid adds only commutativity.
/// <summary>A monoid whose combine keeps an element unchanged when both operands are it, x * x = x.</summary>
public interface IIdempotentMonoid<Element> : IMonoid<Element>;
