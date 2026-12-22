using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The finest relation: two permutations are equivalent when they are the same function on the same
// points. It is the identity relation on permutations, and the one to use when a consumer compares
// computed permutations rather than their shapes.
/// <summary>Equivalence of permutations as the very same function on the same points.</summary>
public readonly struct ExactPermutationEquivalence : IPermutationEquivalence
{
    /// <summary>Tells whether the two permutations are equal as functions.</summary>
    /// <param name="left">One permutation.</param>
    /// <param name="right">The other permutation.</param>
    /// <returns>true when every point maps alike and the degrees agree; false otherwise.</returns>
    public bool AreEquivalent(Permutation left, Permutation right) => left.Equals(right);
}
