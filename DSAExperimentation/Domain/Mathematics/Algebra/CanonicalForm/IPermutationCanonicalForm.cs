using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The review's symmetry capabilities (the architecture review of 2026-12-04, its Domain passage) name
// canonical forms beside equivalence and parity. For permutations under relabelling, the canonical
// form is a representative every permutation of one conjugacy class shares and no permutation of
// another class does - the bridge from the equivalence relation P2.32 states to a comparable value.
// A consumer can then key a table by shape, compare two arrangements up to symmetry, or deduplicate
// states, without enumerating a conjugacy class.
//
// The contract states the representative, not how it is built: cycle type is the invariant, so every
// strategy must return the same permutation for every member of a class.
/// <summary>Finds a permutation's canonical representative under relabelling the points.</summary>
public interface IPermutationCanonicalForm
{
    /// <summary>Finds the representative of a permutation's conjugacy class.</summary>
    /// <param name="permutation">The permutation.</param>
    /// <returns>The canonical permutation, conjugate-equivalent to the input and equal for every conjugate.</returns>
    Permutation Canonical(Permutation permutation);
}
