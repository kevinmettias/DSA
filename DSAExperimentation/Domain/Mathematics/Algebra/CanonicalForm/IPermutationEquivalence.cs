using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The review's symmetry capabilities (the architecture review of 2026-12-04, its Domain passage) name
// equivalence beside the permutation groups. Two permutations can be "the same" under different
// relations - exactly equal as functions, or conjugate (the same relabelling of the points, the
// relation that preserves cycle type) - and which relation a consumer means changes the answer for
// the same pair. The contract states the question so the relation is a strategy, not an assumption.
//
// It is an instance interface rather than a static witness because the two relations' answers differ
// observably for one pair ((1 2) and (3 4) are conjugate, not equal), the same discriminator that
// makes min-vs-max heap order a real axis (§10.1).
/// <summary>Decides when two permutations are equivalent, under a named relation.</summary>
public interface IPermutationEquivalence
{
    /// <summary>Tells whether two permutations are equivalent under this relation.</summary>
    /// <param name="left">One permutation.</param>
    /// <param name="right">The other permutation.</param>
    /// <returns>true when the relation holds between them; false otherwise.</returns>
    bool AreEquivalent(Permutation left, Permutation right);
}
