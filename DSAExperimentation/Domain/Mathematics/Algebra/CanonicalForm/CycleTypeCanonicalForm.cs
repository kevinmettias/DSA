using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The independent strategy: read only the cycle lengths, sort them, and build the representative
// directly - one block per cycle, each block mapping its points in a ring. It never looks at which
// points the input's cycles hold, so it is the statement of the invariant itself, and the relabelling
// strategy is checked against it.
/// <summary>Builds the representative from the sorted multiset of cycle lengths alone.</summary>
public readonly struct CycleTypeCanonicalForm : IPermutationCanonicalForm
{
    /// <summary>Finds the representative from the input's cycle type.</summary>
    /// <param name="permutation">The permutation.</param>
    /// <returns>The canonical permutation, conjugate-equivalent to the input.</returns>
    public Permutation Canonical(Permutation permutation)
    {
        var lengths = PermutationCycles.Of(permutation)
            .Select(cycle => cycle.Length)
            .OrderBy(length => length);
        var images = new int[permutation.Degree];
        var start = 0;

        foreach (var length in lengths)
        {
            for (var offset = 0; offset < length; offset++)
            {
                images[start + offset] = start + ((offset + 1) % length);
            }

            start += length;
        }

        return Permutation.FromImages(images);
    }
}
