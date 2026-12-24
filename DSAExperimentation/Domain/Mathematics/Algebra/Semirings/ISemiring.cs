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
// Each witness also says which of its laws hold exactly and which only up to rounding (the review of
// cc92615f, item 6). The integer realizations - MinPlus on its stated domain, CheckedMinPlus,
// ExtendedMinPlus - are exact wherever they return. The floating ones keep the selective laws and
// both distributive laws exactly, since rounding is monotone and choosing only selects, but extend
// associatively only up to rounding: FloatingMinPlus' and MaxTimes' tests assert each law the way it
// holds, exactly on exact-sum samples and within a few units in the last place over random values.
//
// A static-abstract witness, as IMonoid is: each operation is a stateless pure function of its inputs.
/// <summary>An algebra of two operations - choosing (Add) and extending (Multiply) - with their identities.</summary>
/// <typeparam name="Element">The value combined: a distance, a capacity, a reachability flag.</typeparam>
public interface ISemiring<Element>
{
    /// <summary>The identity of Add and the annihilator of Multiply: "no way".</summary>
    static abstract Element Zero { get; }

    /// <summary>The identity of Multiply: "the empty way".</summary>
    static abstract Element One { get; }

    /// <summary>Chooses between two values, commutatively and associatively.</summary>
    /// <param name="left">One value.</param>
    /// <param name="right">The other value.</param>
    /// <returns>The chosen combination.</returns>
    static abstract Element Add(Element left, Element right);

    /// <summary>Extends one value by another, associatively.</summary>
    /// <param name="left">The value extended.</param>
    /// <param name="right">The value it is extended by.</param>
    /// <returns>The extended value.</returns>
    static abstract Element Multiply(Element left, Element right);
}
