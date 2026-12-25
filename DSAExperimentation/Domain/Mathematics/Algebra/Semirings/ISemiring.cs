using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// A semiring over Element: two operations, Add and Multiply, each with its identity, where Multiply
// distributes over Add and Zero annihilates under Multiply. It is the algebra of path problems: Add
// chooses between two ways of getting somewhere, Multiply extends a way by a further step, Zero is "no
// way" and One is "the empty way". Shortest paths are the min-plus semiring, the widest (bottleneck)
// path is max-min, reachability is or-and - one closure algorithm (AlgebraicPathClosure) answers all
// three, which is the review's algebra discussion asking that algebra generalize actual computation.
//
// Laws, unenforced like IMonoid's: Add is a commutative monoid with identity Zero; Multiply is a monoid
// with identity One; Multiply distributes over Add on both sides; Multiply by Zero gives Zero. A
// path-closure consumer may state further laws it needs (idempotent Add, cycles that cannot improve a
// path), as AlgebraicPathClosure does: the first is IIdempotentSemiring's, the second is about its input.
//
// A witness's laws hold on a numeric domain, which it states: finite arithmetic wraps, saturates or
// rounds, and a law true of the integers or the reals can fail at the type's edges (the external
// review of 2026-12-06; the audit is in the ledger's L12 recorded objectives).
//
// The laws have two strengths, and a witness claims the one it has. The integer realizations - MinPlus on its stated
// domain, CheckedMinPlus, ExtendedMinPlus, PlusTimes - claim this contract and are exact wherever they return. The
// floating ones - FloatingMinPlus, MaxTimes, FloatingPlusTimes - claim IRoundedSemiring, with the size of the error of
// each operation. An exact semiring is a rounded one with nothing to round, so everything that takes a rounded one takes
// it. The members are ISemiringOperations'; this contract adds the laws and no member.
/// <summary>An algebra of two operations - choosing (Add) and extending (Multiply) - whose laws hold exactly.</summary>
/// <typeparam name="Element">The value combined: a distance, a capacity, a reachability flag.</typeparam>
public interface ISemiring<Element> : IRoundedSemiring<Element>
{
    // The one place that answers for others: to claim this contract is to say that nothing rounds.
    static double IRoundedSemiring<Element>.AddRoundoff => 0;

    static double IRoundedSemiring<Element>.MultiplyRoundoff => 0;
}
