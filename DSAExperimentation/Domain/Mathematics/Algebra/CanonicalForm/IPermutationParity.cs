using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The review's symmetry capabilities (the architecture review of 2026-12-04, its Domain passage) name
// parity beside equivalence, canonical forms, orbits and invariants. A permutation is even or odd, and
// two independent theorems decide it: the cycle count's parity (a cycle of length k is k - 1
// transpositions) and the inversion count's (every transposition flips it). Stating the question lets
// a consumer pick the theorem that costs less for its shape - O(n) from the cycles, O(n^2) from the
// images - and lets the two check each other.
/// <summary>Decides whether a permutation is even or odd.</summary>
public interface IPermutationParity
{
    /// <summary>Finds a permutation's sign.</summary>
    /// <param name="permutation">The permutation.</param>
    /// <returns>+1 when the permutation is even, -1 when it is odd, the signs PermutationCycles names.</returns>
    int Sign(Permutation permutation);
}
