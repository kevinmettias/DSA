using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The cycle theorem's strategy: a permutation is even when its number of even-length cycles is even,
// which PermutationCycles.Sign already answers in O(n) from the images. It is the strategy to use for
// one permutation, or for many, since it allocates only the visit marks.
/// <summary>Decides parity from the cycle count, in linear time.</summary>
public readonly struct CycleCountParity : IPermutationParity
{
    /// <summary>Finds a permutation's sign from its cycle count.</summary>
    /// <param name="permutation">The permutation.</param>
    /// <returns>+1 when even, -1 when odd.</returns>
    public int Sign(Permutation permutation) => PermutationCycles.Sign(permutation);
}
