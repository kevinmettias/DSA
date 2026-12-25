using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// Adding a value to itself changes nothing, so it does not matter how often one way of getting somewhere is counted. A sum over all
// paths can then meet the same path twice. Union is idempotent, and so is every selective choice, but a sum of numbers is not:
// counting paths that way counts some of them again.
//
// This law holds exactly also where extending rounds, so it refines the rounded semiring, and an exact witness claims
// ISemiring beside it. How much extending rounds decides what a search may conclude: AlgebraicPathClosure asks more of
// its input where MultiplyRoundoff is above 0, and SemiringRelaxation claims less about a cycle.
//
// It adds no member to IRoundedSemiring, only the law.
/// <summary>A semiring whose Add leaves a value as it is when both arguments are it.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface IIdempotentSemiring<Element> : IRoundedSemiring<Element>;
